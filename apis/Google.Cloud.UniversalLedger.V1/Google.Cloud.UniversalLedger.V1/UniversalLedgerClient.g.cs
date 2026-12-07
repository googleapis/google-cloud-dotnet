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

// Generated code. DO NOT EDIT!

#pragma warning disable CS8981
using gagr = Google.Api.Gax.ResourceNames;
using gax = Google.Api.Gax;
using gaxgrpc = Google.Api.Gax.Grpc;
using gcl = Google.Cloud.Location;
using grpccore = Grpc.Core;
using grpcinter = Grpc.Core.Interceptors;
using mel = Microsoft.Extensions.Logging;
using proto = Google.Protobuf;
using sc = System.Collections;
using scg = System.Collections.Generic;
using sco = System.Collections.ObjectModel;
using st = System.Threading;
using stt = System.Threading.Tasks;
using sys = System;

namespace Google.Cloud.UniversalLedger.V1
{
    /// <summary>Settings for <see cref="UniversalLedgerClient"/> instances.</summary>
    public sealed partial class UniversalLedgerSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="UniversalLedgerSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="UniversalLedgerSettings"/>.</returns>
        public static UniversalLedgerSettings GetDefault() => new UniversalLedgerSettings();

        /// <summary>Constructs a new <see cref="UniversalLedgerSettings"/> object with default settings.</summary>
        public UniversalLedgerSettings()
        {
        }

        private UniversalLedgerSettings(UniversalLedgerSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            SubmitTransactionSettings = existing.SubmitTransactionSettings;
            ListEndpointsSettings = existing.ListEndpointsSettings;
            GetEndpointSettings = existing.GetEndpointSettings;
            SubmitOperationalTransactionSettings = existing.SubmitOperationalTransactionSettings;
            QueryTransactionStateSettings = existing.QueryTransactionStateSettings;
            QueryAccountSettings = existing.QueryAccountSettings;
            QueryDataSettings = existing.QueryDataSettings;
            LocationsSettings = existing.LocationsSettings;
            OnCopy(existing);
        }

        partial void OnCopy(UniversalLedgerSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>UniversalLedgerClient.SubmitTransaction</c> and <c>UniversalLedgerClient.SubmitTransactionAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>Timeout: 60 seconds.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SubmitTransactionSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>UniversalLedgerClient.ListEndpoints</c> and <c>UniversalLedgerClient.ListEndpointsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Initial retry delay: 1000 milliseconds.</description></item>
        /// <item><description>Retry delay multiplier: 1.3</description></item>
        /// <item><description>Retry maximum delay: 10000 milliseconds.</description></item>
        /// <item><description>Maximum attempts: 5</description></item>
        /// <item>
        /// <description>Retriable status codes: <see cref="grpccore::StatusCode.Unavailable"/>.</description>
        /// </item>
        /// <item><description>Timeout: 60 seconds.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings ListEndpointsSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>UniversalLedgerClient.GetEndpoint</c> and <c>UniversalLedgerClient.GetEndpointAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Initial retry delay: 1000 milliseconds.</description></item>
        /// <item><description>Retry delay multiplier: 1.3</description></item>
        /// <item><description>Retry maximum delay: 10000 milliseconds.</description></item>
        /// <item><description>Maximum attempts: 5</description></item>
        /// <item>
        /// <description>Retriable status codes: <see cref="grpccore::StatusCode.Unavailable"/>.</description>
        /// </item>
        /// <item><description>Timeout: 60 seconds.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings GetEndpointSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>UniversalLedgerClient.SubmitOperationalTransaction</c> and
        /// <c>UniversalLedgerClient.SubmitOperationalTransactionAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>Timeout: 60 seconds.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SubmitOperationalTransactionSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>UniversalLedgerClient.QueryTransactionState</c> and <c>UniversalLedgerClient.QueryTransactionStateAsync</c>
        /// .
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Initial retry delay: 1000 milliseconds.</description></item>
        /// <item><description>Retry delay multiplier: 1.3</description></item>
        /// <item><description>Retry maximum delay: 10000 milliseconds.</description></item>
        /// <item><description>Maximum attempts: 5</description></item>
        /// <item>
        /// <description>Retriable status codes: <see cref="grpccore::StatusCode.Unavailable"/>.</description>
        /// </item>
        /// <item><description>Timeout: 60 seconds.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings QueryTransactionStateSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>UniversalLedgerClient.QueryAccount</c> and <c>UniversalLedgerClient.QueryAccountAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Initial retry delay: 1000 milliseconds.</description></item>
        /// <item><description>Retry delay multiplier: 1.3</description></item>
        /// <item><description>Retry maximum delay: 10000 milliseconds.</description></item>
        /// <item><description>Maximum attempts: 5</description></item>
        /// <item>
        /// <description>Retriable status codes: <see cref="grpccore::StatusCode.Unavailable"/>.</description>
        /// </item>
        /// <item><description>Timeout: 60 seconds.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings QueryAccountSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>UniversalLedgerClient.QueryData</c> and <c>UniversalLedgerClient.QueryDataAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Initial retry delay: 1000 milliseconds.</description></item>
        /// <item><description>Retry delay multiplier: 1.3</description></item>
        /// <item><description>Retry maximum delay: 10000 milliseconds.</description></item>
        /// <item><description>Maximum attempts: 5</description></item>
        /// <item>
        /// <description>Retriable status codes: <see cref="grpccore::StatusCode.Unavailable"/>.</description>
        /// </item>
        /// <item><description>Timeout: 60 seconds.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings QueryDataSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// The settings to use for the <see cref="gcl::LocationsClient"/> associated with the client.
        /// </summary>
        public gcl::LocationsSettings LocationsSettings { get; set; } = gcl::LocationsSettings.GetDefault();

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="UniversalLedgerSettings"/> object.</returns>
        public UniversalLedgerSettings Clone() => new UniversalLedgerSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="UniversalLedgerClient"/> to provide simple configuration of credentials, endpoint
    /// etc.
    /// </summary>
    public sealed partial class UniversalLedgerClientBuilder : gaxgrpc::ClientBuilderBase<UniversalLedgerClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public UniversalLedgerSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public UniversalLedgerClientBuilder() : base(UniversalLedgerClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref UniversalLedgerClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<UniversalLedgerClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override UniversalLedgerClient Build()
        {
            UniversalLedgerClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<UniversalLedgerClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<UniversalLedgerClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private UniversalLedgerClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return UniversalLedgerClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<UniversalLedgerClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return UniversalLedgerClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => UniversalLedgerClient.ChannelPool;
    }

    /// <summary>UniversalLedger client wrapper, for convenient use.</summary>
    /// <remarks>
    /// A service for interacting with the Google Cloud Universal Ledger.
    /// Endpoints are pre-created and managed by Google and cannot
    /// be modified by users.
    /// The names of available endpoints will be provided in the public
    /// documentation.
    /// An endpoint is a regional resource within a Universal Ledger network.
    /// Requests sent to an endpoint may be routed to different validators in the
    /// given network within the given region.
    /// </remarks>
    public abstract partial class UniversalLedgerClient
    {
        /// <summary>
        /// The default endpoint for the UniversalLedger service, which is a host of "universalledger.googleapis.com"
        /// and a port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "universalledger.googleapis.com:443";

        /// <summary>The default UniversalLedger scopes.</summary>
        /// <remarks>
        /// The default UniversalLedger scopes are:
        /// <list type="bullet">
        /// <item><description>https://www.googleapis.com/auth/cloud-platform</description></item>
        /// </list>
        /// </remarks>
        public static scg::IReadOnlyList<string> DefaultScopes { get; } = new sco::ReadOnlyCollection<string>(new string[]
        {
            "https://www.googleapis.com/auth/cloud-platform",
        });

        /// <summary>The service metadata associated with this client type.</summary>
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(UniversalLedger.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Grpc | gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="UniversalLedgerClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="UniversalLedgerClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="UniversalLedgerClient"/>.</returns>
        public static stt::Task<UniversalLedgerClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new UniversalLedgerClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="UniversalLedgerClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="UniversalLedgerClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="UniversalLedgerClient"/>.</returns>
        public static UniversalLedgerClient Create() => new UniversalLedgerClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="UniversalLedgerClient"/> which uses the specified call invoker for remote operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="UniversalLedgerSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="UniversalLedgerClient"/>.</returns>
        internal static UniversalLedgerClient Create(grpccore::CallInvoker callInvoker, UniversalLedgerSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            UniversalLedger.UniversalLedgerClient grpcClient = new UniversalLedger.UniversalLedgerClient(callInvoker);
            return new UniversalLedgerClientImpl(grpcClient, settings, logger);
        }

        /// <summary>
        /// Shuts down any channels automatically created by <see cref="Create()"/> and
        /// <see cref="CreateAsync(st::CancellationToken)"/>. Channels which weren't automatically created are not
        /// affected.
        /// </summary>
        /// <remarks>
        /// After calling this method, further calls to <see cref="Create()"/> and
        /// <see cref="CreateAsync(st::CancellationToken)"/> will create new channels, which could in turn be shut down
        /// by another call to this method.
        /// </remarks>
        /// <returns>A task representing the asynchronous shutdown operation.</returns>
        public static stt::Task ShutdownDefaultChannelsAsync() => ChannelPool.ShutdownChannelsAsync();

        /// <summary>The underlying gRPC UniversalLedger client</summary>
        public virtual UniversalLedger.UniversalLedgerClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>The <see cref="gcl::LocationsClient"/> associated with this client.</summary>
        public virtual gcl::LocationsClient LocationsClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Submits a transaction to the network.
        /// The request is first validated for basic correctness. If validation fails,
        /// the request will fail immediately.
        /// If validation succeeds, this method returns only after the transaction has
        /// been replicated across a majority of validators in the network, or until
        /// the request fails.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SubmitTransactionResponse SubmitTransaction(SubmitTransactionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Submits a transaction to the network.
        /// The request is first validated for basic correctness. If validation fails,
        /// the request will fail immediately.
        /// If validation succeeds, this method returns only after the transaction has
        /// been replicated across a majority of validators in the network, or until
        /// the request fails.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SubmitTransactionResponse> SubmitTransactionAsync(SubmitTransactionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Submits a transaction to the network.
        /// The request is first validated for basic correctness. If validation fails,
        /// the request will fail immediately.
        /// If validation succeeds, this method returns only after the transaction has
        /// been replicated across a majority of validators in the network, or until
        /// the request fails.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SubmitTransactionResponse> SubmitTransactionAsync(SubmitTransactionRequest request, st::CancellationToken cancellationToken) =>
            SubmitTransactionAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Submits a transaction to the network.
        /// The request is first validated for basic correctness. If validation fails,
        /// the request will fail immediately.
        /// If validation succeeds, this method returns only after the transaction has
        /// been replicated across a majority of validators in the network, or until
        /// the request fails.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to submit the transaction to.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="serializedSignedTransaction">
        /// Required. A protobuf serialized
        /// [SignedTransaction][google.cloud.universalledger.v1.SignedTransaction] to
        /// submit to the ledger. Using a serialized format ensures that all validators
        /// compute the same transaction ID as the SHA-256 digest of the serialized
        /// bytes.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SubmitTransactionResponse SubmitTransaction(string endpoint, proto::ByteString serializedSignedTransaction, gaxgrpc::CallSettings callSettings = null) =>
            SubmitTransaction(new SubmitTransactionRequest
            {
                Endpoint = gax::GaxPreconditions.CheckNotNullOrEmpty(endpoint, nameof(endpoint)),
                SerializedSignedTransaction = gax::GaxPreconditions.CheckNotNull(serializedSignedTransaction, nameof(serializedSignedTransaction)),
            }, callSettings);

        /// <summary>
        /// Submits a transaction to the network.
        /// The request is first validated for basic correctness. If validation fails,
        /// the request will fail immediately.
        /// If validation succeeds, this method returns only after the transaction has
        /// been replicated across a majority of validators in the network, or until
        /// the request fails.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to submit the transaction to.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="serializedSignedTransaction">
        /// Required. A protobuf serialized
        /// [SignedTransaction][google.cloud.universalledger.v1.SignedTransaction] to
        /// submit to the ledger. Using a serialized format ensures that all validators
        /// compute the same transaction ID as the SHA-256 digest of the serialized
        /// bytes.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SubmitTransactionResponse> SubmitTransactionAsync(string endpoint, proto::ByteString serializedSignedTransaction, gaxgrpc::CallSettings callSettings = null) =>
            SubmitTransactionAsync(new SubmitTransactionRequest
            {
                Endpoint = gax::GaxPreconditions.CheckNotNullOrEmpty(endpoint, nameof(endpoint)),
                SerializedSignedTransaction = gax::GaxPreconditions.CheckNotNull(serializedSignedTransaction, nameof(serializedSignedTransaction)),
            }, callSettings);

        /// <summary>
        /// Submits a transaction to the network.
        /// The request is first validated for basic correctness. If validation fails,
        /// the request will fail immediately.
        /// If validation succeeds, this method returns only after the transaction has
        /// been replicated across a majority of validators in the network, or until
        /// the request fails.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to submit the transaction to.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="serializedSignedTransaction">
        /// Required. A protobuf serialized
        /// [SignedTransaction][google.cloud.universalledger.v1.SignedTransaction] to
        /// submit to the ledger. Using a serialized format ensures that all validators
        /// compute the same transaction ID as the SHA-256 digest of the serialized
        /// bytes.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SubmitTransactionResponse> SubmitTransactionAsync(string endpoint, proto::ByteString serializedSignedTransaction, st::CancellationToken cancellationToken) =>
            SubmitTransactionAsync(endpoint, serializedSignedTransaction, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Lists all endpoints for a given project and location.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="Endpoint"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListEndpointsResponse, Endpoint> ListEndpoints(ListEndpointsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists all endpoints for a given project and location.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="Endpoint"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListEndpointsResponse, Endpoint> ListEndpointsAsync(ListEndpointsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists all endpoints for a given project and location.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of endpoints.
        /// Format: `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="pageToken">
        /// The token returned from the previous request. A value of <c>null</c> or an empty string retrieves the first
        /// page.
        /// </param>
        /// <param name="pageSize">
        /// The size of page to request. The response will not be larger than this, but may be smaller. A value of
        /// <c>null</c> or <c>0</c> uses a server-defined page size.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="Endpoint"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListEndpointsResponse, Endpoint> ListEndpoints(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListEndpointsRequest request = new ListEndpointsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListEndpoints(request, callSettings);
        }

        /// <summary>
        /// Lists all endpoints for a given project and location.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of endpoints.
        /// Format: `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="pageToken">
        /// The token returned from the previous request. A value of <c>null</c> or an empty string retrieves the first
        /// page.
        /// </param>
        /// <param name="pageSize">
        /// The size of page to request. The response will not be larger than this, but may be smaller. A value of
        /// <c>null</c> or <c>0</c> uses a server-defined page size.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="Endpoint"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListEndpointsResponse, Endpoint> ListEndpointsAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListEndpointsRequest request = new ListEndpointsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListEndpointsAsync(request, callSettings);
        }

        /// <summary>
        /// Lists all endpoints for a given project and location.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of endpoints.
        /// Format: `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="pageToken">
        /// The token returned from the previous request. A value of <c>null</c> or an empty string retrieves the first
        /// page.
        /// </param>
        /// <param name="pageSize">
        /// The size of page to request. The response will not be larger than this, but may be smaller. A value of
        /// <c>null</c> or <c>0</c> uses a server-defined page size.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="Endpoint"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListEndpointsResponse, Endpoint> ListEndpoints(gagr::LocationName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListEndpointsRequest request = new ListEndpointsRequest
            {
                ParentAsLocationName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListEndpoints(request, callSettings);
        }

        /// <summary>
        /// Lists all endpoints for a given project and location.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of endpoints.
        /// Format: `projects/{project}/locations/{location}`
        /// </param>
        /// <param name="pageToken">
        /// The token returned from the previous request. A value of <c>null</c> or an empty string retrieves the first
        /// page.
        /// </param>
        /// <param name="pageSize">
        /// The size of page to request. The response will not be larger than this, but may be smaller. A value of
        /// <c>null</c> or <c>0</c> uses a server-defined page size.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="Endpoint"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListEndpointsResponse, Endpoint> ListEndpointsAsync(gagr::LocationName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListEndpointsRequest request = new ListEndpointsRequest
            {
                ParentAsLocationName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListEndpointsAsync(request, callSettings);
        }

        /// <summary>
        /// Gets the details of a specific endpoint.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Endpoint GetEndpoint(GetEndpointRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets the details of a specific endpoint.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Endpoint> GetEndpointAsync(GetEndpointRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets the details of a specific endpoint.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Endpoint> GetEndpointAsync(GetEndpointRequest request, st::CancellationToken cancellationToken) =>
            GetEndpointAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets the details of a specific endpoint.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the endpoint to retrieve.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Endpoint GetEndpoint(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetEndpoint(new GetEndpointRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the details of a specific endpoint.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the endpoint to retrieve.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Endpoint> GetEndpointAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetEndpointAsync(new GetEndpointRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the details of a specific endpoint.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the endpoint to retrieve.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Endpoint> GetEndpointAsync(string name, st::CancellationToken cancellationToken) =>
            GetEndpointAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets the details of a specific endpoint.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the endpoint to retrieve.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Endpoint GetEndpoint(EndpointName name, gaxgrpc::CallSettings callSettings = null) =>
            GetEndpoint(new GetEndpointRequest
            {
                EndpointName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the details of a specific endpoint.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the endpoint to retrieve.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Endpoint> GetEndpointAsync(EndpointName name, gaxgrpc::CallSettings callSettings = null) =>
            GetEndpointAsync(new GetEndpointRequest
            {
                EndpointName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the details of a specific endpoint.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the endpoint to retrieve.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Endpoint> GetEndpointAsync(EndpointName name, st::CancellationToken cancellationToken) =>
            GetEndpointAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Submits an operational transaction to the network.
        /// This method returns only after the transaction has been replicated across a
        /// majority of validators in the network, or if the transaction fails.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SubmitOperationalTransactionResponse SubmitOperationalTransaction(SubmitOperationalTransactionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Submits an operational transaction to the network.
        /// This method returns only after the transaction has been replicated across a
        /// majority of validators in the network, or if the transaction fails.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SubmitOperationalTransactionResponse> SubmitOperationalTransactionAsync(SubmitOperationalTransactionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Submits an operational transaction to the network.
        /// This method returns only after the transaction has been replicated across a
        /// majority of validators in the network, or if the transaction fails.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SubmitOperationalTransactionResponse> SubmitOperationalTransactionAsync(SubmitOperationalTransactionRequest request, st::CancellationToken cancellationToken) =>
            SubmitOperationalTransactionAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Submits an operational transaction to the network.
        /// This method returns only after the transaction has been replicated across a
        /// majority of validators in the network, or if the transaction fails.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="serializedSignedOperationalTransaction">
        /// Required. A protobuf serialized
        /// [SignedTransaction][google.cloud.universalledger.v1.SignedTransaction] to
        /// submit to the ledger. The enclosed client transaction must be an
        /// operational transaction, and the sender must be the platform operator.
        /// Using a serialized format ensures that all validators compute the same
        /// transaction ID as the SHA-256 digest of the serialized bytes.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SubmitOperationalTransactionResponse SubmitOperationalTransaction(string endpoint, proto::ByteString serializedSignedOperationalTransaction, gaxgrpc::CallSettings callSettings = null) =>
            SubmitOperationalTransaction(new SubmitOperationalTransactionRequest
            {
                Endpoint = gax::GaxPreconditions.CheckNotNullOrEmpty(endpoint, nameof(endpoint)),
                SerializedSignedOperationalTransaction = gax::GaxPreconditions.CheckNotNull(serializedSignedOperationalTransaction, nameof(serializedSignedOperationalTransaction)),
            }, callSettings);

        /// <summary>
        /// Submits an operational transaction to the network.
        /// This method returns only after the transaction has been replicated across a
        /// majority of validators in the network, or if the transaction fails.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="serializedSignedOperationalTransaction">
        /// Required. A protobuf serialized
        /// [SignedTransaction][google.cloud.universalledger.v1.SignedTransaction] to
        /// submit to the ledger. The enclosed client transaction must be an
        /// operational transaction, and the sender must be the platform operator.
        /// Using a serialized format ensures that all validators compute the same
        /// transaction ID as the SHA-256 digest of the serialized bytes.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SubmitOperationalTransactionResponse> SubmitOperationalTransactionAsync(string endpoint, proto::ByteString serializedSignedOperationalTransaction, gaxgrpc::CallSettings callSettings = null) =>
            SubmitOperationalTransactionAsync(new SubmitOperationalTransactionRequest
            {
                Endpoint = gax::GaxPreconditions.CheckNotNullOrEmpty(endpoint, nameof(endpoint)),
                SerializedSignedOperationalTransaction = gax::GaxPreconditions.CheckNotNull(serializedSignedOperationalTransaction, nameof(serializedSignedOperationalTransaction)),
            }, callSettings);

        /// <summary>
        /// Submits an operational transaction to the network.
        /// This method returns only after the transaction has been replicated across a
        /// majority of validators in the network, or if the transaction fails.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="serializedSignedOperationalTransaction">
        /// Required. A protobuf serialized
        /// [SignedTransaction][google.cloud.universalledger.v1.SignedTransaction] to
        /// submit to the ledger. The enclosed client transaction must be an
        /// operational transaction, and the sender must be the platform operator.
        /// Using a serialized format ensures that all validators compute the same
        /// transaction ID as the SHA-256 digest of the serialized bytes.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SubmitOperationalTransactionResponse> SubmitOperationalTransactionAsync(string endpoint, proto::ByteString serializedSignedOperationalTransaction, st::CancellationToken cancellationToken) =>
            SubmitOperationalTransactionAsync(endpoint, serializedSignedOperationalTransaction, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries the state of a transaction. This method can be
        /// called for any transaction submitted to the network. The returned
        /// transaction details may vary between calls, because an endpoint may route
        /// requests to different validators within the network and region, and the
        /// validators may not be at the same round ID at any given time.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual QueryTransactionStateResponse QueryTransactionState(QueryTransactionStateRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries the state of a transaction. This method can be
        /// called for any transaction submitted to the network. The returned
        /// transaction details may vary between calls, because an endpoint may route
        /// requests to different validators within the network and region, and the
        /// validators may not be at the same round ID at any given time.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual stt::Task<QueryTransactionStateResponse> QueryTransactionStateAsync(QueryTransactionStateRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries the state of a transaction. This method can be
        /// called for any transaction submitted to the network. The returned
        /// transaction details may vary between calls, because an endpoint may route
        /// requests to different validators within the network and region, and the
        /// validators may not be at the same round ID at any given time.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual stt::Task<QueryTransactionStateResponse> QueryTransactionStateAsync(QueryTransactionStateRequest request, st::CancellationToken cancellationToken) =>
            QueryTransactionStateAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries the state of a transaction. This method can be
        /// called for any transaction submitted to the network. The returned
        /// transaction details may vary between calls, because an endpoint may route
        /// requests to different validators within the network and region, and the
        /// validators may not be at the same round ID at any given time.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="transactionDigestHex">
        /// Required. The transaction ID to get the state of.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual QueryTransactionStateResponse QueryTransactionState(string endpoint, string transactionDigestHex, gaxgrpc::CallSettings callSettings = null) =>
            QueryTransactionState(new QueryTransactionStateRequest
            {
                Endpoint = gax::GaxPreconditions.CheckNotNullOrEmpty(endpoint, nameof(endpoint)),
                TransactionDigestHex = gax::GaxPreconditions.CheckNotNullOrEmpty(transactionDigestHex, nameof(transactionDigestHex)),
            }, callSettings);

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries the state of a transaction. This method can be
        /// called for any transaction submitted to the network. The returned
        /// transaction details may vary between calls, because an endpoint may route
        /// requests to different validators within the network and region, and the
        /// validators may not be at the same round ID at any given time.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="transactionDigestHex">
        /// Required. The transaction ID to get the state of.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual stt::Task<QueryTransactionStateResponse> QueryTransactionStateAsync(string endpoint, string transactionDigestHex, gaxgrpc::CallSettings callSettings = null) =>
            QueryTransactionStateAsync(new QueryTransactionStateRequest
            {
                Endpoint = gax::GaxPreconditions.CheckNotNullOrEmpty(endpoint, nameof(endpoint)),
                TransactionDigestHex = gax::GaxPreconditions.CheckNotNullOrEmpty(transactionDigestHex, nameof(transactionDigestHex)),
            }, callSettings);

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries the state of a transaction. This method can be
        /// called for any transaction submitted to the network. The returned
        /// transaction details may vary between calls, because an endpoint may route
        /// requests to different validators within the network and region, and the
        /// validators may not be at the same round ID at any given time.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="transactionDigestHex">
        /// Required. The transaction ID to get the state of.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual stt::Task<QueryTransactionStateResponse> QueryTransactionStateAsync(string endpoint, string transactionDigestHex, st::CancellationToken cancellationToken) =>
            QueryTransactionStateAsync(endpoint, transactionDigestHex, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries all the information stored about an account in the
        /// network. The returned account details may vary between calls, because an
        /// endpoint may route requests to different validators within the network and
        /// region, and the validators may not be at the same round ID at any given
        /// time.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual QueryAccountResponse QueryAccount(QueryAccountRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries all the information stored about an account in the
        /// network. The returned account details may vary between calls, because an
        /// endpoint may route requests to different validators within the network and
        /// region, and the validators may not be at the same round ID at any given
        /// time.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual stt::Task<QueryAccountResponse> QueryAccountAsync(QueryAccountRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries all the information stored about an account in the
        /// network. The returned account details may vary between calls, because an
        /// endpoint may route requests to different validators within the network and
        /// region, and the validators may not be at the same round ID at any given
        /// time.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual stt::Task<QueryAccountResponse> QueryAccountAsync(QueryAccountRequest request, st::CancellationToken cancellationToken) =>
            QueryAccountAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries all the information stored about an account in the
        /// network. The returned account details may vary between calls, because an
        /// endpoint may route requests to different validators within the network and
        /// region, and the validators may not be at the same round ID at any given
        /// time.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="accountId">
        /// Required. The account ID to get information about. The value is limited to
        /// 60 characters.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual QueryAccountResponse QueryAccount(string endpoint, string accountId, gaxgrpc::CallSettings callSettings = null) =>
            QueryAccount(new QueryAccountRequest
            {
                Endpoint = gax::GaxPreconditions.CheckNotNullOrEmpty(endpoint, nameof(endpoint)),
                AccountId = gax::GaxPreconditions.CheckNotNullOrEmpty(accountId, nameof(accountId)),
            }, callSettings);

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries all the information stored about an account in the
        /// network. The returned account details may vary between calls, because an
        /// endpoint may route requests to different validators within the network and
        /// region, and the validators may not be at the same round ID at any given
        /// time.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="accountId">
        /// Required. The account ID to get information about. The value is limited to
        /// 60 characters.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual stt::Task<QueryAccountResponse> QueryAccountAsync(string endpoint, string accountId, gaxgrpc::CallSettings callSettings = null) =>
            QueryAccountAsync(new QueryAccountRequest
            {
                Endpoint = gax::GaxPreconditions.CheckNotNullOrEmpty(endpoint, nameof(endpoint)),
                AccountId = gax::GaxPreconditions.CheckNotNullOrEmpty(accountId, nameof(accountId)),
            }, callSettings);

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries all the information stored about an account in the
        /// network. The returned account details may vary between calls, because an
        /// endpoint may route requests to different validators within the network and
        /// region, and the validators may not be at the same round ID at any given
        /// time.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="accountId">
        /// Required. The account ID to get information about. The value is limited to
        /// 60 characters.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        [sys::ObsoleteAttribute]
        public virtual stt::Task<QueryAccountResponse> QueryAccountAsync(string endpoint, string accountId, st::CancellationToken cancellationToken) =>
            QueryAccountAsync(endpoint, accountId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Queries the network for information stored on the ledger,
        /// such as accounts and transactions.
        /// 
        /// Access to certain sensitive fields, such as account balances, may be
        /// restricted based on the identity of the sender derived from the signature
        /// in the request. If the sender lacks permission, sensitive fields will be
        /// redacted from the response and reported in the `redacted_fields` field.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual QueryDataResponse QueryData(QueryDataRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Queries the network for information stored on the ledger,
        /// such as accounts and transactions.
        /// 
        /// Access to certain sensitive fields, such as account balances, may be
        /// restricted based on the identity of the sender derived from the signature
        /// in the request. If the sender lacks permission, sensitive fields will be
        /// redacted from the response and reported in the `redacted_fields` field.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<QueryDataResponse> QueryDataAsync(QueryDataRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Queries the network for information stored on the ledger,
        /// such as accounts and transactions.
        /// 
        /// Access to certain sensitive fields, such as account balances, may be
        /// restricted based on the identity of the sender derived from the signature
        /// in the request. If the sender lacks permission, sensitive fields will be
        /// redacted from the response and reported in the `redacted_fields` field.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<QueryDataResponse> QueryDataAsync(QueryDataRequest request, st::CancellationToken cancellationToken) =>
            QueryDataAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Queries the network for information stored on the ledger,
        /// such as accounts and transactions.
        /// 
        /// Access to certain sensitive fields, such as account balances, may be
        /// restricted based on the identity of the sender derived from the signature
        /// in the request. If the sender lacks permission, sensitive fields will be
        /// redacted from the response and reported in the `redacted_fields` field.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="serializedSignedQueryRequest">
        /// Required. A protobuf serialized
        /// [SignedQueryRequest][google.cloud.universalledger.v1.SignedQueryRequest] to
        /// query the Universal Ledger network.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual QueryDataResponse QueryData(string endpoint, proto::ByteString serializedSignedQueryRequest, gaxgrpc::CallSettings callSettings = null) =>
            QueryData(new QueryDataRequest
            {
                Endpoint = gax::GaxPreconditions.CheckNotNullOrEmpty(endpoint, nameof(endpoint)),
                SerializedSignedQueryRequest = gax::GaxPreconditions.CheckNotNull(serializedSignedQueryRequest, nameof(serializedSignedQueryRequest)),
            }, callSettings);

        /// <summary>
        /// Queries the network for information stored on the ledger,
        /// such as accounts and transactions.
        /// 
        /// Access to certain sensitive fields, such as account balances, may be
        /// restricted based on the identity of the sender derived from the signature
        /// in the request. If the sender lacks permission, sensitive fields will be
        /// redacted from the response and reported in the `redacted_fields` field.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="serializedSignedQueryRequest">
        /// Required. A protobuf serialized
        /// [SignedQueryRequest][google.cloud.universalledger.v1.SignedQueryRequest] to
        /// query the Universal Ledger network.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<QueryDataResponse> QueryDataAsync(string endpoint, proto::ByteString serializedSignedQueryRequest, gaxgrpc::CallSettings callSettings = null) =>
            QueryDataAsync(new QueryDataRequest
            {
                Endpoint = gax::GaxPreconditions.CheckNotNullOrEmpty(endpoint, nameof(endpoint)),
                SerializedSignedQueryRequest = gax::GaxPreconditions.CheckNotNull(serializedSignedQueryRequest, nameof(serializedSignedQueryRequest)),
            }, callSettings);

        /// <summary>
        /// Queries the network for information stored on the ledger,
        /// such as accounts and transactions.
        /// 
        /// Access to certain sensitive fields, such as account balances, may be
        /// restricted based on the identity of the sender derived from the signature
        /// in the request. If the sender lacks permission, sensitive fields will be
        /// redacted from the response and reported in the `redacted_fields` field.
        /// </summary>
        /// <param name="endpoint">
        /// Required. The endpoint to serve the request.
        /// Format: `projects/{project}/locations/{location}/endpoints/{endpoint}`
        /// The location is a region.
        /// </param>
        /// <param name="serializedSignedQueryRequest">
        /// Required. A protobuf serialized
        /// [SignedQueryRequest][google.cloud.universalledger.v1.SignedQueryRequest] to
        /// query the Universal Ledger network.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<QueryDataResponse> QueryDataAsync(string endpoint, proto::ByteString serializedSignedQueryRequest, st::CancellationToken cancellationToken) =>
            QueryDataAsync(endpoint, serializedSignedQueryRequest, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));
    }

    /// <summary>UniversalLedger client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// A service for interacting with the Google Cloud Universal Ledger.
    /// Endpoints are pre-created and managed by Google and cannot
    /// be modified by users.
    /// The names of available endpoints will be provided in the public
    /// documentation.
    /// An endpoint is a regional resource within a Universal Ledger network.
    /// Requests sent to an endpoint may be routed to different validators in the
    /// given network within the given region.
    /// </remarks>
    public sealed partial class UniversalLedgerClientImpl : UniversalLedgerClient
    {
        private readonly gaxgrpc::ApiCall<SubmitTransactionRequest, SubmitTransactionResponse> _callSubmitTransaction;

        private readonly gaxgrpc::ApiCall<ListEndpointsRequest, ListEndpointsResponse> _callListEndpoints;

        private readonly gaxgrpc::ApiCall<GetEndpointRequest, Endpoint> _callGetEndpoint;

        private readonly gaxgrpc::ApiCall<SubmitOperationalTransactionRequest, SubmitOperationalTransactionResponse> _callSubmitOperationalTransaction;

        private readonly gaxgrpc::ApiCall<QueryTransactionStateRequest, QueryTransactionStateResponse> _callQueryTransactionState;

        private readonly gaxgrpc::ApiCall<QueryAccountRequest, QueryAccountResponse> _callQueryAccount;

        private readonly gaxgrpc::ApiCall<QueryDataRequest, QueryDataResponse> _callQueryData;

        /// <summary>
        /// Constructs a client wrapper for the UniversalLedger service, with the specified gRPC client and settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">The base <see cref="UniversalLedgerSettings"/> used within this client.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public UniversalLedgerClientImpl(UniversalLedger.UniversalLedgerClient grpcClient, UniversalLedgerSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            UniversalLedgerSettings effectiveSettings = settings ?? UniversalLedgerSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            LocationsClient = new gcl::LocationsClientImpl(grpcClient.CreateLocationsClient(), effectiveSettings.LocationsSettings, logger);
            _callSubmitTransaction = clientHelper.BuildApiCall<SubmitTransactionRequest, SubmitTransactionResponse>("SubmitTransaction", grpcClient.SubmitTransactionAsync, grpcClient.SubmitTransaction, effectiveSettings.SubmitTransactionSettings).WithGoogleRequestParam("endpoint", request => request.Endpoint);
            Modify_ApiCall(ref _callSubmitTransaction);
            Modify_SubmitTransactionApiCall(ref _callSubmitTransaction);
            _callListEndpoints = clientHelper.BuildApiCall<ListEndpointsRequest, ListEndpointsResponse>("ListEndpoints", grpcClient.ListEndpointsAsync, grpcClient.ListEndpoints, effectiveSettings.ListEndpointsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListEndpoints);
            Modify_ListEndpointsApiCall(ref _callListEndpoints);
            _callGetEndpoint = clientHelper.BuildApiCall<GetEndpointRequest, Endpoint>("GetEndpoint", grpcClient.GetEndpointAsync, grpcClient.GetEndpoint, effectiveSettings.GetEndpointSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetEndpoint);
            Modify_GetEndpointApiCall(ref _callGetEndpoint);
            _callSubmitOperationalTransaction = clientHelper.BuildApiCall<SubmitOperationalTransactionRequest, SubmitOperationalTransactionResponse>("SubmitOperationalTransaction", grpcClient.SubmitOperationalTransactionAsync, grpcClient.SubmitOperationalTransaction, effectiveSettings.SubmitOperationalTransactionSettings).WithGoogleRequestParam("endpoint", request => request.Endpoint);
            Modify_ApiCall(ref _callSubmitOperationalTransaction);
            Modify_SubmitOperationalTransactionApiCall(ref _callSubmitOperationalTransaction);
#pragma warning disable CS0612
            _callQueryTransactionState = clientHelper.BuildApiCall<QueryTransactionStateRequest, QueryTransactionStateResponse>("QueryTransactionState", grpcClient.QueryTransactionStateAsync, grpcClient.QueryTransactionState, effectiveSettings.QueryTransactionStateSettings).WithGoogleRequestParam("endpoint", request => request.Endpoint);
#pragma warning restore CS0612
            Modify_ApiCall(ref _callQueryTransactionState);
            Modify_QueryTransactionStateApiCall(ref _callQueryTransactionState);
#pragma warning disable CS0612
            _callQueryAccount = clientHelper.BuildApiCall<QueryAccountRequest, QueryAccountResponse>("QueryAccount", grpcClient.QueryAccountAsync, grpcClient.QueryAccount, effectiveSettings.QueryAccountSettings).WithGoogleRequestParam("endpoint", request => request.Endpoint);
#pragma warning restore CS0612
            Modify_ApiCall(ref _callQueryAccount);
            Modify_QueryAccountApiCall(ref _callQueryAccount);
            _callQueryData = clientHelper.BuildApiCall<QueryDataRequest, QueryDataResponse>("QueryData", grpcClient.QueryDataAsync, grpcClient.QueryData, effectiveSettings.QueryDataSettings).WithGoogleRequestParam("endpoint", request => request.Endpoint);
            Modify_ApiCall(ref _callQueryData);
            Modify_QueryDataApiCall(ref _callQueryData);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_SubmitTransactionApiCall(ref gaxgrpc::ApiCall<SubmitTransactionRequest, SubmitTransactionResponse> call);

        partial void Modify_ListEndpointsApiCall(ref gaxgrpc::ApiCall<ListEndpointsRequest, ListEndpointsResponse> call);

        partial void Modify_GetEndpointApiCall(ref gaxgrpc::ApiCall<GetEndpointRequest, Endpoint> call);

        partial void Modify_SubmitOperationalTransactionApiCall(ref gaxgrpc::ApiCall<SubmitOperationalTransactionRequest, SubmitOperationalTransactionResponse> call);

        partial void Modify_QueryTransactionStateApiCall(ref gaxgrpc::ApiCall<QueryTransactionStateRequest, QueryTransactionStateResponse> call);

        partial void Modify_QueryAccountApiCall(ref gaxgrpc::ApiCall<QueryAccountRequest, QueryAccountResponse> call);

        partial void Modify_QueryDataApiCall(ref gaxgrpc::ApiCall<QueryDataRequest, QueryDataResponse> call);

        partial void OnConstruction(UniversalLedger.UniversalLedgerClient grpcClient, UniversalLedgerSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC UniversalLedger client</summary>
        public override UniversalLedger.UniversalLedgerClient GrpcClient { get; }

        /// <summary>The <see cref="gcl::LocationsClient"/> associated with this client.</summary>
        public override gcl::LocationsClient LocationsClient { get; }

        partial void Modify_SubmitTransactionRequest(ref SubmitTransactionRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListEndpointsRequest(ref ListEndpointsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_GetEndpointRequest(ref GetEndpointRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SubmitOperationalTransactionRequest(ref SubmitOperationalTransactionRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_QueryTransactionStateRequest(ref QueryTransactionStateRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_QueryAccountRequest(ref QueryAccountRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_QueryDataRequest(ref QueryDataRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>
        /// Submits a transaction to the network.
        /// The request is first validated for basic correctness. If validation fails,
        /// the request will fail immediately.
        /// If validation succeeds, this method returns only after the transaction has
        /// been replicated across a majority of validators in the network, or until
        /// the request fails.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override SubmitTransactionResponse SubmitTransaction(SubmitTransactionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SubmitTransactionRequest(ref request, ref callSettings);
            return _callSubmitTransaction.Sync(request, callSettings);
        }

        /// <summary>
        /// Submits a transaction to the network.
        /// The request is first validated for basic correctness. If validation fails,
        /// the request will fail immediately.
        /// If validation succeeds, this method returns only after the transaction has
        /// been replicated across a majority of validators in the network, or until
        /// the request fails.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<SubmitTransactionResponse> SubmitTransactionAsync(SubmitTransactionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SubmitTransactionRequest(ref request, ref callSettings);
            return _callSubmitTransaction.Async(request, callSettings);
        }

        /// <summary>
        /// Lists all endpoints for a given project and location.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="Endpoint"/> resources.</returns>
        public override gax::PagedEnumerable<ListEndpointsResponse, Endpoint> ListEndpoints(ListEndpointsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListEndpointsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListEndpointsRequest, ListEndpointsResponse, Endpoint>(_callListEndpoints, request, callSettings);
        }

        /// <summary>
        /// Lists all endpoints for a given project and location.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="Endpoint"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListEndpointsResponse, Endpoint> ListEndpointsAsync(ListEndpointsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListEndpointsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListEndpointsRequest, ListEndpointsResponse, Endpoint>(_callListEndpoints, request, callSettings);
        }

        /// <summary>
        /// Gets the details of a specific endpoint.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override Endpoint GetEndpoint(GetEndpointRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetEndpointRequest(ref request, ref callSettings);
            return _callGetEndpoint.Sync(request, callSettings);
        }

        /// <summary>
        /// Gets the details of a specific endpoint.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<Endpoint> GetEndpointAsync(GetEndpointRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetEndpointRequest(ref request, ref callSettings);
            return _callGetEndpoint.Async(request, callSettings);
        }

        /// <summary>
        /// Submits an operational transaction to the network.
        /// This method returns only after the transaction has been replicated across a
        /// majority of validators in the network, or if the transaction fails.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override SubmitOperationalTransactionResponse SubmitOperationalTransaction(SubmitOperationalTransactionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SubmitOperationalTransactionRequest(ref request, ref callSettings);
            return _callSubmitOperationalTransaction.Sync(request, callSettings);
        }

        /// <summary>
        /// Submits an operational transaction to the network.
        /// This method returns only after the transaction has been replicated across a
        /// majority of validators in the network, or if the transaction fails.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<SubmitOperationalTransactionResponse> SubmitOperationalTransactionAsync(SubmitOperationalTransactionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SubmitOperationalTransactionRequest(ref request, ref callSettings);
            return _callSubmitOperationalTransaction.Async(request, callSettings);
        }

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries the state of a transaction. This method can be
        /// called for any transaction submitted to the network. The returned
        /// transaction details may vary between calls, because an endpoint may route
        /// requests to different validators within the network and region, and the
        /// validators may not be at the same round ID at any given time.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        [sys::ObsoleteAttribute]
        public override QueryTransactionStateResponse QueryTransactionState(QueryTransactionStateRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_QueryTransactionStateRequest(ref request, ref callSettings);
            return _callQueryTransactionState.Sync(request, callSettings);
        }

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries the state of a transaction. This method can be
        /// called for any transaction submitted to the network. The returned
        /// transaction details may vary between calls, because an endpoint may route
        /// requests to different validators within the network and region, and the
        /// validators may not be at the same round ID at any given time.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        [sys::ObsoleteAttribute]
        public override stt::Task<QueryTransactionStateResponse> QueryTransactionStateAsync(QueryTransactionStateRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_QueryTransactionStateRequest(ref request, ref callSettings);
            return _callQueryTransactionState.Async(request, callSettings);
        }

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries all the information stored about an account in the
        /// network. The returned account details may vary between calls, because an
        /// endpoint may route requests to different validators within the network and
        /// region, and the validators may not be at the same round ID at any given
        /// time.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        [sys::ObsoleteAttribute]
        public override QueryAccountResponse QueryAccount(QueryAccountRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_QueryAccountRequest(ref request, ref callSettings);
            return _callQueryAccount.Sync(request, callSettings);
        }

        /// <summary>
        /// Deprecated: Use the
        /// [QueryData][google.cloud.universalledger.v1.UniversalLedger.QueryData]
        /// method instead. Queries all the information stored about an account in the
        /// network. The returned account details may vary between calls, because an
        /// endpoint may route requests to different validators within the network and
        /// region, and the validators may not be at the same round ID at any given
        /// time.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        [sys::ObsoleteAttribute]
        public override stt::Task<QueryAccountResponse> QueryAccountAsync(QueryAccountRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_QueryAccountRequest(ref request, ref callSettings);
            return _callQueryAccount.Async(request, callSettings);
        }

        /// <summary>
        /// Queries the network for information stored on the ledger,
        /// such as accounts and transactions.
        /// 
        /// Access to certain sensitive fields, such as account balances, may be
        /// restricted based on the identity of the sender derived from the signature
        /// in the request. If the sender lacks permission, sensitive fields will be
        /// redacted from the response and reported in the `redacted_fields` field.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override QueryDataResponse QueryData(QueryDataRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_QueryDataRequest(ref request, ref callSettings);
            return _callQueryData.Sync(request, callSettings);
        }

        /// <summary>
        /// Queries the network for information stored on the ledger,
        /// such as accounts and transactions.
        /// 
        /// Access to certain sensitive fields, such as account balances, may be
        /// restricted based on the identity of the sender derived from the signature
        /// in the request. If the sender lacks permission, sensitive fields will be
        /// redacted from the response and reported in the `redacted_fields` field.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<QueryDataResponse> QueryDataAsync(QueryDataRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_QueryDataRequest(ref request, ref callSettings);
            return _callQueryData.Async(request, callSettings);
        }
    }

    public partial class ListEndpointsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListEndpointsResponse : gaxgrpc::IPageResponse<Endpoint>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<Endpoint> GetEnumerator() => Endpoints.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public static partial class UniversalLedger
    {
        public partial class UniversalLedgerClient
        {
            /// <summary>
            /// Creates a new instance of <see cref="gcl::Locations.LocationsClient"/> using the same call invoker as
            /// this client.
            /// </summary>
            /// <returns>
            /// A new <see cref="gcl::Locations.LocationsClient"/> for the same target as this client.
            /// </returns>
            public virtual gcl::Locations.LocationsClient CreateLocationsClient() =>
                new gcl::Locations.LocationsClient(CallInvoker);
        }
    }
}
