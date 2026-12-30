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

using Google.Apis.Bigquery.v2;
using Google.Apis.Bigquery.v2.Data;
using Google.Apis.Json;
using Google.Cloud.ClientTesting;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Google.Cloud.BigQuery.V2.Tests;

public class JobInsertRetryTest
{
    [Fact]
    public async Task ExecuteQueryAsync_RecoversRetriedInsert()
    {
        const string sql = "UPDATE dataset.scores SET score = score + 1 WHERE id = 1";
        var options = new QueryOptions { ProjectId = "job-project", JobLocation = "europe-west2", JobIdPrefix = "update_" };
        int reads = 0;
        string jobId = null;
        using var client = CreateClientWithRetriedInsert((job, uri) =>
        {
            Assert.Contains("location=europe-west2", uri.Query.TrimStart('?').Split('&'));
            if (++reads == 1)
            {
                jobId = job.JobReference.JobId;
                Assert.StartsWith("update_", jobId);
                Assert.Equal("job-project", job.JobReference.ProjectId);
                Assert.Equal("europe-west2", job.JobReference.Location);
                Assert.Equal(sql, job.Configuration.Query.Query);
                Assert.EndsWith($"/projects/job-project/jobs/{jobId}", uri.AbsolutePath);
                job.Status = new JobStatus { State = "DONE" };
                return Json(job);
            }
            Assert.EndsWith($"/projects/job-project/queries/{jobId}", uri.AbsolutePath);
            return Json(new GetQueryResultsResponse { JobReference = job.JobReference, JobComplete = true, NumDmlAffectedRows = 1 });
        });

        var results = await client.ExecuteQueryAsync(sql, parameters: null, queryOptions: options);

        Assert.Equal(2, reads);
        Assert.Equal(jobId, results.JobReference.JobId);
        Assert.Equal(1, results.NumDmlAffectedRows);
    }

    [Fact]
    public void CreateCopyJob_RetriesNotFoundAfterDuplicate()
    {
        int lookups = 0;
        using var client = CreateClientWithRetriedInsert((job, uri) =>
        {
            Assert.EndsWith($"/projects/client-project/jobs/{job.JobReference.JobId}", uri.AbsolutePath);
            Assert.Contains("location=US", uri.Query.TrimStart('?').Split('&'));
            if (++lookups == 1)
            {
                return Error(HttpStatusCode.NotFound, "notFound");
            }
            job.Status = new JobStatus { State = "RUNNING" };
            return Json(job);
        });

        var result = client.CreateCopyJob(client.GetTableReference("dataset", "source"), client.GetTableReference("dataset", "dest"));

        Assert.Equal(2, lookups);
        Assert.Equal(JobState.Running, result.State);
        Assert.NotNull(result.Resource.Configuration.Copy);
    }

    [Theory]
    [InlineData(null, false, HttpStatusCode.Conflict, "duplicate")]
    [InlineData("job_caller", true, HttpStatusCode.Conflict, "duplicate")]
    [InlineData(null, true, HttpStatusCode.Conflict, "aborted")]
    [InlineData(null, true, HttpStatusCode.BadRequest, "duplicate")]
    [InlineData(null, true, HttpStatusCode.Conflict, "duplicate", "invalid")]
    public async Task CreateQueryJobAsync_PropagatesInsertError(string jobId, bool retry, HttpStatusCode status, params string[] reasons)
    {
        int inserts = 0;
        using var client = CreateClient(request =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            return Task.FromResult(++inserts == 1 && retry
                ? Error(HttpStatusCode.ServiceUnavailable, "backendError")
                : Error(status, reasons));
        });

        var error = await Assert.ThrowsAsync<GoogleApiException>(() =>
            client.CreateQueryJobAsync("SELECT 1", parameters: null, options: new QueryOptions { JobId = jobId }));

        Assert.Equal(retry ? 2 : 1, inserts);
        Assert.Equal(status, error.HttpStatusCode);
        Assert.Equal(reasons, error.Error.Errors.Select(e => e.Reason));
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, "notFound", 2)]
    [InlineData(HttpStatusCode.Forbidden, "accessDenied", 1)]
    public void CreateQueryJob_PropagatesLookupError(HttpStatusCode status, string reason, int expectedLookups)
    {
        int lookups = 0;
        using var client = CreateClientWithRetriedInsert((job, uri) =>
        {
            lookups++;
            return Error(status, reason);
        });
        client.Service.HttpClient.MessageHandler.NumTries = 2;

        var error = Assert.Throws<GoogleApiException>(() => client.CreateQueryJob("SELECT 1", parameters: null));

        Assert.Equal(expectedLookups, lookups);
        Assert.Equal(status, error.HttpStatusCode);
        Assert.Equal(reason, Assert.Single(error.Error.Errors).Reason);
    }

    [Fact]
    public async Task CreateQueryJobAsync_CancelDuringRecovery()
    {
        using var cancellation = new CancellationTokenSource();
        int lookups = 0;
        using var client = CreateClientWithRetriedInsert((job, uri) =>
        {
            lookups++;
            cancellation.Cancel();
            return Error(HttpStatusCode.NotFound, "notFound");
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            client.CreateQueryJobAsync("SELECT 1", parameters: null, cancellationToken: cancellation.Token));
        Assert.Equal(1, lookups);
    }

    [Fact]
    public void ExecuteQuery_PropagatesRecoveredJobFailure()
    {
        using var client = CreateClientWithRetriedInsert((job, uri) =>
        {
            job.Status = new JobStatus { State = "DONE", ErrorResult = new ErrorProto { Reason = "invalidQuery" } };
            return Json(job);
        });

        var error = Assert.Throws<GoogleApiException>(() =>
            client.ExecuteQuery("SELECT 1", parameters: null, queryOptions: new QueryOptions { JobIdPrefix = "query_" }));

        Assert.Equal("invalidQuery", Assert.Single(error.Error.Errors).Reason);
    }

    [Fact]
    public void GetJob_DoesNotRetryNotFound()
    {
        int lookups = 0;
        using var client = CreateClient(request =>
        {
            lookups++;
            return Task.FromResult(Error(HttpStatusCode.NotFound, "notFound"));
        });

        var error = Assert.Throws<GoogleApiException>(() => client.GetJob("missing"));

        Assert.Equal(1, lookups);
        Assert.Equal(HttpStatusCode.NotFound, error.HttpStatusCode);
    }

    // Simulate accepting the job but losing the response. Only the original insert and
    // one identical retry are expected before the client starts reading the job.
    private static BigQueryClient CreateClientWithRetriedInsert(Func<Job, Uri, HttpResponseMessage> get)
    {
        Job job = null;
        string body = null;
        int inserts = 0;
        return CreateClient(async request =>
        {
            if (request.Method == HttpMethod.Post)
            {
                var content = await request.Content.ReadAsStringAsync();
                if (++inserts == 1)
                {
                    body = content;
                    job = NewtonsoftJsonSerializer.Instance.Deserialize<Job>(content);
                    Assert.EndsWith($"/projects/{job.JobReference.ProjectId}/jobs", request.RequestUri.AbsolutePath);
                    return Error(HttpStatusCode.ServiceUnavailable, "backendError");
                }
                Assert.Equal(2, inserts);
                Assert.Equal(body, content);
                return Error(HttpStatusCode.Conflict, "duplicate");
            }
            Assert.Equal(2, inserts);
            Assert.Equal(HttpMethod.Get, request.Method);
            return get(job, request.RequestUri);
        });
    }

    private static BigQueryClient CreateClient(Func<HttpRequestMessage, Task<HttpResponseMessage>> handler)
    {
        var service = new BigqueryService(new BigqueryService.Initializer
        {
            HttpClientFactory = new FakeHttpClientFactory(new MockableMessageHandler(handler)),
            ApplicationName = "Test",
            GZipEnabled = false
        });
        return new BigQueryClientImpl("client-project", service, "US");
    }

    private static HttpResponseMessage Error(HttpStatusCode statusCode, params string[] reasons) =>
        Json(new { error = new { code = (int) statusCode, message = reasons[0], errors = reasons.Select(reason => new { reason }) } }, statusCode);

    private static HttpResponseMessage Json(object value, HttpStatusCode statusCode = HttpStatusCode.OK) =>
        new HttpResponseMessage(statusCode) { Content = new StringContent(NewtonsoftJsonSerializer.Instance.Serialize(value)) };
}
