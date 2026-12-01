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
using gcav = Google.Cloud.AgentRegistry.V1;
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

namespace Google.Cloud.AgentRegistryEndpoint.V1
{
    /// <summary>Settings for <see cref="AgentRegistryEndpointClient"/> instances.</summary>
    public sealed partial class AgentRegistryEndpointSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="AgentRegistryEndpointSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="AgentRegistryEndpointSettings"/>.</returns>
        public static AgentRegistryEndpointSettings GetDefault() => new AgentRegistryEndpointSettings();

        /// <summary>
        /// Constructs a new <see cref="AgentRegistryEndpointSettings"/> object with default settings.
        /// </summary>
        public AgentRegistryEndpointSettings()
        {
        }

        private AgentRegistryEndpointSettings(AgentRegistryEndpointSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            GetAiApplicationMcpServerSettings = existing.GetAiApplicationMcpServerSettings;
            GetAiApplicationEndpointSettings = existing.GetAiApplicationEndpointSettings;
            ListAiApplicationAgentsSettings = existing.ListAiApplicationAgentsSettings;
            ListAiApplicationMcpServersSettings = existing.ListAiApplicationMcpServersSettings;
            ListAiApplicationEndpointsSettings = existing.ListAiApplicationEndpointsSettings;
            OnCopy(existing);
        }

        partial void OnCopy(AgentRegistryEndpointSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AgentRegistryEndpointClient.GetAiApplicationMcpServer</c> and
        /// <c>AgentRegistryEndpointClient.GetAiApplicationMcpServerAsync</c>.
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
        public gaxgrpc::CallSettings GetAiApplicationMcpServerSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AgentRegistryEndpointClient.GetAiApplicationEndpoint</c> and
        /// <c>AgentRegistryEndpointClient.GetAiApplicationEndpointAsync</c>.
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
        public gaxgrpc::CallSettings GetAiApplicationEndpointSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AgentRegistryEndpointClient.ListAiApplicationAgents</c> and
        /// <c>AgentRegistryEndpointClient.ListAiApplicationAgentsAsync</c>.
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
        public gaxgrpc::CallSettings ListAiApplicationAgentsSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AgentRegistryEndpointClient.ListAiApplicationMcpServers</c> and
        /// <c>AgentRegistryEndpointClient.ListAiApplicationMcpServersAsync</c>.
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
        public gaxgrpc::CallSettings ListAiApplicationMcpServersSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>AgentRegistryEndpointClient.ListAiApplicationEndpoints</c> and
        /// <c>AgentRegistryEndpointClient.ListAiApplicationEndpointsAsync</c>.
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
        public gaxgrpc::CallSettings ListAiApplicationEndpointsSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="AgentRegistryEndpointSettings"/> object.</returns>
        public AgentRegistryEndpointSettings Clone() => new AgentRegistryEndpointSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="AgentRegistryEndpointClient"/> to provide simple configuration of credentials,
    /// endpoint etc.
    /// </summary>
    public sealed partial class AgentRegistryEndpointClientBuilder : gaxgrpc::ClientBuilderBase<AgentRegistryEndpointClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public AgentRegistryEndpointSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public AgentRegistryEndpointClientBuilder() : base(AgentRegistryEndpointClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref AgentRegistryEndpointClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<AgentRegistryEndpointClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override AgentRegistryEndpointClient Build()
        {
            AgentRegistryEndpointClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<AgentRegistryEndpointClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<AgentRegistryEndpointClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private AgentRegistryEndpointClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return AgentRegistryEndpointClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<AgentRegistryEndpointClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return AgentRegistryEndpointClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => AgentRegistryEndpointClient.ChannelPool;
    }

    /// <summary>AgentRegistryEndpoint client wrapper, for convenient use.</summary>
    /// <remarks>
    /// The localized dataplane API for Agent Registry.
    /// 
    /// This service provides access to the local catalog of agents and tools,
    /// allowing agents at runtime to quickly and securely look up peer agents or
    /// tools without querying the global control plane.
    /// </remarks>
    public abstract partial class AgentRegistryEndpointClient
    {
        /// <summary>
        /// The default endpoint for the AgentRegistryEndpoint service, which is a host of
        /// "agentregistryendpoint.googleapis.com" and a port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "agentregistryendpoint.googleapis.com:443";

        /// <summary>The default AgentRegistryEndpoint scopes.</summary>
        /// <remarks>
        /// The default AgentRegistryEndpoint scopes are:
        /// <list type="bullet">
        /// <item><description>https://www.googleapis.com/auth/agentregistry.read-only</description></item>
        /// <item><description>https://www.googleapis.com/auth/agentregistry.read-write</description></item>
        /// <item><description>https://www.googleapis.com/auth/cloud-platform</description></item>
        /// <item><description>https://www.googleapis.com/auth/cloud-platform.read-only</description></item>
        /// </list>
        /// </remarks>
        public static scg::IReadOnlyList<string> DefaultScopes { get; } = new sco::ReadOnlyCollection<string>(new string[]
        {
            "https://www.googleapis.com/auth/agentregistry.read-only",
            "https://www.googleapis.com/auth/agentregistry.read-write",
            "https://www.googleapis.com/auth/cloud-platform",
            "https://www.googleapis.com/auth/cloud-platform.read-only",
        });

        /// <summary>The service metadata associated with this client type.</summary>
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(AgentRegistryEndpoint.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Grpc | gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="AgentRegistryEndpointClient"/> using the default credentials, endpoint
        /// and settings. To specify custom credentials or other settings, use
        /// <see cref="AgentRegistryEndpointClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="AgentRegistryEndpointClient"/>.</returns>
        public static stt::Task<AgentRegistryEndpointClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new AgentRegistryEndpointClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="AgentRegistryEndpointClient"/> using the default credentials, endpoint
        /// and settings. To specify custom credentials or other settings, use
        /// <see cref="AgentRegistryEndpointClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="AgentRegistryEndpointClient"/>.</returns>
        public static AgentRegistryEndpointClient Create() => new AgentRegistryEndpointClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="AgentRegistryEndpointClient"/> which uses the specified call invoker for remote
        /// operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="AgentRegistryEndpointSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="AgentRegistryEndpointClient"/>.</returns>
        internal static AgentRegistryEndpointClient Create(grpccore::CallInvoker callInvoker, AgentRegistryEndpointSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            AgentRegistryEndpoint.AgentRegistryEndpointClient grpcClient = new AgentRegistryEndpoint.AgentRegistryEndpointClient(callInvoker);
            return new AgentRegistryEndpointClientImpl(grpcClient, settings, logger);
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

        /// <summary>The underlying gRPC AgentRegistryEndpoint client</summary>
        public virtual AgentRegistryEndpoint.AgentRegistryEndpointClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Gets an MCP server active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual gcav::McpServer GetAiApplicationMcpServer(GetAiApplicationMcpServerRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets an MCP server active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<gcav::McpServer> GetAiApplicationMcpServerAsync(GetAiApplicationMcpServerRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets an MCP server active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<gcav::McpServer> GetAiApplicationMcpServerAsync(GetAiApplicationMcpServerRequest request, st::CancellationToken cancellationToken) =>
            GetAiApplicationMcpServerAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets an MCP server active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the MCP server, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}/mcpServers/{mcp_server}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual gcav::McpServer GetAiApplicationMcpServer(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetAiApplicationMcpServer(new GetAiApplicationMcpServerRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets an MCP server active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the MCP server, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}/mcpServers/{mcp_server}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<gcav::McpServer> GetAiApplicationMcpServerAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetAiApplicationMcpServerAsync(new GetAiApplicationMcpServerRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets an MCP server active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the MCP server, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}/mcpServers/{mcp_server}`.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<gcav::McpServer> GetAiApplicationMcpServerAsync(string name, st::CancellationToken cancellationToken) =>
            GetAiApplicationMcpServerAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets an endpoint active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual gcav::Endpoint GetAiApplicationEndpoint(GetAiApplicationEndpointRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets an endpoint active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<gcav::Endpoint> GetAiApplicationEndpointAsync(GetAiApplicationEndpointRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets an endpoint active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<gcav::Endpoint> GetAiApplicationEndpointAsync(GetAiApplicationEndpointRequest request, st::CancellationToken cancellationToken) =>
            GetAiApplicationEndpointAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets an endpoint active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the endpoint, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}/endpoints/{endpoint}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual gcav::Endpoint GetAiApplicationEndpoint(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetAiApplicationEndpoint(new GetAiApplicationEndpointRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets an endpoint active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the endpoint, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}/endpoints/{endpoint}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<gcav::Endpoint> GetAiApplicationEndpointAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetAiApplicationEndpointAsync(new GetAiApplicationEndpointRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets an endpoint active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The resource name of the endpoint, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}/endpoints/{endpoint}`.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<gcav::Endpoint> GetAiApplicationEndpointAsync(string name, st::CancellationToken cancellationToken) =>
            GetAiApplicationEndpointAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Lists agents active within the localized dataplane of the AI Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="gcav::Agent"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAiApplicationAgentsResponse, gcav::Agent> ListAiApplicationAgents(ListAiApplicationAgentsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists agents active within the localized dataplane of the AI Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="gcav::Agent"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAiApplicationAgentsResponse, gcav::Agent> ListAiApplicationAgentsAsync(ListAiApplicationAgentsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists agents active within the localized dataplane of the AI Application.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource name, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}`.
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
        /// <returns>A pageable sequence of <see cref="gcav::Agent"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAiApplicationAgentsResponse, gcav::Agent> ListAiApplicationAgents(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAiApplicationAgentsRequest request = new ListAiApplicationAgentsRequest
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
            return ListAiApplicationAgents(request, callSettings);
        }

        /// <summary>
        /// Lists agents active within the localized dataplane of the AI Application.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource name, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}`.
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
        /// <returns>A pageable asynchronous sequence of <see cref="gcav::Agent"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAiApplicationAgentsResponse, gcav::Agent> ListAiApplicationAgentsAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAiApplicationAgentsRequest request = new ListAiApplicationAgentsRequest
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
            return ListAiApplicationAgentsAsync(request, callSettings);
        }

        /// <summary>
        /// Lists MCP servers active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="gcav::McpServer"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAiApplicationMcpServersResponse, gcav::McpServer> ListAiApplicationMcpServers(ListAiApplicationMcpServersRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists MCP servers active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="gcav::McpServer"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAiApplicationMcpServersResponse, gcav::McpServer> ListAiApplicationMcpServersAsync(ListAiApplicationMcpServersRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists MCP servers active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource name, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}`.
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
        /// <returns>A pageable sequence of <see cref="gcav::McpServer"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAiApplicationMcpServersResponse, gcav::McpServer> ListAiApplicationMcpServers(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAiApplicationMcpServersRequest request = new ListAiApplicationMcpServersRequest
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
            return ListAiApplicationMcpServers(request, callSettings);
        }

        /// <summary>
        /// Lists MCP servers active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource name, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}`.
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
        /// <returns>A pageable asynchronous sequence of <see cref="gcav::McpServer"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAiApplicationMcpServersResponse, gcav::McpServer> ListAiApplicationMcpServersAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAiApplicationMcpServersRequest request = new ListAiApplicationMcpServersRequest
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
            return ListAiApplicationMcpServersAsync(request, callSettings);
        }

        /// <summary>
        /// Lists endpoints active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="gcav::Endpoint"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAiApplicationEndpointsResponse, gcav::Endpoint> ListAiApplicationEndpoints(ListAiApplicationEndpointsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists endpoints active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="gcav::Endpoint"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAiApplicationEndpointsResponse, gcav::Endpoint> ListAiApplicationEndpointsAsync(ListAiApplicationEndpointsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists endpoints active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource name, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}`.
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
        /// <returns>A pageable sequence of <see cref="gcav::Endpoint"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListAiApplicationEndpointsResponse, gcav::Endpoint> ListAiApplicationEndpoints(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAiApplicationEndpointsRequest request = new ListAiApplicationEndpointsRequest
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
            return ListAiApplicationEndpoints(request, callSettings);
        }

        /// <summary>
        /// Lists endpoints active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource name, in the format
        /// `projects/{project}/locations/{location}/aiApplications/{ai_application}`.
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
        /// <returns>A pageable asynchronous sequence of <see cref="gcav::Endpoint"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListAiApplicationEndpointsResponse, gcav::Endpoint> ListAiApplicationEndpointsAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListAiApplicationEndpointsRequest request = new ListAiApplicationEndpointsRequest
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
            return ListAiApplicationEndpointsAsync(request, callSettings);
        }
    }

    /// <summary>AgentRegistryEndpoint client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// The localized dataplane API for Agent Registry.
    /// 
    /// This service provides access to the local catalog of agents and tools,
    /// allowing agents at runtime to quickly and securely look up peer agents or
    /// tools without querying the global control plane.
    /// </remarks>
    public sealed partial class AgentRegistryEndpointClientImpl : AgentRegistryEndpointClient
    {
        private readonly gaxgrpc::ApiCall<GetAiApplicationMcpServerRequest, gcav::McpServer> _callGetAiApplicationMcpServer;

        private readonly gaxgrpc::ApiCall<GetAiApplicationEndpointRequest, gcav::Endpoint> _callGetAiApplicationEndpoint;

        private readonly gaxgrpc::ApiCall<ListAiApplicationAgentsRequest, ListAiApplicationAgentsResponse> _callListAiApplicationAgents;

        private readonly gaxgrpc::ApiCall<ListAiApplicationMcpServersRequest, ListAiApplicationMcpServersResponse> _callListAiApplicationMcpServers;

        private readonly gaxgrpc::ApiCall<ListAiApplicationEndpointsRequest, ListAiApplicationEndpointsResponse> _callListAiApplicationEndpoints;

        /// <summary>
        /// Constructs a client wrapper for the AgentRegistryEndpoint service, with the specified gRPC client and
        /// settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">The base <see cref="AgentRegistryEndpointSettings"/> used within this client.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public AgentRegistryEndpointClientImpl(AgentRegistryEndpoint.AgentRegistryEndpointClient grpcClient, AgentRegistryEndpointSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            AgentRegistryEndpointSettings effectiveSettings = settings ?? AgentRegistryEndpointSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            _callGetAiApplicationMcpServer = clientHelper.BuildApiCall<GetAiApplicationMcpServerRequest, gcav::McpServer>("GetAiApplicationMcpServer", grpcClient.GetAiApplicationMcpServerAsync, grpcClient.GetAiApplicationMcpServer, effectiveSettings.GetAiApplicationMcpServerSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetAiApplicationMcpServer);
            Modify_GetAiApplicationMcpServerApiCall(ref _callGetAiApplicationMcpServer);
            _callGetAiApplicationEndpoint = clientHelper.BuildApiCall<GetAiApplicationEndpointRequest, gcav::Endpoint>("GetAiApplicationEndpoint", grpcClient.GetAiApplicationEndpointAsync, grpcClient.GetAiApplicationEndpoint, effectiveSettings.GetAiApplicationEndpointSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetAiApplicationEndpoint);
            Modify_GetAiApplicationEndpointApiCall(ref _callGetAiApplicationEndpoint);
            _callListAiApplicationAgents = clientHelper.BuildApiCall<ListAiApplicationAgentsRequest, ListAiApplicationAgentsResponse>("ListAiApplicationAgents", grpcClient.ListAiApplicationAgentsAsync, grpcClient.ListAiApplicationAgents, effectiveSettings.ListAiApplicationAgentsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListAiApplicationAgents);
            Modify_ListAiApplicationAgentsApiCall(ref _callListAiApplicationAgents);
            _callListAiApplicationMcpServers = clientHelper.BuildApiCall<ListAiApplicationMcpServersRequest, ListAiApplicationMcpServersResponse>("ListAiApplicationMcpServers", grpcClient.ListAiApplicationMcpServersAsync, grpcClient.ListAiApplicationMcpServers, effectiveSettings.ListAiApplicationMcpServersSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListAiApplicationMcpServers);
            Modify_ListAiApplicationMcpServersApiCall(ref _callListAiApplicationMcpServers);
            _callListAiApplicationEndpoints = clientHelper.BuildApiCall<ListAiApplicationEndpointsRequest, ListAiApplicationEndpointsResponse>("ListAiApplicationEndpoints", grpcClient.ListAiApplicationEndpointsAsync, grpcClient.ListAiApplicationEndpoints, effectiveSettings.ListAiApplicationEndpointsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListAiApplicationEndpoints);
            Modify_ListAiApplicationEndpointsApiCall(ref _callListAiApplicationEndpoints);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_GetAiApplicationMcpServerApiCall(ref gaxgrpc::ApiCall<GetAiApplicationMcpServerRequest, gcav::McpServer> call);

        partial void Modify_GetAiApplicationEndpointApiCall(ref gaxgrpc::ApiCall<GetAiApplicationEndpointRequest, gcav::Endpoint> call);

        partial void Modify_ListAiApplicationAgentsApiCall(ref gaxgrpc::ApiCall<ListAiApplicationAgentsRequest, ListAiApplicationAgentsResponse> call);

        partial void Modify_ListAiApplicationMcpServersApiCall(ref gaxgrpc::ApiCall<ListAiApplicationMcpServersRequest, ListAiApplicationMcpServersResponse> call);

        partial void Modify_ListAiApplicationEndpointsApiCall(ref gaxgrpc::ApiCall<ListAiApplicationEndpointsRequest, ListAiApplicationEndpointsResponse> call);

        partial void OnConstruction(AgentRegistryEndpoint.AgentRegistryEndpointClient grpcClient, AgentRegistryEndpointSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC AgentRegistryEndpoint client</summary>
        public override AgentRegistryEndpoint.AgentRegistryEndpointClient GrpcClient { get; }

        partial void Modify_GetAiApplicationMcpServerRequest(ref GetAiApplicationMcpServerRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_GetAiApplicationEndpointRequest(ref GetAiApplicationEndpointRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListAiApplicationAgentsRequest(ref ListAiApplicationAgentsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListAiApplicationMcpServersRequest(ref ListAiApplicationMcpServersRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListAiApplicationEndpointsRequest(ref ListAiApplicationEndpointsRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>
        /// Gets an MCP server active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override gcav::McpServer GetAiApplicationMcpServer(GetAiApplicationMcpServerRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetAiApplicationMcpServerRequest(ref request, ref callSettings);
            return _callGetAiApplicationMcpServer.Sync(request, callSettings);
        }

        /// <summary>
        /// Gets an MCP server active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<gcav::McpServer> GetAiApplicationMcpServerAsync(GetAiApplicationMcpServerRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetAiApplicationMcpServerRequest(ref request, ref callSettings);
            return _callGetAiApplicationMcpServer.Async(request, callSettings);
        }

        /// <summary>
        /// Gets an endpoint active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override gcav::Endpoint GetAiApplicationEndpoint(GetAiApplicationEndpointRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetAiApplicationEndpointRequest(ref request, ref callSettings);
            return _callGetAiApplicationEndpoint.Sync(request, callSettings);
        }

        /// <summary>
        /// Gets an endpoint active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<gcav::Endpoint> GetAiApplicationEndpointAsync(GetAiApplicationEndpointRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetAiApplicationEndpointRequest(ref request, ref callSettings);
            return _callGetAiApplicationEndpoint.Async(request, callSettings);
        }

        /// <summary>
        /// Lists agents active within the localized dataplane of the AI Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="gcav::Agent"/> resources.</returns>
        public override gax::PagedEnumerable<ListAiApplicationAgentsResponse, gcav::Agent> ListAiApplicationAgents(ListAiApplicationAgentsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListAiApplicationAgentsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListAiApplicationAgentsRequest, ListAiApplicationAgentsResponse, gcav::Agent>(_callListAiApplicationAgents, request, callSettings);
        }

        /// <summary>
        /// Lists agents active within the localized dataplane of the AI Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="gcav::Agent"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListAiApplicationAgentsResponse, gcav::Agent> ListAiApplicationAgentsAsync(ListAiApplicationAgentsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListAiApplicationAgentsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListAiApplicationAgentsRequest, ListAiApplicationAgentsResponse, gcav::Agent>(_callListAiApplicationAgents, request, callSettings);
        }

        /// <summary>
        /// Lists MCP servers active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="gcav::McpServer"/> resources.</returns>
        public override gax::PagedEnumerable<ListAiApplicationMcpServersResponse, gcav::McpServer> ListAiApplicationMcpServers(ListAiApplicationMcpServersRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListAiApplicationMcpServersRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListAiApplicationMcpServersRequest, ListAiApplicationMcpServersResponse, gcav::McpServer>(_callListAiApplicationMcpServers, request, callSettings);
        }

        /// <summary>
        /// Lists MCP servers active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="gcav::McpServer"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListAiApplicationMcpServersResponse, gcav::McpServer> ListAiApplicationMcpServersAsync(ListAiApplicationMcpServersRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListAiApplicationMcpServersRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListAiApplicationMcpServersRequest, ListAiApplicationMcpServersResponse, gcav::McpServer>(_callListAiApplicationMcpServers, request, callSettings);
        }

        /// <summary>
        /// Lists endpoints active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="gcav::Endpoint"/> resources.</returns>
        public override gax::PagedEnumerable<ListAiApplicationEndpointsResponse, gcav::Endpoint> ListAiApplicationEndpoints(ListAiApplicationEndpointsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListAiApplicationEndpointsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListAiApplicationEndpointsRequest, ListAiApplicationEndpointsResponse, gcav::Endpoint>(_callListAiApplicationEndpoints, request, callSettings);
        }

        /// <summary>
        /// Lists endpoints active within the localized dataplane of the AI
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="gcav::Endpoint"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListAiApplicationEndpointsResponse, gcav::Endpoint> ListAiApplicationEndpointsAsync(ListAiApplicationEndpointsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListAiApplicationEndpointsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListAiApplicationEndpointsRequest, ListAiApplicationEndpointsResponse, gcav::Endpoint>(_callListAiApplicationEndpoints, request, callSettings);
        }
    }

    public partial class ListAiApplicationAgentsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListAiApplicationMcpServersRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListAiApplicationEndpointsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListAiApplicationAgentsResponse : gaxgrpc::IPageResponse<gcav::Agent>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<gcav::Agent> GetEnumerator() => Agents.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class ListAiApplicationMcpServersResponse : gaxgrpc::IPageResponse<gcav::McpServer>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<gcav::McpServer> GetEnumerator() => McpServers.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class ListAiApplicationEndpointsResponse : gaxgrpc::IPageResponse<gcav::Endpoint>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<gcav::Endpoint> GetEnumerator() => Endpoints.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
