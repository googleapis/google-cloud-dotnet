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
using wkt = Google.Protobuf.WellKnownTypes;

namespace Google.Ads.AdManager.V1
{
    /// <summary>Settings for <see cref="AdProductServiceClient"/> instances.</summary>
    public sealed partial class AdProductServiceSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="AdProductServiceSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="AdProductServiceSettings"/>.</returns>
        public static AdProductServiceSettings GetDefault() => new AdProductServiceSettings();

        /// <summary>Constructs a new <see cref="AdProductServiceSettings"/> object with default settings.</summary>
        public AdProductServiceSettings()
        {
        }

        private AdProductServiceSettings(AdProductServiceSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            GetAdProductSettings = existing.GetAdProductSettings;
            ListAdProductsSettings = existing.ListAdProductsSettings;
            CreateAdProductSettings = existing.CreateAdProductSettings;
            BatchCreateAdProductsSettings = existing.BatchCreateAdProductsSettings;
            UpdateAdProductSettings = existing.UpdateAdProductSettings;
            BatchUpdateAdProductsSettings = existing.BatchUpdateAdProductsSettings;
            BatchArchiveAdProductsSettings = existing.BatchArchiveAdProductsSettings;
            BatchUnarchiveAdProductsSettings = existing.BatchUnarchiveAdProductsSettings;
            OnCopy(existing);
        }

        partial void OnCopy(AdProductServiceSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AdProductServiceClient.GetAdProduct</c> and <c>AdProductServiceClient.GetAdProductAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings GetAdProductSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AdProductServiceClient.ListAdProducts</c> and <c>AdProductServiceClient.ListAdProductsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings ListAdProductsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AdProductServiceClient.CreateAdProduct</c> and <c>AdProductServiceClient.CreateAdProductAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings CreateAdProductSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AdProductServiceClient.BatchCreateAdProducts</c> and <c>AdProductServiceClient.BatchCreateAdProductsAsync</c>
        /// .
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchCreateAdProductsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AdProductServiceClient.UpdateAdProduct</c> and <c>AdProductServiceClient.UpdateAdProductAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings UpdateAdProductSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AdProductServiceClient.BatchUpdateAdProducts</c> and <c>AdProductServiceClient.BatchUpdateAdProductsAsync</c>
        /// .
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchUpdateAdProductsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AdProductServiceClient.BatchArchiveAdProducts</c> and
        /// <c>AdProductServiceClient.BatchArchiveAdProductsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchArchiveAdProductsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AdProductServiceClient.BatchUnarchiveAdProducts</c> and
        /// <c>AdProductServiceClient.BatchUnarchiveAdProductsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings BatchUnarchiveAdProductsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="AdProductServiceSettings"/> object.</returns>
        public AdProductServiceSettings Clone() => new AdProductServiceSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="AdProductServiceClient"/> to provide simple configuration of credentials, endpoint
    /// etc.
    /// </summary>
    public sealed partial class AdProductServiceClientBuilder : gaxgrpc::ClientBuilderBase<AdProductServiceClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public AdProductServiceSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public AdProductServiceClientBuilder() : base(AdProductServiceClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref AdProductServiceClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<AdProductServiceClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override AdProductServiceClient Build()
        {
            AdProductServiceClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<AdProductServiceClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<AdProductServiceClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private AdProductServiceClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return AdProductServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<AdProductServiceClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return AdProductServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => AdProductServiceClient.ChannelPool;
    }

    /// <summary>AdProductService client wrapper, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `AdProduct` objects.
    /// </remarks>
    public abstract partial class AdProductServiceClient
    {
        /// <summary>
        /// The default endpoint for the AdProductService service, which is a host of "admanager.googleapis.com" and a
        /// port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "admanager.googleapis.com:443";

        /// <summary>The default AdProductService scopes.</summary>
        /// <remarks>
        /// The default AdProductService scopes are:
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
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(AdProductService.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="AdProductServiceClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="AdProductServiceClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="AdProductServiceClient"/>.</returns>
        public static stt::Task<AdProductServiceClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new AdProductServiceClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="AdProductServiceClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="AdProductServiceClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="AdProductServiceClient"/>.</returns>
        public static AdProductServiceClient Create() => new AdProductServiceClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="AdProductServiceClient"/> which uses the specified call invoker for remote operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="AdProductServiceSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="AdProductServiceClient"/>.</returns>
        internal static AdProductServiceClient Create(grpccore::CallInvoker callInvoker, AdProductServiceSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            AdProductService.AdProductServiceClient grpcClient = new AdProductService.AdProductServiceClient(callInvoker);
            return new AdProductServiceClientImpl(grpcClient, settings, logger);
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

        /// <summary>The underlying gRPC AdProductService client</summary>
        public virtual AdProductService.AdProductServiceClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AdProduct GetAdProduct(GetAdProductRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> GetAdProductAsync(GetAdProductRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> GetAdProductAsync(GetAdProductRequest request, st::CancellationToken cancellationToken) =>
            GetAdProductAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves an `AdProduct` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdProduct.
        /// Format: `networks/{network_code}/adProducts/{ad_product_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AdProduct GetAdProduct(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetAdProduct(new GetAdProductRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `AdProduct` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdProduct.
        /// Format: `networks/{network_code}/adProducts/{ad_product_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> GetAdProductAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetAdProductAsync(new GetAdProductRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `AdProduct` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdProduct.
        /// Format: `networks/{network_code}/adProducts/{ad_product_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> GetAdProductAsync(string name, st::CancellationToken cancellationToken) =>
            GetAdProductAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves an `AdProduct` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdProduct.
        /// Format: `networks/{network_code}/adProducts/{ad_product_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AdProduct GetAdProduct(AdProductName name, gaxgrpc::CallSettings callSettings = null) =>
            GetAdProduct(new GetAdProductRequest
            {
                AdProductName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `AdProduct` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdProduct.
        /// Format: `networks/{network_code}/adProducts/{ad_product_id}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> GetAdProductAsync(AdProductName name, gaxgrpc::CallSettings callSettings = null) =>
            GetAdProductAsync(new GetAdProductRequest
            {
                AdProductName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves an `AdProduct` object.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the AdProduct.
        /// Format: `networks/{network_code}/adProducts/{ad_product_id}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> GetAdProductAsync(AdProductName name, st::CancellationToken cancellationToken) =>
            GetAdProductAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Lists `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="AdProduct"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAdProductsResponse, AdProduct> ListAdProducts(ListAdProductsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="AdProduct"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAdProductsResponse, AdProduct> ListAdProductsAsync(ListAdProductsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of AdProducts.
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
        /// <returns>A pageable sequence of <see cref="AdProduct"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAdProductsResponse, AdProduct> ListAdProducts(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAdProductsRequest request = new ListAdProductsRequest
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
            return ListAdProducts(request, callSettings);
        }

        /// <summary>
        /// Lists `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of AdProducts.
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
        /// <returns>A pageable asynchronous sequence of <see cref="AdProduct"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAdProductsResponse, AdProduct> ListAdProductsAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAdProductsRequest request = new ListAdProductsRequest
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
            return ListAdProductsAsync(request, callSettings);
        }

        /// <summary>
        /// Lists `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of AdProducts.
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
        /// <returns>A pageable sequence of <see cref="AdProduct"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAdProductsResponse, AdProduct> ListAdProducts(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAdProductsRequest request = new ListAdProductsRequest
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
            return ListAdProducts(request, callSettings);
        }

        /// <summary>
        /// Lists `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of AdProducts.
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
        /// <returns>A pageable asynchronous sequence of <see cref="AdProduct"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAdProductsResponse, AdProduct> ListAdProductsAsync(NetworkName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAdProductsRequest request = new ListAdProductsRequest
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
            return ListAdProductsAsync(request, callSettings);
        }

        /// <summary>
        /// Creates an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AdProduct CreateAdProduct(CreateAdProductRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> CreateAdProductAsync(CreateAdProductRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> CreateAdProductAsync(CreateAdProductRequest request, st::CancellationToken cancellationToken) =>
            CreateAdProductAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates an `AdProduct` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `AdProduct` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="adProduct">
        /// Required. The `AdProduct` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AdProduct CreateAdProduct(string parent, AdProduct adProduct, gaxgrpc::CallSettings callSettings = null) =>
            CreateAdProduct(new CreateAdProductRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                AdProduct = gax::GaxPreconditions.CheckNotNull(adProduct, nameof(adProduct)),
            }, callSettings);

        /// <summary>
        /// Creates an `AdProduct` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `AdProduct` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="adProduct">
        /// Required. The `AdProduct` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> CreateAdProductAsync(string parent, AdProduct adProduct, gaxgrpc::CallSettings callSettings = null) =>
            CreateAdProductAsync(new CreateAdProductRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                AdProduct = gax::GaxPreconditions.CheckNotNull(adProduct, nameof(adProduct)),
            }, callSettings);

        /// <summary>
        /// Creates an `AdProduct` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `AdProduct` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="adProduct">
        /// Required. The `AdProduct` to create.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> CreateAdProductAsync(string parent, AdProduct adProduct, st::CancellationToken cancellationToken) =>
            CreateAdProductAsync(parent, adProduct, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates an `AdProduct` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `AdProduct` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="adProduct">
        /// Required. The `AdProduct` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AdProduct CreateAdProduct(NetworkName parent, AdProduct adProduct, gaxgrpc::CallSettings callSettings = null) =>
            CreateAdProduct(new CreateAdProductRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                AdProduct = gax::GaxPreconditions.CheckNotNull(adProduct, nameof(adProduct)),
            }, callSettings);

        /// <summary>
        /// Creates an `AdProduct` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `AdProduct` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="adProduct">
        /// Required. The `AdProduct` to create.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> CreateAdProductAsync(NetworkName parent, AdProduct adProduct, gaxgrpc::CallSettings callSettings = null) =>
            CreateAdProductAsync(new CreateAdProductRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                AdProduct = gax::GaxPreconditions.CheckNotNull(adProduct, nameof(adProduct)),
            }, callSettings);

        /// <summary>
        /// Creates an `AdProduct` object.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this `AdProduct` will be created.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="adProduct">
        /// Required. The `AdProduct` to create.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> CreateAdProductAsync(NetworkName parent, AdProduct adProduct, st::CancellationToken cancellationToken) =>
            CreateAdProductAsync(parent, adProduct, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchCreateAdProductsResponse BatchCreateAdProducts(BatchCreateAdProductsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateAdProductsResponse> BatchCreateAdProductsAsync(BatchCreateAdProductsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateAdProductsResponse> BatchCreateAdProductsAsync(BatchCreateAdProductsRequest request, st::CancellationToken cancellationToken) =>
            BatchCreateAdProductsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateAdProductRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchCreateAdProductsResponse BatchCreateAdProducts(string parent, scg::IEnumerable<CreateAdProductRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchCreateAdProducts(new BatchCreateAdProductsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Creates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateAdProductRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateAdProductsResponse> BatchCreateAdProductsAsync(string parent, scg::IEnumerable<CreateAdProductRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchCreateAdProductsAsync(new BatchCreateAdProductsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Creates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateAdProductRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateAdProductsResponse> BatchCreateAdProductsAsync(string parent, scg::IEnumerable<CreateAdProductRequest> requests, st::CancellationToken cancellationToken) =>
            BatchCreateAdProductsAsync(parent, requests, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateAdProductRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchCreateAdProductsResponse BatchCreateAdProducts(NetworkName parent, scg::IEnumerable<CreateAdProductRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchCreateAdProducts(new BatchCreateAdProductsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Creates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateAdProductRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateAdProductsResponse> BatchCreateAdProductsAsync(NetworkName parent, scg::IEnumerable<CreateAdProductRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchCreateAdProductsAsync(new BatchCreateAdProductsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Creates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be created.
        /// Format: `networks/{network_code}`
        /// The parent field in the CreateAdProductRequest must match this
        /// field.
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to create.
        /// A maximum of 100 objects can be created in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchCreateAdProductsResponse> BatchCreateAdProductsAsync(NetworkName parent, scg::IEnumerable<CreateAdProductRequest> requests, st::CancellationToken cancellationToken) =>
            BatchCreateAdProductsAsync(parent, requests, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Updates an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AdProduct UpdateAdProduct(UpdateAdProductRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Updates an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> UpdateAdProductAsync(UpdateAdProductRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Updates an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> UpdateAdProductAsync(UpdateAdProductRequest request, st::CancellationToken cancellationToken) =>
            UpdateAdProductAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Updates an `AdProduct` object.
        /// </summary>
        /// <param name="adProduct">
        /// Required. The `AdProduct` to update.
        /// 
        /// The `AdProduct`'s `name` is used to identify the `AdProduct`
        /// to update.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The list of fields to update.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AdProduct UpdateAdProduct(AdProduct adProduct, wkt::FieldMask updateMask, gaxgrpc::CallSettings callSettings = null) =>
            UpdateAdProduct(new UpdateAdProductRequest
            {
                AdProduct = gax::GaxPreconditions.CheckNotNull(adProduct, nameof(adProduct)),
                UpdateMask = updateMask,
            }, callSettings);

        /// <summary>
        /// Updates an `AdProduct` object.
        /// </summary>
        /// <param name="adProduct">
        /// Required. The `AdProduct` to update.
        /// 
        /// The `AdProduct`'s `name` is used to identify the `AdProduct`
        /// to update.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The list of fields to update.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> UpdateAdProductAsync(AdProduct adProduct, wkt::FieldMask updateMask, gaxgrpc::CallSettings callSettings = null) =>
            UpdateAdProductAsync(new UpdateAdProductRequest
            {
                AdProduct = gax::GaxPreconditions.CheckNotNull(adProduct, nameof(adProduct)),
                UpdateMask = updateMask,
            }, callSettings);

        /// <summary>
        /// Updates an `AdProduct` object.
        /// </summary>
        /// <param name="adProduct">
        /// Required. The `AdProduct` to update.
        /// 
        /// The `AdProduct`'s `name` is used to identify the `AdProduct`
        /// to update.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The list of fields to update.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AdProduct> UpdateAdProductAsync(AdProduct adProduct, wkt::FieldMask updateMask, st::CancellationToken cancellationToken) =>
            UpdateAdProductAsync(adProduct, updateMask, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch updates `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUpdateAdProductsResponse BatchUpdateAdProducts(BatchUpdateAdProductsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch updates `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateAdProductsResponse> BatchUpdateAdProductsAsync(BatchUpdateAdProductsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch updates `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateAdProductsResponse> BatchUpdateAdProductsAsync(BatchUpdateAdProductsRequest request, st::CancellationToken cancellationToken) =>
            BatchUpdateAdProductsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch updates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUpdateAdProductsResponse BatchUpdateAdProducts(string parent, scg::IEnumerable<UpdateAdProductRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchUpdateAdProducts(new BatchUpdateAdProductsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Batch updates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateAdProductsResponse> BatchUpdateAdProductsAsync(string parent, scg::IEnumerable<UpdateAdProductRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchUpdateAdProductsAsync(new BatchUpdateAdProductsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Batch updates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateAdProductsResponse> BatchUpdateAdProductsAsync(string parent, scg::IEnumerable<UpdateAdProductRequest> requests, st::CancellationToken cancellationToken) =>
            BatchUpdateAdProductsAsync(parent, requests, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch updates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUpdateAdProductsResponse BatchUpdateAdProducts(NetworkName parent, scg::IEnumerable<UpdateAdProductRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchUpdateAdProducts(new BatchUpdateAdProductsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Batch updates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateAdProductsResponse> BatchUpdateAdProductsAsync(NetworkName parent, scg::IEnumerable<UpdateAdProductRequest> requests, gaxgrpc::CallSettings callSettings = null) =>
            BatchUpdateAdProductsAsync(new BatchUpdateAdProductsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Requests =
                {
                    gax::GaxPreconditions.CheckNotNull(requests, nameof(requests)),
                },
            }, callSettings);

        /// <summary>
        /// Batch updates `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be updated.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="requests">
        /// Required. The `AdProduct` objects to update.
        /// A maximum of 100 objects can be updated in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUpdateAdProductsResponse> BatchUpdateAdProductsAsync(NetworkName parent, scg::IEnumerable<UpdateAdProductRequest> requests, st::CancellationToken cancellationToken) =>
            BatchUpdateAdProductsAsync(parent, requests, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch archives `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchArchiveAdProductsResponse BatchArchiveAdProducts(BatchArchiveAdProductsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch archives `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveAdProductsResponse> BatchArchiveAdProductsAsync(BatchArchiveAdProductsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch archives `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveAdProductsResponse> BatchArchiveAdProductsAsync(BatchArchiveAdProductsRequest request, st::CancellationToken cancellationToken) =>
            BatchArchiveAdProductsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch archives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be archived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to archive.
        /// A maximum of 100 objects can be archived in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchArchiveAdProductsResponse BatchArchiveAdProducts(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchArchiveAdProducts(new BatchArchiveAdProductsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch archives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be archived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to archive.
        /// A maximum of 100 objects can be archived in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveAdProductsResponse> BatchArchiveAdProductsAsync(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchArchiveAdProductsAsync(new BatchArchiveAdProductsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch archives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be archived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to archive.
        /// A maximum of 100 objects can be archived in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveAdProductsResponse> BatchArchiveAdProductsAsync(string parent, scg::IEnumerable<string> names, st::CancellationToken cancellationToken) =>
            BatchArchiveAdProductsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch archives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be archived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to archive.
        /// A maximum of 100 objects can be archived in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchArchiveAdProductsResponse BatchArchiveAdProducts(NetworkName parent, scg::IEnumerable<AdProductName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchArchiveAdProducts(new BatchArchiveAdProductsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                AdProductNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch archives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be archived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to archive.
        /// A maximum of 100 objects can be archived in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveAdProductsResponse> BatchArchiveAdProductsAsync(NetworkName parent, scg::IEnumerable<AdProductName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchArchiveAdProductsAsync(new BatchArchiveAdProductsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                AdProductNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch archives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be archived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to archive.
        /// A maximum of 100 objects can be archived in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchArchiveAdProductsResponse> BatchArchiveAdProductsAsync(NetworkName parent, scg::IEnumerable<AdProductName> names, st::CancellationToken cancellationToken) =>
            BatchArchiveAdProductsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch unarchives `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUnarchiveAdProductsResponse BatchUnarchiveAdProducts(BatchUnarchiveAdProductsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch unarchives `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveAdProductsResponse> BatchUnarchiveAdProductsAsync(BatchUnarchiveAdProductsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Batch unarchives `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveAdProductsResponse> BatchUnarchiveAdProductsAsync(BatchUnarchiveAdProductsRequest request, st::CancellationToken cancellationToken) =>
            BatchUnarchiveAdProductsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch unarchives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be unarchived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to unarchive.
        /// A maximum of 100 objects can be unarchived in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUnarchiveAdProductsResponse BatchUnarchiveAdProducts(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchUnarchiveAdProducts(new BatchUnarchiveAdProductsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch unarchives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be unarchived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to unarchive.
        /// A maximum of 100 objects can be unarchived in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveAdProductsResponse> BatchUnarchiveAdProductsAsync(string parent, scg::IEnumerable<string> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchUnarchiveAdProductsAsync(new BatchUnarchiveAdProductsRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Names =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch unarchives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be unarchived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to unarchive.
        /// A maximum of 100 objects can be unarchived in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveAdProductsResponse> BatchUnarchiveAdProductsAsync(string parent, scg::IEnumerable<string> names, st::CancellationToken cancellationToken) =>
            BatchUnarchiveAdProductsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Batch unarchives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be unarchived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to unarchive.
        /// A maximum of 100 objects can be unarchived in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual BatchUnarchiveAdProductsResponse BatchUnarchiveAdProducts(NetworkName parent, scg::IEnumerable<AdProductName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchUnarchiveAdProducts(new BatchUnarchiveAdProductsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                AdProductNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch unarchives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be unarchived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to unarchive.
        /// A maximum of 100 objects can be unarchived in a batch.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveAdProductsResponse> BatchUnarchiveAdProductsAsync(NetworkName parent, scg::IEnumerable<AdProductName> names, gaxgrpc::CallSettings callSettings = null) =>
            BatchUnarchiveAdProductsAsync(new BatchUnarchiveAdProductsRequest
            {
                ParentAsNetworkName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                AdProductNames =
                {
                    gax::GaxPreconditions.CheckNotNull(names, nameof(names)),
                },
            }, callSettings);

        /// <summary>
        /// Batch unarchives `AdProduct` objects.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where `AdProducts` will be unarchived.
        /// Format: `networks/{network_code}`
        /// </param>
        /// <param name="names">
        /// Required. The names of the `AdProduct` objects to unarchive.
        /// A maximum of 100 objects can be unarchived in a batch.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<BatchUnarchiveAdProductsResponse> BatchUnarchiveAdProductsAsync(NetworkName parent, scg::IEnumerable<AdProductName> names, st::CancellationToken cancellationToken) =>
            BatchUnarchiveAdProductsAsync(parent, names, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));
    }

    /// <summary>AdProductService client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// Provides methods for handling `AdProduct` objects.
    /// </remarks>
    public sealed partial class AdProductServiceClientImpl : AdProductServiceClient
    {
        private readonly gaxgrpc::ApiCall<GetAdProductRequest, AdProduct> _callGetAdProduct;

        private readonly gaxgrpc::ApiCall<ListAdProductsRequest, ListAdProductsResponse> _callListAdProducts;

        private readonly gaxgrpc::ApiCall<CreateAdProductRequest, AdProduct> _callCreateAdProduct;

        private readonly gaxgrpc::ApiCall<BatchCreateAdProductsRequest, BatchCreateAdProductsResponse> _callBatchCreateAdProducts;

        private readonly gaxgrpc::ApiCall<UpdateAdProductRequest, AdProduct> _callUpdateAdProduct;

        private readonly gaxgrpc::ApiCall<BatchUpdateAdProductsRequest, BatchUpdateAdProductsResponse> _callBatchUpdateAdProducts;

        private readonly gaxgrpc::ApiCall<BatchArchiveAdProductsRequest, BatchArchiveAdProductsResponse> _callBatchArchiveAdProducts;

        private readonly gaxgrpc::ApiCall<BatchUnarchiveAdProductsRequest, BatchUnarchiveAdProductsResponse> _callBatchUnarchiveAdProducts;

        /// <summary>
        /// Constructs a client wrapper for the AdProductService service, with the specified gRPC client and settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">The base <see cref="AdProductServiceSettings"/> used within this client.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public AdProductServiceClientImpl(AdProductService.AdProductServiceClient grpcClient, AdProductServiceSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            AdProductServiceSettings effectiveSettings = settings ?? AdProductServiceSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            _callGetAdProduct = clientHelper.BuildApiCall<GetAdProductRequest, AdProduct>("GetAdProduct", grpcClient.GetAdProductAsync, grpcClient.GetAdProduct, effectiveSettings.GetAdProductSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetAdProduct);
            Modify_GetAdProductApiCall(ref _callGetAdProduct);
            _callListAdProducts = clientHelper.BuildApiCall<ListAdProductsRequest, ListAdProductsResponse>("ListAdProducts", grpcClient.ListAdProductsAsync, grpcClient.ListAdProducts, effectiveSettings.ListAdProductsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListAdProducts);
            Modify_ListAdProductsApiCall(ref _callListAdProducts);
            _callCreateAdProduct = clientHelper.BuildApiCall<CreateAdProductRequest, AdProduct>("CreateAdProduct", grpcClient.CreateAdProductAsync, grpcClient.CreateAdProduct, effectiveSettings.CreateAdProductSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callCreateAdProduct);
            Modify_CreateAdProductApiCall(ref _callCreateAdProduct);
            _callBatchCreateAdProducts = clientHelper.BuildApiCall<BatchCreateAdProductsRequest, BatchCreateAdProductsResponse>("BatchCreateAdProducts", grpcClient.BatchCreateAdProductsAsync, grpcClient.BatchCreateAdProducts, effectiveSettings.BatchCreateAdProductsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchCreateAdProducts);
            Modify_BatchCreateAdProductsApiCall(ref _callBatchCreateAdProducts);
            _callUpdateAdProduct = clientHelper.BuildApiCall<UpdateAdProductRequest, AdProduct>("UpdateAdProduct", grpcClient.UpdateAdProductAsync, grpcClient.UpdateAdProduct, effectiveSettings.UpdateAdProductSettings).WithGoogleRequestParam("ad_product.name", request => request.AdProduct?.Name);
            Modify_ApiCall(ref _callUpdateAdProduct);
            Modify_UpdateAdProductApiCall(ref _callUpdateAdProduct);
            _callBatchUpdateAdProducts = clientHelper.BuildApiCall<BatchUpdateAdProductsRequest, BatchUpdateAdProductsResponse>("BatchUpdateAdProducts", grpcClient.BatchUpdateAdProductsAsync, grpcClient.BatchUpdateAdProducts, effectiveSettings.BatchUpdateAdProductsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchUpdateAdProducts);
            Modify_BatchUpdateAdProductsApiCall(ref _callBatchUpdateAdProducts);
            _callBatchArchiveAdProducts = clientHelper.BuildApiCall<BatchArchiveAdProductsRequest, BatchArchiveAdProductsResponse>("BatchArchiveAdProducts", grpcClient.BatchArchiveAdProductsAsync, grpcClient.BatchArchiveAdProducts, effectiveSettings.BatchArchiveAdProductsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchArchiveAdProducts);
            Modify_BatchArchiveAdProductsApiCall(ref _callBatchArchiveAdProducts);
            _callBatchUnarchiveAdProducts = clientHelper.BuildApiCall<BatchUnarchiveAdProductsRequest, BatchUnarchiveAdProductsResponse>("BatchUnarchiveAdProducts", grpcClient.BatchUnarchiveAdProductsAsync, grpcClient.BatchUnarchiveAdProducts, effectiveSettings.BatchUnarchiveAdProductsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callBatchUnarchiveAdProducts);
            Modify_BatchUnarchiveAdProductsApiCall(ref _callBatchUnarchiveAdProducts);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_GetAdProductApiCall(ref gaxgrpc::ApiCall<GetAdProductRequest, AdProduct> call);

        partial void Modify_ListAdProductsApiCall(ref gaxgrpc::ApiCall<ListAdProductsRequest, ListAdProductsResponse> call);

        partial void Modify_CreateAdProductApiCall(ref gaxgrpc::ApiCall<CreateAdProductRequest, AdProduct> call);

        partial void Modify_BatchCreateAdProductsApiCall(ref gaxgrpc::ApiCall<BatchCreateAdProductsRequest, BatchCreateAdProductsResponse> call);

        partial void Modify_UpdateAdProductApiCall(ref gaxgrpc::ApiCall<UpdateAdProductRequest, AdProduct> call);

        partial void Modify_BatchUpdateAdProductsApiCall(ref gaxgrpc::ApiCall<BatchUpdateAdProductsRequest, BatchUpdateAdProductsResponse> call);

        partial void Modify_BatchArchiveAdProductsApiCall(ref gaxgrpc::ApiCall<BatchArchiveAdProductsRequest, BatchArchiveAdProductsResponse> call);

        partial void Modify_BatchUnarchiveAdProductsApiCall(ref gaxgrpc::ApiCall<BatchUnarchiveAdProductsRequest, BatchUnarchiveAdProductsResponse> call);

        partial void OnConstruction(AdProductService.AdProductServiceClient grpcClient, AdProductServiceSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC AdProductService client</summary>
        public override AdProductService.AdProductServiceClient GrpcClient { get; }

        partial void Modify_GetAdProductRequest(ref GetAdProductRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListAdProductsRequest(ref ListAdProductsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_CreateAdProductRequest(ref CreateAdProductRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchCreateAdProductsRequest(ref BatchCreateAdProductsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_UpdateAdProductRequest(ref UpdateAdProductRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchUpdateAdProductsRequest(ref BatchUpdateAdProductsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchArchiveAdProductsRequest(ref BatchArchiveAdProductsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_BatchUnarchiveAdProductsRequest(ref BatchUnarchiveAdProductsRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>
        /// Retrieves an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AdProduct GetAdProduct(GetAdProductRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetAdProductRequest(ref request, ref callSettings);
            return _callGetAdProduct.Sync(request, callSettings);
        }

        /// <summary>
        /// Retrieves an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AdProduct> GetAdProductAsync(GetAdProductRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetAdProductRequest(ref request, ref callSettings);
            return _callGetAdProduct.Async(request, callSettings);
        }

        /// <summary>
        /// Lists `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="AdProduct"/> resources.</returns>
        public override gax::PagedEnumerable<ListAdProductsResponse, AdProduct> ListAdProducts(ListAdProductsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListAdProductsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListAdProductsRequest, ListAdProductsResponse, AdProduct>(_callListAdProducts, request, callSettings);
        }

        /// <summary>
        /// Lists `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="AdProduct"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListAdProductsResponse, AdProduct> ListAdProductsAsync(ListAdProductsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListAdProductsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListAdProductsRequest, ListAdProductsResponse, AdProduct>(_callListAdProducts, request, callSettings);
        }

        /// <summary>
        /// Creates an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AdProduct CreateAdProduct(CreateAdProductRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateAdProductRequest(ref request, ref callSettings);
            return _callCreateAdProduct.Sync(request, callSettings);
        }

        /// <summary>
        /// Creates an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AdProduct> CreateAdProductAsync(CreateAdProductRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateAdProductRequest(ref request, ref callSettings);
            return _callCreateAdProduct.Async(request, callSettings);
        }

        /// <summary>
        /// Creates `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchCreateAdProductsResponse BatchCreateAdProducts(BatchCreateAdProductsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchCreateAdProductsRequest(ref request, ref callSettings);
            return _callBatchCreateAdProducts.Sync(request, callSettings);
        }

        /// <summary>
        /// Creates `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchCreateAdProductsResponse> BatchCreateAdProductsAsync(BatchCreateAdProductsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchCreateAdProductsRequest(ref request, ref callSettings);
            return _callBatchCreateAdProducts.Async(request, callSettings);
        }

        /// <summary>
        /// Updates an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AdProduct UpdateAdProduct(UpdateAdProductRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_UpdateAdProductRequest(ref request, ref callSettings);
            return _callUpdateAdProduct.Sync(request, callSettings);
        }

        /// <summary>
        /// Updates an `AdProduct` object.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AdProduct> UpdateAdProductAsync(UpdateAdProductRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_UpdateAdProductRequest(ref request, ref callSettings);
            return _callUpdateAdProduct.Async(request, callSettings);
        }

        /// <summary>
        /// Batch updates `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchUpdateAdProductsResponse BatchUpdateAdProducts(BatchUpdateAdProductsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchUpdateAdProductsRequest(ref request, ref callSettings);
            return _callBatchUpdateAdProducts.Sync(request, callSettings);
        }

        /// <summary>
        /// Batch updates `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchUpdateAdProductsResponse> BatchUpdateAdProductsAsync(BatchUpdateAdProductsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchUpdateAdProductsRequest(ref request, ref callSettings);
            return _callBatchUpdateAdProducts.Async(request, callSettings);
        }

        /// <summary>
        /// Batch archives `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchArchiveAdProductsResponse BatchArchiveAdProducts(BatchArchiveAdProductsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchArchiveAdProductsRequest(ref request, ref callSettings);
            return _callBatchArchiveAdProducts.Sync(request, callSettings);
        }

        /// <summary>
        /// Batch archives `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchArchiveAdProductsResponse> BatchArchiveAdProductsAsync(BatchArchiveAdProductsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchArchiveAdProductsRequest(ref request, ref callSettings);
            return _callBatchArchiveAdProducts.Async(request, callSettings);
        }

        /// <summary>
        /// Batch unarchives `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override BatchUnarchiveAdProductsResponse BatchUnarchiveAdProducts(BatchUnarchiveAdProductsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchUnarchiveAdProductsRequest(ref request, ref callSettings);
            return _callBatchUnarchiveAdProducts.Sync(request, callSettings);
        }

        /// <summary>
        /// Batch unarchives `AdProduct` objects.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<BatchUnarchiveAdProductsResponse> BatchUnarchiveAdProductsAsync(BatchUnarchiveAdProductsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_BatchUnarchiveAdProductsRequest(ref request, ref callSettings);
            return _callBatchUnarchiveAdProducts.Async(request, callSettings);
        }
    }

    public partial class ListAdProductsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListAdProductsResponse : gaxgrpc::IPageResponse<AdProduct>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<AdProduct> GetEnumerator() => AdProducts.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
