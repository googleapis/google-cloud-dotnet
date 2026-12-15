// Copyright 2018 Google LLC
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

using Google.Apis.Auth.OAuth2;
using Google.Cloud.ClientTesting;
using Grpc.Auth;
using Grpc.Core;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Google.Cloud.Spanner.Data.Tests
{
    public class SpannerClientCreationOptionsTest
    {
        [Fact]
        public void Equality_CustomHostAndPort()
        {
            string dataSource = "projects/p1/instances/i1/databases/d1";
            var builder = new SpannerConnectionStringBuilder { DataSource = dataSource, Host = "h1", Port = 500  };
            // The data source doesn't matter
            var equalBuilder = new SpannerConnectionStringBuilder($"Data Source=projects/p2/instances/i2/databases/d2;Host = h1; Port = 500");

            var unequalBuilders = new[]
            {
                new SpannerConnectionStringBuilder { DataSource = dataSource, Host = "h1", Port = 600 },
                new SpannerConnectionStringBuilder { DataSource = dataSource, Host = "h2", Port = 500 },
                new SpannerConnectionStringBuilder { DataSource = dataSource, Host = "h1", Port = 500, MaximumGrpcChannels = 5 },
                new SpannerConnectionStringBuilder { DataSource = dataSource, Host = "h1", Port = 500, MaxConcurrentStreamsLowWatermark = 25 },
                new SpannerConnectionStringBuilder { DataSource = dataSource, Host = "h1", Port = 500, CredentialFile = "creds.json" },
                new SpannerConnectionStringBuilder($"Data Source={dataSource}; Host = h1; Port = 500", new ComputeCredential().ToChannelCredentials())
            };

            var options = new SpannerClientCreationOptions(builder);
            var equalOptions = new SpannerClientCreationOptions(equalBuilder);
            var unequalOptions = unequalBuilders.Select(b => new SpannerClientCreationOptions(b)).ToArray();

            EqualityTester.AssertEqual(options, new[] { equalOptions }, unequalOptions);
        }

        [Fact]
        public void Equality_DefaultHostAndPort()
        {
            string dataSource = "projects/p1/instances/i1/databases/d1";
            var builder = new SpannerConnectionStringBuilder { DataSource = dataSource };
            // Timeout doesn't matter
            var equalBuilder = new SpannerConnectionStringBuilder($"Data Source={dataSource}; Timeout=100");

            var unequalBuilders = new[]
            {
                new SpannerConnectionStringBuilder { DataSource = dataSource, CredentialFile = "creds.json" },
                new SpannerConnectionStringBuilder($"Data Source={dataSource}", new ComputeCredential().ToChannelCredentials())
            };

            var options = new SpannerClientCreationOptions(builder);
            var equalOptions = new SpannerClientCreationOptions(equalBuilder);
            var unequalOptions = unequalBuilders.Select(b => new SpannerClientCreationOptions(b)).ToArray();

            EqualityTester.AssertEqual(options, new[] { equalOptions }, unequalOptions);
        }

        [Fact]
        public void Equality_GoogleCredential()
        {
            var credential = GoogleCredential.FromAccessToken("token", accessMethod: null);
            string dataSource = "projects/p1/instances/i1/databases/d1";
            var builder = new SpannerConnectionStringBuilder("", credential) { DataSource = dataSource };
            var equalBuilder = new SpannerConnectionStringBuilder($"Data Source = {dataSource}", credential);

            var unequalBuilders = new[]
            {
                new SpannerConnectionStringBuilder { DataSource = dataSource, CredentialFile = "creds.json" },
                new SpannerConnectionStringBuilder { DataSource = dataSource },
                new SpannerConnectionStringBuilder($"Data Source={dataSource}", GoogleCredential.FromComputeCredential(new ComputeCredential()))
            };

            var options = new SpannerClientCreationOptions(builder);
            var equalOptions = new SpannerClientCreationOptions(equalBuilder);
            var unequalOptions = unequalBuilders.Select(b => new SpannerClientCreationOptions(b)).ToArray();

            EqualityTester.AssertEqual(options, new[] { equalOptions }, unequalOptions);
        }

        [Fact]
        public void Equality_UniverseDomain()
        {
            string dataSource = "projects/p1/instances/i1/databases/d1";
            var builder = new SpannerConnectionStringBuilder { DataSource = dataSource, UniverseDomain = "universe1.com" };
            var equalBuilder = new SpannerConnectionStringBuilder($"Data Source={dataSource}; UniverseDomain=universe1.com");

            var unequalBuilders = new[]
            {
                new SpannerConnectionStringBuilder { DataSource = dataSource, UniverseDomain = "universe2.com" },
                new SpannerConnectionStringBuilder { DataSource = dataSource },
            };

            var options = new SpannerClientCreationOptions(builder);
            var equalOptions = new SpannerClientCreationOptions(equalBuilder);
            var unequalOptions = unequalBuilders.Select(b => new SpannerClientCreationOptions(b)).ToArray();

            EqualityTester.AssertEqual(options, new[] { equalOptions }, unequalOptions);
        }

        [Theory]
        [InlineData("UniverseDomain=test-domain.test", "test-domain.test", null)]
        [InlineData("Host=test-host;Port=567", null, "test-host:567")]
        [InlineData("Host=test-host", null, "test-host:443")]
        [InlineData("Port=567", null, "spanner.googleapis.com:567")]
        [InlineData("Host=test-host;Port=567;UniverseDomain=test-domain.test", "test-domain.test", "test-host:567")]
        [InlineData("Port=567;UniverseDomain=test-domain.test", "test-domain.test", "spanner.test-domain.test:567")]
        [InlineData("Data Source=projects/p1/instances/i1/databases/d1", null, null)]
        public void UniverseDomainEndpoint(string connectionString, string expectedUniverseDomain, string expectedEndpoint)
        {
            var builder = new SpannerConnectionStringBuilder(connectionString)
            {
                EnvironmentVariableProvider = (key) => null
            };
            var options = new SpannerClientCreationOptions(builder);

            // These tests are only to test the correct setting null or otherwise of UniverseDomain and Endpoint in the SpannerClientCreationOptions
            // For tests on setting the correct EffectiveEndpoint for the CallInvoker see ClientBuilderBase.EffectiveEndpoint tests in GAX
            Assert.Equal(expectedUniverseDomain, options.ClientBuilder.UniverseDomain);
            Assert.Equal(expectedEndpoint, options.ClientBuilder.Endpoint);
        }

        [Theory]
        [InlineData("Port=567", "env-domain.test", "spanner.env-domain.test:567")]
        [InlineData("Port=567;UniverseDomain=test-domain.test", "env-domain.test", "spanner.test-domain.test:567")]
        [InlineData("Port=567", "  ", "spanner.googleapis.com:567")]
        public void PortWithoutHost_Endpoint(string connectionString, string environmentUniverseDomain, string expectedEndpoint)
        {
            var builder = new SpannerConnectionStringBuilder(connectionString)
            {
                EnvironmentVariableProvider = key => key == "GOOGLE_CLOUD_UNIVERSE_DOMAIN" ? environmentUniverseDomain : null
            };
            var options = new SpannerClientCreationOptions(builder);

            Assert.Equal(expectedEndpoint, options.ClientBuilder.Endpoint);
        }

        [Theory]
        [InlineData("Host=test-host;UniverseDomain=test-domain.test", null)]
        [InlineData("Port=567;UniverseDomain=test-domain.test", null)]
        [InlineData("UniverseDomain=test-domain.test", "test-domain.test")]
        public void UniverseDomain_CredentialOverride(string connectionString, string expectedUniverseDomain)
        {
            var builder = new SpannerConnectionStringBuilder(connectionString, ChannelCredentials.Insecure)
            {
                EnvironmentVariableProvider = key => null
            };
            var options = new SpannerClientCreationOptions(builder);

            Assert.Equal(expectedUniverseDomain, options.ClientBuilder.UniverseDomain);
        }

        [Fact]
        public async Task CreateSpannerClientAsync_CredentialOverrideWithEndpointAndUniverseDomain_DoesNotThrow()
        {
            var builder = new SpannerConnectionStringBuilder("Host=test-host;UniverseDomain=test-domain.test", ChannelCredentials.Insecure);
            var options = new SpannerClientCreationOptions(builder);

            Assert.NotNull(await options.CreateSpannerClientAsync(new Spanner.V1.SpannerSettings()));
        }

        // Credential tests moved from the previous SpannerConnectionStringBuilder tests
        [Fact]
        public async Task CredentialFile()
        {
            string appFolder = AppDomain.CurrentDomain.BaseDirectory;
            string jsonFile = Path.Combine(appFolder, "SpannerEF-8dfc036f6000.json");
            Assert.True(File.Exists(jsonFile));
            var builder = new SpannerConnectionStringBuilder($"CredentialFile={jsonFile}");
            var options = new SpannerClientCreationOptions(builder);
            Assert.NotNull(await options.CreateSpannerClientAsync(new Spanner.V1.SpannerSettings()));
        }

        [Fact]
        public async Task CredentialFileRelative()
        {
            var builder = new SpannerConnectionStringBuilder("CredentialFile=SpannerEF-8dfc036f6000.json");
            var options = new SpannerClientCreationOptions(builder);
            Assert.NotNull(await options.CreateSpannerClientAsync(new Spanner.V1.SpannerSettings()));
        }

        [Fact]
        public async Task CredentialFile_WithWrongCredentialType_Fails()
        {
            var builder = new SpannerConnectionStringBuilder("CredentialFile=SpannerEF-8dfc036f6000.json;CredentialType=authorized_user");
            var options = new SpannerClientCreationOptions(builder);
            await Assert.ThrowsAsync<InvalidOperationException>(() => options.CreateSpannerClientAsync(new Spanner.V1.SpannerSettings()));
        }

        [Fact]
        public async Task CredentialFile_WithCorrectCredentialType_Succeeds()
        {
            var builder = new SpannerConnectionStringBuilder("CredentialFile=SpannerEF-8dfc036f6000.json;CredentialType=service_account");
            var options = new SpannerClientCreationOptions(builder);
            Assert.NotNull(await options.CreateSpannerClientAsync(new Spanner.V1.SpannerSettings()));
        }

        [Fact]
        public async Task CredentialFileP12Error()
        {
            var builder = new SpannerConnectionStringBuilder("CredentialFile=SpannerEF-8dfc036f6000.p12");
            var options = new SpannerClientCreationOptions(builder);
            await Assert.ThrowsAsync<FileNotFoundException>(() => options.CreateSpannerClientAsync(new Spanner.V1.SpannerSettings()));
        }

        [Fact]
        public async Task CredentialFileNotFound()
        {
            var builder = new SpannerConnectionStringBuilder("CredentialFile=..\\BadFilePath.json");
            var options = new SpannerClientCreationOptions(builder);
            await Assert.ThrowsAsync<FileNotFoundException>(() => options.CreateSpannerClientAsync(new Spanner.V1.SpannerSettings()));
        }

        [Fact]
        public async Task GetCredentialsAsync_GoogleCredential()
        {
            var credential = GoogleCredential.FromAccessToken("token", accessMethod: null);
            var builder = new SpannerConnectionStringBuilder("", credential);
            var options = new SpannerClientCreationOptions(builder);
            Assert.NotNull(await options.CreateSpannerClientAsync(new Spanner.V1.SpannerSettings()));
        }
    }
}
