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
    /// <summary>Settings for <see cref="AdCategoryServiceClient"/> instances.</summary>
    public sealed partial class AdCategoryServiceSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="AdCategoryServiceSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="AdCategoryServiceSettings"/>.</returns>
        public static AdCategoryServiceSettings GetDefault() => new AdCategoryServiceSettings();

        /// <summary>Constructs a new <see cref="AdCategoryServiceSettings"/> object with default settings.</summary>
        public AdCategoryServiceSettings()
        {
        }

        private AdCategoryServiceSettings(AdCategoryServiceSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            GetAdCategorySettings = existing.GetAdCategorySettings;
            ListAdCategoriesSettings = existing.ListAdCategoriesSettings;
            OnCopy(existing);
        }

        partial void OnCopy(AdCategoryServiceSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AdCategoryServiceClient.GetAdCategory</c> and <c>AdCategoryServiceClient.GetAdCategoryAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings GetAdCategorySettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AdCategoryServiceClient.ListAdCategories</c> and <c>AdCategoryServiceClient.ListAdCategoriesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings ListAdCategoriesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="AdCategoryServiceSettings"/> object.</returns>
        public AdCategoryServiceSettings Clone() => new AdCategoryServiceSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="AdCategoryServiceClient"/> to provide simple configuration of credentials, endpoint
    /// etc.
    /// </summary>
    public sealed partial class AdCategoryServiceClientBuilder : gaxgrpc::ClientBuilderBase<AdCategoryServiceClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public AdCategoryServiceSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public AdCategoryServiceClientBuilder() : base(AdCategoryServiceClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref AdCategoryServiceClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<AdCategoryServiceClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override AdCategoryServiceClient Build()
        {
            AdCategoryServiceClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<AdCategoryServiceClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<AdCategoryServiceClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private AdCategoryServiceClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return AdCategoryServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<AdCategoryServiceClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return AdCategoryServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => AdCategoryServiceClient.ChannelPool;
    }

    /// <summary>AdCategoryService client wrapper, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for reading `AdCategory` objects.
    /// </remarks>
    public abstract partial class AdCategoryServiceClient
    {
        /// <summary>
        /// The default endpoint for the AdCategoryService service, which is a host of "admanager.googleapis.com" and a
        /// port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "admanager.googleapis.com:443";

        /// <summary>The default AdCategoryService scopes.</summary>
        /// <remarks>
        /// The default AdCategoryService scopes are:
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
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(AdCategoryService.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="AdCategoryServiceClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="AdCategoryServiceClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="AdCategoryServiceClient"/>.</returns>
        public static stt::Task<AdCategoryServiceClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new AdCategoryServiceClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="AdCategoryServiceClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="AdCategoryServiceClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="AdCategoryServiceClient"/>.</returns>
        public static AdCategoryServiceClient Create() => new AdCategoryServiceClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="AdCategoryServiceClient"/> which uses the specified call invoker for remote operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="AdCategoryServiceSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="AdCategoryServiceClient"/>.</returns>
        internal static AdCategoryServiceClient Create(grpccore::CallInvoker callInvoker, AdCategoryServiceSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            AdCategoryService.AdCategoryServiceClient grpcClient = new AdCategoryService.AdCategoryServiceClient(callInvoker);
            return new AdCategoryServiceClientImpl(grpcClient, settings, logger);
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

        /// <summary>The underlying gRPC AdCategoryService client</summary>
        public virtual AdCategoryService.AdCategoryServiceClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `AdCategory` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AdCategory GetAdCategory(GetAdCategoryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `AdCategory` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdCategory> GetAdCategoryAsync(GetAdCategoryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `AdCategory` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdCategory> GetAdCategoryAsync(GetAdCategoryRequest request, st::CancellationToken cancellationToken) =>
            GetAdCategoryAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves an `AdCategory` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdCategory.
        /// Format: `networks/{network_code}/adCategories/{ad_category_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AdCategory GetAdCategory(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetAdCategory(new GetAdCategoryRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `AdCategory` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdCategory.
        /// Format: `networks/{network_code}/adCategories/{ad_category_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdCategory> GetAdCategoryAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetAdCategoryAsync(new GetAdCategoryRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `AdCategory` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdCategory.
        /// Format: `networks/{network_code}/adCategories/{ad_category_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdCategory> GetAdCategoryAsync(string name, st::CancellationToken cancellationToken) =>
            GetAdCategoryAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves an `AdCategory` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdCategory.
        /// Format: `networks/{network_code}/adCategories/{ad_category_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AdCategory GetAdCategory(AdCategoryName name, gaxgrpc::CallSettings callSettings = null) =>
            GetAdCategory(new GetAdCategoryRequest
            {
                AdCategoryName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `AdCategory` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdCategory.
        /// Format: `networks/{network_code}/adCategories/{ad_category_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdCategory> GetAdCategoryAsync(AdCategoryName name, gaxgrpc::CallSettings callSettings = null) =>
            GetAdCategoryAsync(new GetAdCategoryRequest
            {
                AdCategoryName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `AdCategory` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdCategory.
        /// Format: `networks/{network_code}/adCategories/{ad_category_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdCategory> GetAdCategoryAsync(AdCategoryName name, st::CancellationToken cancellationToken) =>
            GetAdCategoryAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Lists `AdCategory` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="AdCategory"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAdCategoriesResponse, AdCategory> ListAdCategories(ListAdCategoriesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `AdCategory` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="AdCategory"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAdCategoriesResponse, AdCategory> ListAdCategoriesAsync(ListAdCategoriesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `AdCategory` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of AdCategories.
        /// Format: `networks/{network_code}`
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
        /// <returns>A pageable sequence of <see cref="AdCategory"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAdCategoriesResponse, AdCategory> ListAdCategories(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAdCategoriesRequest request = new ListAdCategoriesRequest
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
            return ListAdCategories(request, callSettings);
        }

        /// <summary>
        /// Lists `AdCategory` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of AdCategories.
        /// Format: `networks/{network_code}`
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
        /// <returns>A pageable asynchronous sequence of <see cref="AdCategory"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAdCategoriesResponse, AdCategory> ListAdCategoriesAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAdCategoriesRequest request = new ListAdCategoriesRequest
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
            return ListAdCategoriesAsync(request, callSettings);
        }

        /// <summary>
        /// Lists `AdCategory` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of AdCategories.
        /// Format: `networks/{network_code}`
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
        /// <returns>A pageable sequence of <see cref="AdCategory"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAdCategoriesResponse, AdCategory> ListAdCategories(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAdCategoriesRequest request = new ListAdCategoriesRequest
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
            return ListAdCategories(request, callSettings);
        }

        /// <summary>
        /// Lists `AdCategory` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of AdCategories.
        /// Format: `networks/{network_code}`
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
        /// <returns>A pageable asynchronous sequence of <see cref="AdCategory"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAdCategoriesResponse, AdCategory> ListAdCategoriesAsync(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAdCategoriesRequest request = new ListAdCategoriesRequest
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
            return ListAdCategoriesAsync(request, callSettings);
        }
    }

    /// <summary>AdCategoryService client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for reading `AdCategory` objects.
    /// </remarks>
    public sealed partial class AdCategoryServiceClientImpl : AdCategoryServiceClient
    {
        private readonly gaxgrpc::ApiCall<GetAdCategoryRequest, AdCategory> _callGetAdCategory;

        private readonly gaxgrpc::ApiCall<ListAdCategoriesRequest, ListAdCategoriesResponse> _callListAdCategories;

        /// <summary>
        /// Constructs a client wrapper for the AdCategoryService service, with the specified gRPC client and settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">The base <see cref="AdCategoryServiceSettings"/> used within this client.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public AdCategoryServiceClientImpl(AdCategoryService.AdCategoryServiceClient grpcClient, AdCategoryServiceSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            AdCategoryServiceSettings effectiveSettings = settings ?? AdCategoryServiceSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            _callGetAdCategory = clientHelper.BuildApiCall<GetAdCategoryRequest, AdCategory>("GetAdCategory", grpcClient.GetAdCategoryAsync, grpcClient.GetAdCategory, effectiveSettings.GetAdCategorySettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetAdCategory);
            Modify_GetAdCategoryApiCall(ref _callGetAdCategory);
            _callListAdCategories = clientHelper.BuildApiCall<ListAdCategoriesRequest, ListAdCategoriesResponse>("ListAdCategories", grpcClient.ListAdCategoriesAsync, grpcClient.ListAdCategories, effectiveSettings.ListAdCategoriesSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListAdCategories);
            Modify_ListAdCategoriesApiCall(ref _callListAdCategories);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_GetAdCategoryApiCall(ref gaxgrpc::ApiCall<GetAdCategoryRequest, AdCategory> call);

        partial void Modify_ListAdCategoriesApiCall(ref gaxgrpc::ApiCall<ListAdCategoriesRequest, ListAdCategoriesResponse> call);

        partial void OnConstruction(AdCategoryService.AdCategoryServiceClient grpcClient, AdCategoryServiceSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC AdCategoryService client</summary>
        public override AdCategoryService.AdCategoryServiceClient GrpcClient { get; }

        partial void Modify_GetAdCategoryRequest(ref GetAdCategoryRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListAdCategoriesRequest(ref ListAdCategoriesRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>
        /// Retrieves an `AdCategory` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AdCategory GetAdCategory(GetAdCategoryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetAdCategoryRequest(ref request, ref callSettings);
            return _callGetAdCategory.Sync(request, callSettings);
        }

        /// <summary>
        /// Retrieves an `AdCategory` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AdCategory> GetAdCategoryAsync(GetAdCategoryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetAdCategoryRequest(ref request, ref callSettings);
            return _callGetAdCategory.Async(request, callSettings);
        }

        /// <summary>
        /// Lists `AdCategory` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="AdCategory"/> resources.</returns>
        public override gax::PagedEnumerable<ListAdCategoriesResponse, AdCategory> ListAdCategories(ListAdCategoriesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListAdCategoriesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListAdCategoriesRequest, ListAdCategoriesResponse, AdCategory>(_callListAdCategories, request, callSettings);
        }

        /// <summary>
        /// Lists `AdCategory` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="AdCategory"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListAdCategoriesResponse, AdCategory> ListAdCategoriesAsync(ListAdCategoriesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListAdCategoriesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListAdCategoriesRequest, ListAdCategoriesResponse, AdCategory>(_callListAdCategories, request, callSettings);
        }
    }

    public partial class ListAdCategoriesRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListAdCategoriesResponse : gaxgrpc::IPageResponse<AdCategory>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<AdCategory> GetEnumerator() => AdCategories.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
