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
using gax = Google.Api.Gax;
using gaxgrpc = Google.Api.Gax.Grpc;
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

namespace Google.Ads.AdManager.V1
{
    /// <summary>Settings for <see cref="ExchangeBrandServiceClient"/> instances.</summary>
    public sealed partial class ExchangeBrandServiceSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="ExchangeBrandServiceSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="ExchangeBrandServiceSettings"/>.</returns>
        public static ExchangeBrandServiceSettings GetDefault() => new ExchangeBrandServiceSettings();

        /// <summary>Constructs a new <see cref="ExchangeBrandServiceSettings"/> object with default settings.</summary>
        public ExchangeBrandServiceSettings()
        {
        }

        private ExchangeBrandServiceSettings(ExchangeBrandServiceSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            GetExchangeBrandSettings = existing.GetExchangeBrandSettings;
            ListExchangeBrandsSettings = existing.ListExchangeBrandsSettings;
            OnCopy(existing);
        }

        partial void OnCopy(ExchangeBrandServiceSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ExchangeBrandServiceClient.GetExchangeBrand</c> and <c>ExchangeBrandServiceClient.GetExchangeBrandAsync</c>
        /// .
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings GetExchangeBrandSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>ExchangeBrandServiceClient.ListExchangeBrands</c> and
        /// <c>ExchangeBrandServiceClient.ListExchangeBrandsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings ListExchangeBrandsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="ExchangeBrandServiceSettings"/> object.</returns>
        public ExchangeBrandServiceSettings Clone() => new ExchangeBrandServiceSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="ExchangeBrandServiceClient"/> to provide simple configuration of credentials,
    /// endpoint etc.
    /// </summary>
    public sealed partial class ExchangeBrandServiceClientBuilder : gaxgrpc::ClientBuilderBase<ExchangeBrandServiceClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public ExchangeBrandServiceSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public ExchangeBrandServiceClientBuilder() : base(ExchangeBrandServiceClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref ExchangeBrandServiceClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<ExchangeBrandServiceClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override ExchangeBrandServiceClient Build()
        {
            ExchangeBrandServiceClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<ExchangeBrandServiceClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<ExchangeBrandServiceClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private ExchangeBrandServiceClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return ExchangeBrandServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<ExchangeBrandServiceClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return ExchangeBrandServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => ExchangeBrandServiceClient.ChannelPool;
    }

    /// <summary>ExchangeBrandService client wrapper, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `ExchangeBrand` objects.
    /// </remarks>
    public abstract partial class ExchangeBrandServiceClient
    {
        /// <summary>
        /// The default endpoint for the ExchangeBrandService service, which is a host of "admanager.googleapis.com" and
        /// a port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "admanager.googleapis.com:443";

        /// <summary>The default ExchangeBrandService scopes.</summary>
        /// <remarks>
        /// The default ExchangeBrandService scopes are:
        /// <list type="bullet">
        /// <item><description>https://www.googleapis.com/auth/admanager</description></item>
        /// <item><description>https://www.googleapis.com/auth/admanager.readonly</description></item>
        /// </list>
        /// </remarks>
        public static scg::IReadOnlyList<string> DefaultScopes { get; } = new sco::ReadOnlyCollection<string>(new string[]
        {
            "https://www.googleapis.com/auth/admanager",
            "https://www.googleapis.com/auth/admanager.readonly",
        });

        /// <summary>The service metadata associated with this client type.</summary>
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(ExchangeBrandService.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="ExchangeBrandServiceClient"/> using the default credentials, endpoint
        /// and settings. To specify custom credentials or other settings, use
        /// <see cref="ExchangeBrandServiceClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="ExchangeBrandServiceClient"/>.</returns>
        public static stt::Task<ExchangeBrandServiceClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new ExchangeBrandServiceClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="ExchangeBrandServiceClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use
        /// <see cref="ExchangeBrandServiceClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="ExchangeBrandServiceClient"/>.</returns>
        public static ExchangeBrandServiceClient Create() => new ExchangeBrandServiceClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="ExchangeBrandServiceClient"/> which uses the specified call invoker for remote
        /// operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="ExchangeBrandServiceSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="ExchangeBrandServiceClient"/>.</returns>
        internal static ExchangeBrandServiceClient Create(grpccore::CallInvoker callInvoker, ExchangeBrandServiceSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            ExchangeBrandService.ExchangeBrandServiceClient grpcClient = new ExchangeBrandService.ExchangeBrandServiceClient(callInvoker);
            return new ExchangeBrandServiceClientImpl(grpcClient, settings, logger);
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

        /// <summary>The underlying gRPC ExchangeBrandService client</summary>
        public virtual ExchangeBrandService.ExchangeBrandServiceClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `ExchangeBrand` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ExchangeBrand GetExchangeBrand(GetExchangeBrandRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `ExchangeBrand` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeBrand> GetExchangeBrandAsync(GetExchangeBrandRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `ExchangeBrand` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeBrand> GetExchangeBrandAsync(GetExchangeBrandRequest request, st::CancellationToken cancellationToken) =>
            GetExchangeBrandAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves an `ExchangeBrand` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeBrand.
        /// Format:
        /// `networks/{network_code}/exchangeBrands/{exchange_brand_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ExchangeBrand GetExchangeBrand(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetExchangeBrand(new GetExchangeBrandRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `ExchangeBrand` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeBrand.
        /// Format:
        /// `networks/{network_code}/exchangeBrands/{exchange_brand_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeBrand> GetExchangeBrandAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetExchangeBrandAsync(new GetExchangeBrandRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `ExchangeBrand` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeBrand.
        /// Format:
        /// `networks/{network_code}/exchangeBrands/{exchange_brand_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeBrand> GetExchangeBrandAsync(string name, st::CancellationToken cancellationToken) =>
            GetExchangeBrandAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves an `ExchangeBrand` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeBrand.
        /// Format:
        /// `networks/{network_code}/exchangeBrands/{exchange_brand_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual ExchangeBrand GetExchangeBrand(ExchangeBrandName name, gaxgrpc::CallSettings callSettings = null) =>
            GetExchangeBrand(new GetExchangeBrandRequest
            {
                ExchangeBrandName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `ExchangeBrand` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeBrand.
        /// Format:
        /// `networks/{network_code}/exchangeBrands/{exchange_brand_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeBrand> GetExchangeBrandAsync(ExchangeBrandName name, gaxgrpc::CallSettings callSettings = null) =>
            GetExchangeBrandAsync(new GetExchangeBrandRequest
            {
                ExchangeBrandName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `ExchangeBrand` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the ExchangeBrand.
        /// Format:
        /// `networks/{network_code}/exchangeBrands/{exchange_brand_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<ExchangeBrand> GetExchangeBrandAsync(ExchangeBrandName name, st::CancellationToken cancellationToken) =>
            GetExchangeBrandAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Lists `ExchangeBrand` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExchangeBrand"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListExchangeBrandsResponse, ExchangeBrand> ListExchangeBrands(ListExchangeBrandsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `ExchangeBrand` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExchangeBrand"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListExchangeBrandsResponse, ExchangeBrand> ListExchangeBrandsAsync(ListExchangeBrandsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `ExchangeBrand` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ExchangeBrands.
        /// Format:
        /// `networks/{network_code}`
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
        /// <returns>A pageable sequence of <see cref="ExchangeBrand"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListExchangeBrandsResponse, ExchangeBrand> ListExchangeBrands(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListExchangeBrandsRequest request = new ListExchangeBrandsRequest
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
            return ListExchangeBrands(request, callSettings);
        }

        /// <summary>
        /// Lists `ExchangeBrand` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ExchangeBrands.
        /// Format:
        /// `networks/{network_code}`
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
        /// <returns>A pageable asynchronous sequence of <see cref="ExchangeBrand"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListExchangeBrandsResponse, ExchangeBrand> ListExchangeBrandsAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListExchangeBrandsRequest request = new ListExchangeBrandsRequest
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
            return ListExchangeBrandsAsync(request, callSettings);
        }

        /// <summary>
        /// Lists `ExchangeBrand` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ExchangeBrands.
        /// Format:
        /// `networks/{network_code}`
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
        /// <returns>A pageable sequence of <see cref="ExchangeBrand"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListExchangeBrandsResponse, ExchangeBrand> ListExchangeBrands(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListExchangeBrandsRequest request = new ListExchangeBrandsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListExchangeBrands(request, callSettings);
        }

        /// <summary>
        /// Lists `ExchangeBrand` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of ExchangeBrands.
        /// Format:
        /// `networks/{network_code}`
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
        /// <returns>A pageable asynchronous sequence of <see cref="ExchangeBrand"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListExchangeBrandsResponse, ExchangeBrand> ListExchangeBrandsAsync(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListExchangeBrandsRequest request = new ListExchangeBrandsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListExchangeBrandsAsync(request, callSettings);
        }
    }

    /// <summary>ExchangeBrandService client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `ExchangeBrand` objects.
    /// </remarks>
    public sealed partial class ExchangeBrandServiceClientImpl : ExchangeBrandServiceClient
    {
        private readonly gaxgrpc::ApiCall<GetExchangeBrandRequest, ExchangeBrand> _callGetExchangeBrand;

        private readonly gaxgrpc::ApiCall<ListExchangeBrandsRequest, ListExchangeBrandsResponse> _callListExchangeBrands;

        /// <summary>
        /// Constructs a client wrapper for the ExchangeBrandService service, with the specified gRPC client and
        /// settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">The base <see cref="ExchangeBrandServiceSettings"/> used within this client.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public ExchangeBrandServiceClientImpl(ExchangeBrandService.ExchangeBrandServiceClient grpcClient, ExchangeBrandServiceSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            ExchangeBrandServiceSettings effectiveSettings = settings ?? ExchangeBrandServiceSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            _callGetExchangeBrand = clientHelper.BuildApiCall<GetExchangeBrandRequest, ExchangeBrand>("GetExchangeBrand", grpcClient.GetExchangeBrandAsync, grpcClient.GetExchangeBrand, effectiveSettings.GetExchangeBrandSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetExchangeBrand);
            Modify_GetExchangeBrandApiCall(ref _callGetExchangeBrand);
            _callListExchangeBrands = clientHelper.BuildApiCall<ListExchangeBrandsRequest, ListExchangeBrandsResponse>("ListExchangeBrands", grpcClient.ListExchangeBrandsAsync, grpcClient.ListExchangeBrands, effectiveSettings.ListExchangeBrandsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListExchangeBrands);
            Modify_ListExchangeBrandsApiCall(ref _callListExchangeBrands);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_GetExchangeBrandApiCall(ref gaxgrpc::ApiCall<GetExchangeBrandRequest, ExchangeBrand> call);

        partial void Modify_ListExchangeBrandsApiCall(ref gaxgrpc::ApiCall<ListExchangeBrandsRequest, ListExchangeBrandsResponse> call);

        partial void OnConstruction(ExchangeBrandService.ExchangeBrandServiceClient grpcClient, ExchangeBrandServiceSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC ExchangeBrandService client</summary>
        public override ExchangeBrandService.ExchangeBrandServiceClient GrpcClient { get; }

        partial void Modify_GetExchangeBrandRequest(ref GetExchangeBrandRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListExchangeBrandsRequest(ref ListExchangeBrandsRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>
        /// Retrieves an `ExchangeBrand` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override ExchangeBrand GetExchangeBrand(GetExchangeBrandRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetExchangeBrandRequest(ref request, ref callSettings);
            return _callGetExchangeBrand.Sync(request, callSettings);
        }

        /// <summary>
        /// Retrieves an `ExchangeBrand` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<ExchangeBrand> GetExchangeBrandAsync(GetExchangeBrandRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetExchangeBrandRequest(ref request, ref callSettings);
            return _callGetExchangeBrand.Async(request, callSettings);
        }

        /// <summary>
        /// Lists `ExchangeBrand` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExchangeBrand"/> resources.</returns>
        public override gax::PagedEnumerable<ListExchangeBrandsResponse, ExchangeBrand> ListExchangeBrands(ListExchangeBrandsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListExchangeBrandsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListExchangeBrandsRequest, ListExchangeBrandsResponse, ExchangeBrand>(_callListExchangeBrands, request, callSettings);
        }

        /// <summary>
        /// Lists `ExchangeBrand` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExchangeBrand"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListExchangeBrandsResponse, ExchangeBrand> ListExchangeBrandsAsync(ListExchangeBrandsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListExchangeBrandsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListExchangeBrandsRequest, ListExchangeBrandsResponse, ExchangeBrand>(_callListExchangeBrands, request, callSettings);
        }
    }

    public partial class ListExchangeBrandsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListExchangeBrandsResponse : gaxgrpc::IPageResponse<ExchangeBrand>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<ExchangeBrand> GetEnumerator() => ExchangeBrands.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
