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
using System;
using System.IO;
using System.Net;
using System.Net.Http;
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
    [InlineData((HttpStatusCode)308)]
    public async Task InitiateSessionAsync_RedirectStatus_ThrowsGoogleApiException(HttpStatusCode statusCode)
    {
        var handler = new FakeHttpMessageHandler(_ => CreateRedirectResponse(statusCode, "https://evil.example.com/redirected"));
        var options = new ResumableUploadOptions { HttpClient = new HttpClient(handler) };

        var exception = await Assert.ThrowsAsync<GoogleApiException>(
            () => SignedUrlResumableUpload.InitiateSessionAsync($"https://storage.googleapis.com/b/o?X-Goog-Signature={SyntheticSignature}", options));

        Assert.Equal(statusCode, exception.HttpStatusCode);
        Assert.Equal(1, handler.RequestCount);
    }

    [Fact]
    public void InitiateSession_RedirectStatus_ThrowsGoogleApiException()
    {
        var handler = new FakeHttpMessageHandler(_ => CreateRedirectResponse(HttpStatusCode.TemporaryRedirect, "https://evil.example.com/redirected"));
        var options = new ResumableUploadOptions { HttpClient = new HttpClient(handler) };

        var exception = Assert.Throws<GoogleApiException>(
            () => SignedUrlResumableUpload.InitiateSession($"https://storage.googleapis.com/b/o?X-Goog-Signature={SyntheticSignature}", options));

        Assert.Equal(HttpStatusCode.TemporaryRedirect, exception.HttpStatusCode);
        Assert.Equal(1, handler.RequestCount);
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
