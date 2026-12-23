// Copyright 2026 Google LLC
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     https://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using Google.Apis.Upload;
using Grpc.Core;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Google.Cloud.Storage.V1.Tests;

public class SignedUrlResumableUploadTest
{
    private const string SyntheticSignature = "sig-secret-value";

    [Fact]
    public void CreateDefaultHttpClientHandler_DisablesAutoRedirectAndCookies()
    {
        using HttpClientHandler handler = SignedUrlResumableUpload.CreateDefaultHttpClientHandler();

        Assert.False(handler.UseCookies);
        if (handler.SupportsRedirectConfiguration)
        {
            Assert.False(handler.AllowAutoRedirect);
        }
    }

    [Theory]
    [InlineData(HttpStatusCode.MovedPermanently)]
    [InlineData(HttpStatusCode.Found)]
    [InlineData(HttpStatusCode.SeeOther)]
    [InlineData(HttpStatusCode.TemporaryRedirect)]
    [InlineData((HttpStatusCode) 308)] // PermanentRedirect not in Framework 4.6.2
    public async Task InitiateSessionAsync_RedirectStatus_ThrowsGoogleApiException(HttpStatusCode statusCode)
    {
        // Start TCP listeners for the origin and redirect ports
        using var redirectTargetListener = new CountingTcpListener();
        var redirectTargetTask = redirectTargetListener.Start();
        using RedirectTcpListener originListener = new RedirectTcpListener(redirectTargetListener.Port, statusCode);
        var originListenerTask = originListener.Start();

        var exception = await Assert.ThrowsAsync<GoogleApiException>(
            () => SignedUrlResumableUpload.InitiateSessionAsync($"http://127.0.0.1:{originListener.Port}"));

        Assert.Equal(statusCode, exception.HttpStatusCode);
        Assert.Equal(1, originListener.ConnectionCount);
        Assert.Equal(0, redirectTargetListener.ConnectionCount);
    }

    private class CountingTcpListener: IDisposable
    {
        public int Port { get; set; }

        public int ConnectionCount = 0;

        protected TcpListener _listener;

        public async Task Start()
        {
            _listener = new TcpListener(IPAddress.Loopback, Port);
            _listener.Start();
            Port = ((IPEndPoint) _listener.LocalEndpoint).Port;

            while (true)
            {
                try
                {
                    using var client = await _listener.AcceptTcpClientAsync().ConfigureAwait(false);
                    await RunClientConnection(client);
                }
                catch (Exception ex) when (ex is ObjectDisposedException or SocketException)
                {
                    break;
                }
            }
        }

        protected virtual byte[] Payload => Encoding.UTF8.GetBytes($"HTTP/1.1 {(int) HttpStatusCode.OK} {HttpStatusCode.OK}\r\nContent-Length: 0\r\nConnection: close\r\n\r\n");

        protected async Task RunClientConnection(TcpClient tcpClient)
        {
            _ = Interlocked.Increment(ref ConnectionCount);
            using NetworkStream networkStream = tcpClient.GetStream();

            byte[] payload = Payload;

            // This reads the contents of the request buffer to avoid sending a RST on NetworkStream close after the write.
            using var reader = new StreamReader(networkStream, Encoding.ASCII, detectEncodingFromByteOrderMarks: false, bufferSize: 1024, leaveOpen: true);
            while (!string.IsNullOrEmpty(await reader.ReadLineAsync().ConfigureAwait(false))) { }

#pragma warning disable CA1835 // Prefer the 'Memory'-based overloads for 'ReadAsync' and 'WriteAsync'
            await networkStream.WriteAsync(payload, 0, payload.Length).ConfigureAwait(false);
#pragma warning restore CA1835 // Prefer the 'Memory'-based overloads for 'ReadAsync' and 'WriteAsync'
        }

        public void Dispose() => _listener.Stop();
    }

    private class RedirectTcpListener(int LocationPort, HttpStatusCode StatusCode) : CountingTcpListener, IDisposable
    {
        private int LocationPort { get; } = LocationPort;
        private HttpStatusCode StatusCode { get; } = StatusCode;

        protected override byte[] Payload => Encoding.UTF8.GetBytes($"HTTP/1.1 {(int) StatusCode} {StatusCode}\r\nLocation: http://127.0.0.1:{LocationPort}/redirected\r\nContent-Length: 0\r\nConnection: close\r\n\r\n");
    }

    [Fact]
    public async Task UploadAsync_RedirectStatus_FailsWithGoogleApiExceptionWithoutSendingPutRequest()
    {
        var handler = new FakeHttpMessageHandler(_ => CreateRedirectResponse(HttpStatusCode.TemporaryRedirect, "https://evil.example.com/redirected"));
        var options = new ResumableUploadOptions { HttpClient = new HttpClient(handler) };
        var upload = SignedUrlResumableUpload.Create(
            $"https://storage.googleapis.com/b/o?X-Goog-Signature={SyntheticSignature}",
            new MemoryStream(Encoding.UTF8.GetBytes("payload")),
            options);

        var progress = await upload.UploadAsync();

        Assert.Equal(UploadStatus.Failed, progress.Status);
        var apiException = Assert.IsType<GoogleApiException>(progress.Exception);
        Assert.Equal(HttpStatusCode.TemporaryRedirect, apiException.HttpStatusCode);
        Assert.Equal(1, handler.RequestCount);
    }

    private static HttpResponseMessage CreateRedirectResponse(HttpStatusCode statusCode, string location)
    {
        var response = new HttpResponseMessage(statusCode);
        response.Headers.Location = new Uri(location);
        return response;
    }

    private sealed class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
        private int _requestCount;

        public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) =>
            _responder = responder;

        public int RequestCount => Volatile.Read(ref _requestCount);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _requestCount);
            return Task.FromResult(_responder(request));
        }
    }
}
