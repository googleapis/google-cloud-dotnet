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

namespace Google.Shopping.Merchant.Accounts.V1
{
    /// <summary>Settings for <see cref="LoyaltyProgramServiceClient"/> instances.</summary>
    public sealed partial class LoyaltyProgramServiceSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="LoyaltyProgramServiceSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="LoyaltyProgramServiceSettings"/>.</returns>
        public static LoyaltyProgramServiceSettings GetDefault() => new LoyaltyProgramServiceSettings();

        /// <summary>
        /// Constructs a new <see cref="LoyaltyProgramServiceSettings"/> object with default settings.
        /// </summary>
        public LoyaltyProgramServiceSettings()
        {
        }

        private LoyaltyProgramServiceSettings(LoyaltyProgramServiceSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            CreateLoyaltyProgramSettings = existing.CreateLoyaltyProgramSettings;
            GetLoyaltyProgramSettings = existing.GetLoyaltyProgramSettings;
            ListLoyaltyProgramsSettings = existing.ListLoyaltyProgramsSettings;
            UpdateLoyaltyProgramSettings = existing.UpdateLoyaltyProgramSettings;
            DeleteLoyaltyProgramSettings = existing.DeleteLoyaltyProgramSettings;
            OnCopy(existing);
        }

        partial void OnCopy(LoyaltyProgramServiceSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>LoyaltyProgramServiceClient.CreateLoyaltyProgram</c> and
        /// <c>LoyaltyProgramServiceClient.CreateLoyaltyProgramAsync</c>.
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
        public gaxgrpc::CallSettings CreateLoyaltyProgramSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>LoyaltyProgramServiceClient.GetLoyaltyProgram</c> and
        /// <c>LoyaltyProgramServiceClient.GetLoyaltyProgramAsync</c>.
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
        public gaxgrpc::CallSettings GetLoyaltyProgramSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>LoyaltyProgramServiceClient.ListLoyaltyPrograms</c> and
        /// <c>LoyaltyProgramServiceClient.ListLoyaltyProgramsAsync</c>.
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
        public gaxgrpc::CallSettings ListLoyaltyProgramsSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>LoyaltyProgramServiceClient.UpdateLoyaltyProgram</c> and
        /// <c>LoyaltyProgramServiceClient.UpdateLoyaltyProgramAsync</c>.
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
        public gaxgrpc::CallSettings UpdateLoyaltyProgramSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>LoyaltyProgramServiceClient.DeleteLoyaltyProgram</c> and
        /// <c>LoyaltyProgramServiceClient.DeleteLoyaltyProgramAsync</c>.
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
        public gaxgrpc::CallSettings DeleteLoyaltyProgramSettings { get; set; } = gaxgrpc::CallSettingsExtensions.WithRetry(gaxgrpc::CallSettings.FromExpiration(gax::Expiration.FromTimeout(sys::TimeSpan.FromMilliseconds(60000))), gaxgrpc::RetrySettings.FromExponentialBackoff(maxAttempts: 5, initialBackoff: sys::TimeSpan.FromMilliseconds(1000), maxBackoff: sys::TimeSpan.FromMilliseconds(10000), backoffMultiplier: 1.3, retryFilter: gaxgrpc::RetrySettings.FilterForStatusCodes(grpccore::StatusCode.Unavailable)));

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="LoyaltyProgramServiceSettings"/> object.</returns>
        public LoyaltyProgramServiceSettings Clone() => new LoyaltyProgramServiceSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="LoyaltyProgramServiceClient"/> to provide simple configuration of credentials,
    /// endpoint etc.
    /// </summary>
    public sealed partial class LoyaltyProgramServiceClientBuilder : gaxgrpc::ClientBuilderBase<LoyaltyProgramServiceClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public LoyaltyProgramServiceSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public LoyaltyProgramServiceClientBuilder() : base(LoyaltyProgramServiceClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref LoyaltyProgramServiceClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<LoyaltyProgramServiceClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override LoyaltyProgramServiceClient Build()
        {
            LoyaltyProgramServiceClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<LoyaltyProgramServiceClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<LoyaltyProgramServiceClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private LoyaltyProgramServiceClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return LoyaltyProgramServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<LoyaltyProgramServiceClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return LoyaltyProgramServiceClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => LoyaltyProgramServiceClient.ChannelPool;
    }

    /// <summary>LoyaltyProgramService client wrapper, for convenient use.</summary>
    /// <remarks>
    /// Manage and modify only self-created loyalty programs.
    /// 
    /// For more information, see
    /// [Manage loyalty
    /// programs](https://developers.google.com/merchant/api/guides/loyalty/loyalty-programs).
    /// </remarks>
    public abstract partial class LoyaltyProgramServiceClient
    {
        /// <summary>
        /// The default endpoint for the LoyaltyProgramService service, which is a host of "merchantapi.googleapis.com"
        /// and a port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "merchantapi.googleapis.com:443";

        /// <summary>The default LoyaltyProgramService scopes.</summary>
        /// <remarks>
        /// The default LoyaltyProgramService scopes are:
        /// <list type="bullet"><item><description>https://www.googleapis.com/auth/content</description></item></list>
        /// </remarks>
        public static scg::IReadOnlyList<string> DefaultScopes { get; } = new sco::ReadOnlyCollection<string>(new string[]
        {
            "https://www.googleapis.com/auth/content",
        });

        /// <summary>The service metadata associated with this client type.</summary>
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(LoyaltyProgramService.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Grpc | gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="LoyaltyProgramServiceClient"/> using the default credentials, endpoint
        /// and settings. To specify custom credentials or other settings, use
        /// <see cref="LoyaltyProgramServiceClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="LoyaltyProgramServiceClient"/>.</returns>
        public static stt::Task<LoyaltyProgramServiceClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new LoyaltyProgramServiceClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="LoyaltyProgramServiceClient"/> using the default credentials, endpoint
        /// and settings. To specify custom credentials or other settings, use
        /// <see cref="LoyaltyProgramServiceClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="LoyaltyProgramServiceClient"/>.</returns>
        public static LoyaltyProgramServiceClient Create() => new LoyaltyProgramServiceClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="LoyaltyProgramServiceClient"/> which uses the specified call invoker for remote
        /// operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="LoyaltyProgramServiceSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="LoyaltyProgramServiceClient"/>.</returns>
        internal static LoyaltyProgramServiceClient Create(grpccore::CallInvoker callInvoker, LoyaltyProgramServiceSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            LoyaltyProgramService.LoyaltyProgramServiceClient grpcClient = new LoyaltyProgramService.LoyaltyProgramServiceClient(callInvoker);
            return new LoyaltyProgramServiceClientImpl(grpcClient, settings, logger);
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

        /// <summary>The underlying gRPC LoyaltyProgramService client</summary>
        public virtual LoyaltyProgramService.LoyaltyProgramServiceClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Creates a new `LoyaltyProgram`.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual LoyaltyProgram CreateLoyaltyProgram(CreateLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates a new `LoyaltyProgram`.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> CreateLoyaltyProgramAsync(CreateLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates a new `LoyaltyProgram`.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> CreateLoyaltyProgramAsync(CreateLoyaltyProgramRequest request, st::CancellationToken cancellationToken) =>
            CreateLoyaltyProgramAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates a new `LoyaltyProgram`.
        /// </summary>
        /// <param name="parent">
        /// Required. The account and program which owns the `LoyaltyProgram`. Format:
        /// `accounts/{account}/programs/{program}`.
        /// </param>
        /// <param name="loyaltyProgram">
        /// Required. The `LoyaltyProgram` to create.
        /// </param>
        /// <param name="programLabel">
        /// Required. A unique identifier for the `LoyaltyProgram`. This
        /// `program_label` will not be displayed to users. The `program_label` must
        /// not contain spaces. This identifier can have a max length of 25 characters.
        /// The `program_label` cannot be changed once set. This `program_label` will
        /// be used to generate `loyalty_program.name`, which will have the format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{program_label}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual LoyaltyProgram CreateLoyaltyProgram(string parent, LoyaltyProgram loyaltyProgram, string programLabel, gaxgrpc::CallSettings callSettings = null) =>
            CreateLoyaltyProgram(new CreateLoyaltyProgramRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                ProgramLabel = gax::GaxPreconditions.CheckNotNullOrEmpty(programLabel, nameof(programLabel)),
                LoyaltyProgram = gax::GaxPreconditions.CheckNotNull(loyaltyProgram, nameof(loyaltyProgram)),
            }, callSettings);

        /// <summary>
        /// Creates a new `LoyaltyProgram`.
        /// </summary>
        /// <param name="parent">
        /// Required. The account and program which owns the `LoyaltyProgram`. Format:
        /// `accounts/{account}/programs/{program}`.
        /// </param>
        /// <param name="loyaltyProgram">
        /// Required. The `LoyaltyProgram` to create.
        /// </param>
        /// <param name="programLabel">
        /// Required. A unique identifier for the `LoyaltyProgram`. This
        /// `program_label` will not be displayed to users. The `program_label` must
        /// not contain spaces. This identifier can have a max length of 25 characters.
        /// The `program_label` cannot be changed once set. This `program_label` will
        /// be used to generate `loyalty_program.name`, which will have the format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{program_label}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> CreateLoyaltyProgramAsync(string parent, LoyaltyProgram loyaltyProgram, string programLabel, gaxgrpc::CallSettings callSettings = null) =>
            CreateLoyaltyProgramAsync(new CreateLoyaltyProgramRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                ProgramLabel = gax::GaxPreconditions.CheckNotNullOrEmpty(programLabel, nameof(programLabel)),
                LoyaltyProgram = gax::GaxPreconditions.CheckNotNull(loyaltyProgram, nameof(loyaltyProgram)),
            }, callSettings);

        /// <summary>
        /// Creates a new `LoyaltyProgram`.
        /// </summary>
        /// <param name="parent">
        /// Required. The account and program which owns the `LoyaltyProgram`. Format:
        /// `accounts/{account}/programs/{program}`.
        /// </param>
        /// <param name="loyaltyProgram">
        /// Required. The `LoyaltyProgram` to create.
        /// </param>
        /// <param name="programLabel">
        /// Required. A unique identifier for the `LoyaltyProgram`. This
        /// `program_label` will not be displayed to users. The `program_label` must
        /// not contain spaces. This identifier can have a max length of 25 characters.
        /// The `program_label` cannot be changed once set. This `program_label` will
        /// be used to generate `loyalty_program.name`, which will have the format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{program_label}`.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> CreateLoyaltyProgramAsync(string parent, LoyaltyProgram loyaltyProgram, string programLabel, st::CancellationToken cancellationToken) =>
            CreateLoyaltyProgramAsync(parent, loyaltyProgram, programLabel, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates a new `LoyaltyProgram`.
        /// </summary>
        /// <param name="parent">
        /// Required. The account and program which owns the `LoyaltyProgram`. Format:
        /// `accounts/{account}/programs/{program}`.
        /// </param>
        /// <param name="loyaltyProgram">
        /// Required. The `LoyaltyProgram` to create.
        /// </param>
        /// <param name="programLabel">
        /// Required. A unique identifier for the `LoyaltyProgram`. This
        /// `program_label` will not be displayed to users. The `program_label` must
        /// not contain spaces. This identifier can have a max length of 25 characters.
        /// The `program_label` cannot be changed once set. This `program_label` will
        /// be used to generate `loyalty_program.name`, which will have the format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{program_label}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual LoyaltyProgram CreateLoyaltyProgram(ProgramName parent, LoyaltyProgram loyaltyProgram, string programLabel, gaxgrpc::CallSettings callSettings = null) =>
            CreateLoyaltyProgram(new CreateLoyaltyProgramRequest
            {
                ParentAsProgramName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProgramLabel = gax::GaxPreconditions.CheckNotNullOrEmpty(programLabel, nameof(programLabel)),
                LoyaltyProgram = gax::GaxPreconditions.CheckNotNull(loyaltyProgram, nameof(loyaltyProgram)),
            }, callSettings);

        /// <summary>
        /// Creates a new `LoyaltyProgram`.
        /// </summary>
        /// <param name="parent">
        /// Required. The account and program which owns the `LoyaltyProgram`. Format:
        /// `accounts/{account}/programs/{program}`.
        /// </param>
        /// <param name="loyaltyProgram">
        /// Required. The `LoyaltyProgram` to create.
        /// </param>
        /// <param name="programLabel">
        /// Required. A unique identifier for the `LoyaltyProgram`. This
        /// `program_label` will not be displayed to users. The `program_label` must
        /// not contain spaces. This identifier can have a max length of 25 characters.
        /// The `program_label` cannot be changed once set. This `program_label` will
        /// be used to generate `loyalty_program.name`, which will have the format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{program_label}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> CreateLoyaltyProgramAsync(ProgramName parent, LoyaltyProgram loyaltyProgram, string programLabel, gaxgrpc::CallSettings callSettings = null) =>
            CreateLoyaltyProgramAsync(new CreateLoyaltyProgramRequest
            {
                ParentAsProgramName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ProgramLabel = gax::GaxPreconditions.CheckNotNullOrEmpty(programLabel, nameof(programLabel)),
                LoyaltyProgram = gax::GaxPreconditions.CheckNotNull(loyaltyProgram, nameof(loyaltyProgram)),
            }, callSettings);

        /// <summary>
        /// Creates a new `LoyaltyProgram`.
        /// </summary>
        /// <param name="parent">
        /// Required. The account and program which owns the `LoyaltyProgram`. Format:
        /// `accounts/{account}/programs/{program}`.
        /// </param>
        /// <param name="loyaltyProgram">
        /// Required. The `LoyaltyProgram` to create.
        /// </param>
        /// <param name="programLabel">
        /// Required. A unique identifier for the `LoyaltyProgram`. This
        /// `program_label` will not be displayed to users. The `program_label` must
        /// not contain spaces. This identifier can have a max length of 25 characters.
        /// The `program_label` cannot be changed once set. This `program_label` will
        /// be used to generate `loyalty_program.name`, which will have the format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{program_label}`.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> CreateLoyaltyProgramAsync(ProgramName parent, LoyaltyProgram loyaltyProgram, string programLabel, st::CancellationToken cancellationToken) =>
            CreateLoyaltyProgramAsync(parent, loyaltyProgram, programLabel, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves a `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual LoyaltyProgram GetLoyaltyProgram(GetLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves a `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> GetLoyaltyProgramAsync(GetLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves a `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> GetLoyaltyProgramAsync(GetLoyaltyProgramRequest request, st::CancellationToken cancellationToken) =>
            GetLoyaltyProgramAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves a `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The `LoyaltyProgram` to be retrieved. Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual LoyaltyProgram GetLoyaltyProgram(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetLoyaltyProgram(new GetLoyaltyProgramRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The `LoyaltyProgram` to be retrieved. Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> GetLoyaltyProgramAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetLoyaltyProgramAsync(new GetLoyaltyProgramRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The `LoyaltyProgram` to be retrieved. Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> GetLoyaltyProgramAsync(string name, st::CancellationToken cancellationToken) =>
            GetLoyaltyProgramAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves a `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The `LoyaltyProgram` to be retrieved. Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual LoyaltyProgram GetLoyaltyProgram(LoyaltyProgramName name, gaxgrpc::CallSettings callSettings = null) =>
            GetLoyaltyProgram(new GetLoyaltyProgramRequest
            {
                LoyaltyProgramName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The `LoyaltyProgram` to be retrieved. Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> GetLoyaltyProgramAsync(LoyaltyProgramName name, gaxgrpc::CallSettings callSettings = null) =>
            GetLoyaltyProgramAsync(new GetLoyaltyProgramRequest
            {
                LoyaltyProgramName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Retrieves a `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The `LoyaltyProgram` to be retrieved. Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> GetLoyaltyProgramAsync(LoyaltyProgramName name, st::CancellationToken cancellationToken) =>
            GetLoyaltyProgramAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Retrieves a list of `LoyaltyProgram` for the account.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="LoyaltyProgram"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> ListLoyaltyPrograms(ListLoyaltyProgramsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves a list of `LoyaltyProgram` for the account.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="LoyaltyProgram"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> ListLoyaltyProgramsAsync(ListLoyaltyProgramsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Retrieves a list of `LoyaltyProgram` for the account.
        /// </summary>
        /// <param name="parent">
        /// Required. The account and program which owns the list of `LoyaltyProgram`.
        /// Format: `accounts/{account}/programs/{program}`.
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
        /// <returns>A pageable sequence of <see cref="LoyaltyProgram"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> ListLoyaltyPrograms(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListLoyaltyProgramsRequest request = new ListLoyaltyProgramsRequest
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
            return ListLoyaltyPrograms(request, callSettings);
        }

        /// <summary>
        /// Retrieves a list of `LoyaltyProgram` for the account.
        /// </summary>
        /// <param name="parent">
        /// Required. The account and program which owns the list of `LoyaltyProgram`.
        /// Format: `accounts/{account}/programs/{program}`.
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
        /// <returns>A pageable asynchronous sequence of <see cref="LoyaltyProgram"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> ListLoyaltyProgramsAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListLoyaltyProgramsRequest request = new ListLoyaltyProgramsRequest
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
            return ListLoyaltyProgramsAsync(request, callSettings);
        }

        /// <summary>
        /// Retrieves a list of `LoyaltyProgram` for the account.
        /// </summary>
        /// <param name="parent">
        /// Required. The account and program which owns the list of `LoyaltyProgram`.
        /// Format: `accounts/{account}/programs/{program}`.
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
        /// <returns>A pageable sequence of <see cref="LoyaltyProgram"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> ListLoyaltyPrograms(ProgramName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListLoyaltyProgramsRequest request = new ListLoyaltyProgramsRequest
            {
                ParentAsProgramName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListLoyaltyPrograms(request, callSettings);
        }

        /// <summary>
        /// Retrieves a list of `LoyaltyProgram` for the account.
        /// </summary>
        /// <param name="parent">
        /// Required. The account and program which owns the list of `LoyaltyProgram`.
        /// Format: `accounts/{account}/programs/{program}`.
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
        /// <returns>A pageable asynchronous sequence of <see cref="LoyaltyProgram"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> ListLoyaltyProgramsAsync(ProgramName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListLoyaltyProgramsRequest request = new ListLoyaltyProgramsRequest
            {
                ParentAsProgramName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return ListLoyaltyProgramsAsync(request, callSettings);
        }

        /// <summary>
        /// Updates the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual LoyaltyProgram UpdateLoyaltyProgram(UpdateLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Updates the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> UpdateLoyaltyProgramAsync(UpdateLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Updates the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> UpdateLoyaltyProgramAsync(UpdateLoyaltyProgramRequest request, st::CancellationToken cancellationToken) =>
            UpdateLoyaltyProgramAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Updates the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="loyaltyProgram">
        /// Required. The updated `LoyaltyProgram`.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The comma-separated field mask indicating the fields to update.
        /// If unset, a full replacement will be performed. Otherwise, a partial update
        /// will be performed. For example, an `update_mask` of
        /// `"program_name,signup_url"` would only update the `program_name` and
        /// `signup_url` fields of the `LoyaltyProgram`. Both snake_case and camelCase
        /// are supported.
        /// 
        /// For repeated fields that need to be updated, the entire repeated field will
        /// be replaced. It is recommended to do a GET request on the `LoyaltyProgram`
        /// first to get the current values of the repeated fields.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual LoyaltyProgram UpdateLoyaltyProgram(LoyaltyProgram loyaltyProgram, wkt::FieldMask updateMask, gaxgrpc::CallSettings callSettings = null) =>
            UpdateLoyaltyProgram(new UpdateLoyaltyProgramRequest
            {
                LoyaltyProgram = gax::GaxPreconditions.CheckNotNull(loyaltyProgram, nameof(loyaltyProgram)),
                UpdateMask = updateMask,
            }, callSettings);

        /// <summary>
        /// Updates the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="loyaltyProgram">
        /// Required. The updated `LoyaltyProgram`.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The comma-separated field mask indicating the fields to update.
        /// If unset, a full replacement will be performed. Otherwise, a partial update
        /// will be performed. For example, an `update_mask` of
        /// `"program_name,signup_url"` would only update the `program_name` and
        /// `signup_url` fields of the `LoyaltyProgram`. Both snake_case and camelCase
        /// are supported.
        /// 
        /// For repeated fields that need to be updated, the entire repeated field will
        /// be replaced. It is recommended to do a GET request on the `LoyaltyProgram`
        /// first to get the current values of the repeated fields.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> UpdateLoyaltyProgramAsync(LoyaltyProgram loyaltyProgram, wkt::FieldMask updateMask, gaxgrpc::CallSettings callSettings = null) =>
            UpdateLoyaltyProgramAsync(new UpdateLoyaltyProgramRequest
            {
                LoyaltyProgram = gax::GaxPreconditions.CheckNotNull(loyaltyProgram, nameof(loyaltyProgram)),
                UpdateMask = updateMask,
            }, callSettings);

        /// <summary>
        /// Updates the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="loyaltyProgram">
        /// Required. The updated `LoyaltyProgram`.
        /// </param>
        /// <param name="updateMask">
        /// Optional. The comma-separated field mask indicating the fields to update.
        /// If unset, a full replacement will be performed. Otherwise, a partial update
        /// will be performed. For example, an `update_mask` of
        /// `"program_name,signup_url"` would only update the `program_name` and
        /// `signup_url` fields of the `LoyaltyProgram`. Both snake_case and camelCase
        /// are supported.
        /// 
        /// For repeated fields that need to be updated, the entire repeated field will
        /// be replaced. It is recommended to do a GET request on the `LoyaltyProgram`
        /// first to get the current values of the repeated fields.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<LoyaltyProgram> UpdateLoyaltyProgramAsync(LoyaltyProgram loyaltyProgram, wkt::FieldMask updateMask, st::CancellationToken cancellationToken) =>
            UpdateLoyaltyProgramAsync(loyaltyProgram, updateMask, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deletes the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual void DeleteLoyaltyProgram(DeleteLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deletes the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteLoyaltyProgramAsync(DeleteLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deletes the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteLoyaltyProgramAsync(DeleteLoyaltyProgramRequest request, st::CancellationToken cancellationToken) =>
            DeleteLoyaltyProgramAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deletes the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the `LoyaltyProgram` to delete.
        /// Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual void DeleteLoyaltyProgram(string name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteLoyaltyProgram(new DeleteLoyaltyProgramRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the `LoyaltyProgram` to delete.
        /// Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteLoyaltyProgramAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteLoyaltyProgramAsync(new DeleteLoyaltyProgramRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the `LoyaltyProgram` to delete.
        /// Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteLoyaltyProgramAsync(string name, st::CancellationToken cancellationToken) =>
            DeleteLoyaltyProgramAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deletes the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the `LoyaltyProgram` to delete.
        /// Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual void DeleteLoyaltyProgram(LoyaltyProgramName name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteLoyaltyProgram(new DeleteLoyaltyProgramRequest
            {
                LoyaltyProgramName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the `LoyaltyProgram` to delete.
        /// Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteLoyaltyProgramAsync(LoyaltyProgramName name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteLoyaltyProgramAsync(new DeleteLoyaltyProgramRequest
            {
                LoyaltyProgramName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the `LoyaltyProgram` to delete.
        /// Format:
        /// `accounts/{account}/programs/{program}/loyaltyPrograms/{loyalty_program}`
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteLoyaltyProgramAsync(LoyaltyProgramName name, st::CancellationToken cancellationToken) =>
            DeleteLoyaltyProgramAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));
    }

    /// <summary>LoyaltyProgramService client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// Manage and modify only self-created loyalty programs.
    /// 
    /// For more information, see
    /// [Manage loyalty
    /// programs](https://developers.google.com/merchant/api/guides/loyalty/loyalty-programs).
    /// </remarks>
    public sealed partial class LoyaltyProgramServiceClientImpl : LoyaltyProgramServiceClient
    {
        private readonly gaxgrpc::ApiCall<CreateLoyaltyProgramRequest, LoyaltyProgram> _callCreateLoyaltyProgram;

        private readonly gaxgrpc::ApiCall<GetLoyaltyProgramRequest, LoyaltyProgram> _callGetLoyaltyProgram;

        private readonly gaxgrpc::ApiCall<ListLoyaltyProgramsRequest, ListLoyaltyProgramsResponse> _callListLoyaltyPrograms;

        private readonly gaxgrpc::ApiCall<UpdateLoyaltyProgramRequest, LoyaltyProgram> _callUpdateLoyaltyProgram;

        private readonly gaxgrpc::ApiCall<DeleteLoyaltyProgramRequest, wkt::Empty> _callDeleteLoyaltyProgram;

        /// <summary>
        /// Constructs a client wrapper for the LoyaltyProgramService service, with the specified gRPC client and
        /// settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">The base <see cref="LoyaltyProgramServiceSettings"/> used within this client.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public LoyaltyProgramServiceClientImpl(LoyaltyProgramService.LoyaltyProgramServiceClient grpcClient, LoyaltyProgramServiceSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            LoyaltyProgramServiceSettings effectiveSettings = settings ?? LoyaltyProgramServiceSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            _callCreateLoyaltyProgram = clientHelper.BuildApiCall<CreateLoyaltyProgramRequest, LoyaltyProgram>("CreateLoyaltyProgram", grpcClient.CreateLoyaltyProgramAsync, grpcClient.CreateLoyaltyProgram, effectiveSettings.CreateLoyaltyProgramSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callCreateLoyaltyProgram);
            Modify_CreateLoyaltyProgramApiCall(ref _callCreateLoyaltyProgram);
            _callGetLoyaltyProgram = clientHelper.BuildApiCall<GetLoyaltyProgramRequest, LoyaltyProgram>("GetLoyaltyProgram", grpcClient.GetLoyaltyProgramAsync, grpcClient.GetLoyaltyProgram, effectiveSettings.GetLoyaltyProgramSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetLoyaltyProgram);
            Modify_GetLoyaltyProgramApiCall(ref _callGetLoyaltyProgram);
            _callListLoyaltyPrograms = clientHelper.BuildApiCall<ListLoyaltyProgramsRequest, ListLoyaltyProgramsResponse>("ListLoyaltyPrograms", grpcClient.ListLoyaltyProgramsAsync, grpcClient.ListLoyaltyPrograms, effectiveSettings.ListLoyaltyProgramsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListLoyaltyPrograms);
            Modify_ListLoyaltyProgramsApiCall(ref _callListLoyaltyPrograms);
            _callUpdateLoyaltyProgram = clientHelper.BuildApiCall<UpdateLoyaltyProgramRequest, LoyaltyProgram>("UpdateLoyaltyProgram", grpcClient.UpdateLoyaltyProgramAsync, grpcClient.UpdateLoyaltyProgram, effectiveSettings.UpdateLoyaltyProgramSettings).WithGoogleRequestParam("loyalty_program.name", request => request.LoyaltyProgram?.Name);
            Modify_ApiCall(ref _callUpdateLoyaltyProgram);
            Modify_UpdateLoyaltyProgramApiCall(ref _callUpdateLoyaltyProgram);
            _callDeleteLoyaltyProgram = clientHelper.BuildApiCall<DeleteLoyaltyProgramRequest, wkt::Empty>("DeleteLoyaltyProgram", grpcClient.DeleteLoyaltyProgramAsync, grpcClient.DeleteLoyaltyProgram, effectiveSettings.DeleteLoyaltyProgramSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callDeleteLoyaltyProgram);
            Modify_DeleteLoyaltyProgramApiCall(ref _callDeleteLoyaltyProgram);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_CreateLoyaltyProgramApiCall(ref gaxgrpc::ApiCall<CreateLoyaltyProgramRequest, LoyaltyProgram> call);

        partial void Modify_GetLoyaltyProgramApiCall(ref gaxgrpc::ApiCall<GetLoyaltyProgramRequest, LoyaltyProgram> call);

        partial void Modify_ListLoyaltyProgramsApiCall(ref gaxgrpc::ApiCall<ListLoyaltyProgramsRequest, ListLoyaltyProgramsResponse> call);

        partial void Modify_UpdateLoyaltyProgramApiCall(ref gaxgrpc::ApiCall<UpdateLoyaltyProgramRequest, LoyaltyProgram> call);

        partial void Modify_DeleteLoyaltyProgramApiCall(ref gaxgrpc::ApiCall<DeleteLoyaltyProgramRequest, wkt::Empty> call);

        partial void OnConstruction(LoyaltyProgramService.LoyaltyProgramServiceClient grpcClient, LoyaltyProgramServiceSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC LoyaltyProgramService client</summary>
        public override LoyaltyProgramService.LoyaltyProgramServiceClient GrpcClient { get; }

        partial void Modify_CreateLoyaltyProgramRequest(ref CreateLoyaltyProgramRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_GetLoyaltyProgramRequest(ref GetLoyaltyProgramRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListLoyaltyProgramsRequest(ref ListLoyaltyProgramsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_UpdateLoyaltyProgramRequest(ref UpdateLoyaltyProgramRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_DeleteLoyaltyProgramRequest(ref DeleteLoyaltyProgramRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>
        /// Creates a new `LoyaltyProgram`.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override LoyaltyProgram CreateLoyaltyProgram(CreateLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateLoyaltyProgramRequest(ref request, ref callSettings);
            return _callCreateLoyaltyProgram.Sync(request, callSettings);
        }

        /// <summary>
        /// Creates a new `LoyaltyProgram`.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<LoyaltyProgram> CreateLoyaltyProgramAsync(CreateLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateLoyaltyProgramRequest(ref request, ref callSettings);
            return _callCreateLoyaltyProgram.Async(request, callSettings);
        }

        /// <summary>
        /// Retrieves a `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override LoyaltyProgram GetLoyaltyProgram(GetLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetLoyaltyProgramRequest(ref request, ref callSettings);
            return _callGetLoyaltyProgram.Sync(request, callSettings);
        }

        /// <summary>
        /// Retrieves a `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<LoyaltyProgram> GetLoyaltyProgramAsync(GetLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetLoyaltyProgramRequest(ref request, ref callSettings);
            return _callGetLoyaltyProgram.Async(request, callSettings);
        }

        /// <summary>
        /// Retrieves a list of `LoyaltyProgram` for the account.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="LoyaltyProgram"/> resources.</returns>
        public override gax::PagedEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> ListLoyaltyPrograms(ListLoyaltyProgramsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListLoyaltyProgramsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListLoyaltyProgramsRequest, ListLoyaltyProgramsResponse, LoyaltyProgram>(_callListLoyaltyPrograms, request, callSettings);
        }

        /// <summary>
        /// Retrieves a list of `LoyaltyProgram` for the account.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="LoyaltyProgram"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> ListLoyaltyProgramsAsync(ListLoyaltyProgramsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListLoyaltyProgramsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListLoyaltyProgramsRequest, ListLoyaltyProgramsResponse, LoyaltyProgram>(_callListLoyaltyPrograms, request, callSettings);
        }

        /// <summary>
        /// Updates the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override LoyaltyProgram UpdateLoyaltyProgram(UpdateLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_UpdateLoyaltyProgramRequest(ref request, ref callSettings);
            return _callUpdateLoyaltyProgram.Sync(request, callSettings);
        }

        /// <summary>
        /// Updates the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<LoyaltyProgram> UpdateLoyaltyProgramAsync(UpdateLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_UpdateLoyaltyProgramRequest(ref request, ref callSettings);
            return _callUpdateLoyaltyProgram.Async(request, callSettings);
        }

        /// <summary>
        /// Deletes the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override void DeleteLoyaltyProgram(DeleteLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_DeleteLoyaltyProgramRequest(ref request, ref callSettings);
            _callDeleteLoyaltyProgram.Sync(request, callSettings);
        }

        /// <summary>
        /// Deletes the `LoyaltyProgram` matching the requested name.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task DeleteLoyaltyProgramAsync(DeleteLoyaltyProgramRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_DeleteLoyaltyProgramRequest(ref request, ref callSettings);
            return _callDeleteLoyaltyProgram.Async(request, callSettings);
        }
    }

    public partial class ListLoyaltyProgramsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListLoyaltyProgramsResponse : gaxgrpc::IPageResponse<LoyaltyProgram>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<LoyaltyProgram> GetEnumerator() => LoyaltyPrograms.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
