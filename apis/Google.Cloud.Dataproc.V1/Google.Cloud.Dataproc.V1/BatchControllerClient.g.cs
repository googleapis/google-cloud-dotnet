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
using gciv = Google.Cloud.Iam.V1;
using grpccore = Grpc.Core;
using grpcinter = Grpc.Core.Interceptors;
using lro = Google.LongRunning;
using mel = Microsoft.Extensions.Logging;
using proto = Google.Protobuf;
using sc = System.Collections;
using scg = System.Collections.Generic;
using sco = System.Collections.ObjectModel;
using st = System.Threading;
using stt = System.Threading.Tasks;
using sys = System;
using wkt = Google.Protobuf.WellKnownTypes;

namespace Google.Cloud.Dataproc.V1
{
    /// <summary>Settings for <see cref="BatchControllerClient"/> instances.</summary>
    public sealed partial class BatchControllerSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="BatchControllerSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="BatchControllerSettings"/>.</returns>
        public static BatchControllerSettings GetDefault() => new BatchControllerSettings();

        /// <summary>Constructs a new <see cref="BatchControllerSettings"/> object with default settings.</summary>
        public BatchControllerSettings()
        {
        }

        private BatchControllerSettings(BatchControllerSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            CreateBatchSettings = existing.CreateBatchSettings;
            CreateBatchOperationsSettings = existing.CreateBatchOperationsSettings.Clone();
            GetBatchSettings = existing.GetBatchSettings;
            ListBatchesSettings = existing.ListBatchesSettings;
            DeleteBatchSettings = existing.DeleteBatchSettings;
            SearchSparkApplicationsSettings = existing.SearchSparkApplicationsSettings;
            AccessSparkApplicationSettings = existing.AccessSparkApplicationSettings;
            SearchSparkApplicationJobsSettings = existing.SearchSparkApplicationJobsSettings;
            AccessSparkApplicationJobSettings = existing.AccessSparkApplicationJobSettings;
            SearchSparkApplicationStagesSettings = existing.SearchSparkApplicationStagesSettings;
            SearchSparkApplicationStageAttemptsSettings = existing.SearchSparkApplicationStageAttemptsSettings;
            AccessSparkApplicationStageAttemptSettings = existing.AccessSparkApplicationStageAttemptSettings;
            SearchSparkApplicationStageAttemptTasksSettings = existing.SearchSparkApplicationStageAttemptTasksSettings;
            SearchSparkApplicationExecutorsSettings = existing.SearchSparkApplicationExecutorsSettings;
            SearchSparkApplicationExecutorStageSummarySettings = existing.SearchSparkApplicationExecutorStageSummarySettings;
            SearchSparkApplicationSqlQueriesSettings = existing.SearchSparkApplicationSqlQueriesSettings;
            AccessSparkApplicationSqlQuerySettings = existing.AccessSparkApplicationSqlQuerySettings;
            AccessSparkApplicationSqlSparkPlanGraphSettings = existing.AccessSparkApplicationSqlSparkPlanGraphSettings;
            AccessSparkApplicationStageRddOperationGraphSettings = existing.AccessSparkApplicationStageRddOperationGraphSettings;
            AccessSparkApplicationEnvironmentInfoSettings = existing.AccessSparkApplicationEnvironmentInfoSettings;
            SummarizeSparkApplicationJobsSettings = existing.SummarizeSparkApplicationJobsSettings;
            SummarizeSparkApplicationStagesSettings = existing.SummarizeSparkApplicationStagesSettings;
            SummarizeSparkApplicationStageAttemptTasksSettings = existing.SummarizeSparkApplicationStageAttemptTasksSettings;
            SummarizeSparkApplicationExecutorsSettings = existing.SummarizeSparkApplicationExecutorsSettings;
            SearchSparkApplicationNativeSqlQueriesSettings = existing.SearchSparkApplicationNativeSqlQueriesSettings;
            AccessSparkApplicationNativeSqlQuerySettings = existing.AccessSparkApplicationNativeSqlQuerySettings;
            AccessSparkApplicationNativeBuildInfoSettings = existing.AccessSparkApplicationNativeBuildInfoSettings;
            IAMPolicySettings = existing.IAMPolicySettings;
            OnCopy(existing);
        }

        partial void OnCopy(BatchControllerSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.CreateBatch</c> and <c>BatchControllerClient.CreateBatchAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings CreateBatchSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// Long Running Operation settings for calls to <c>BatchControllerClient.CreateBatch</c> and
        /// <c>BatchControllerClient.CreateBatchAsync</c>.
        /// </summary>
        /// <remarks>
        /// Uses default <see cref="gax::PollSettings"/> of:
        /// <list type="bullet">
        /// <item><description>Initial delay: 20 seconds.</description></item>
        /// <item><description>Delay multiplier: 1.5</description></item>
        /// <item><description>Maximum delay: 45 seconds.</description></item>
        /// <item><description>Total timeout: 24 hours.</description></item>
        /// </list>
        /// </remarks>
        public lro::OperationsSettings CreateBatchOperationsSettings { get; set; } = new lro::OperationsSettings
        {
            DefaultPollSettings = new gax::PollSettings(gax::Expiration.FromTimeout(sys::TimeSpan.FromHours(24)), sys::TimeSpan.FromSeconds(20), 1.5, sys::TimeSpan.FromSeconds(45)),
        };

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.GetBatch</c> and <c>BatchControllerClient.GetBatchAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings GetBatchSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.ListBatches</c> and <c>BatchControllerClient.ListBatchesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings ListBatchesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.DeleteBatch</c> and <c>BatchControllerClient.DeleteBatchAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings DeleteBatchSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SearchSparkApplications</c> and
        /// <c>BatchControllerClient.SearchSparkApplicationsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSparkApplicationsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.AccessSparkApplication</c> and <c>BatchControllerClient.AccessSparkApplicationAsync</c>
        /// .
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSparkApplicationSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SearchSparkApplicationJobs</c> and
        /// <c>BatchControllerClient.SearchSparkApplicationJobsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSparkApplicationJobsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.AccessSparkApplicationJob</c> and
        /// <c>BatchControllerClient.AccessSparkApplicationJobAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSparkApplicationJobSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SearchSparkApplicationStages</c> and
        /// <c>BatchControllerClient.SearchSparkApplicationStagesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSparkApplicationStagesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SearchSparkApplicationStageAttempts</c> and
        /// <c>BatchControllerClient.SearchSparkApplicationStageAttemptsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSparkApplicationStageAttemptsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.AccessSparkApplicationStageAttempt</c> and
        /// <c>BatchControllerClient.AccessSparkApplicationStageAttemptAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSparkApplicationStageAttemptSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SearchSparkApplicationStageAttemptTasks</c> and
        /// <c>BatchControllerClient.SearchSparkApplicationStageAttemptTasksAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSparkApplicationStageAttemptTasksSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SearchSparkApplicationExecutors</c> and
        /// <c>BatchControllerClient.SearchSparkApplicationExecutorsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSparkApplicationExecutorsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SearchSparkApplicationExecutorStageSummary</c> and
        /// <c>BatchControllerClient.SearchSparkApplicationExecutorStageSummaryAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSparkApplicationExecutorStageSummarySettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SearchSparkApplicationSqlQueries</c> and
        /// <c>BatchControllerClient.SearchSparkApplicationSqlQueriesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSparkApplicationSqlQueriesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.AccessSparkApplicationSqlQuery</c> and
        /// <c>BatchControllerClient.AccessSparkApplicationSqlQueryAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSparkApplicationSqlQuerySettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.AccessSparkApplicationSqlSparkPlanGraph</c> and
        /// <c>BatchControllerClient.AccessSparkApplicationSqlSparkPlanGraphAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSparkApplicationSqlSparkPlanGraphSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.AccessSparkApplicationStageRddOperationGraph</c> and
        /// <c>BatchControllerClient.AccessSparkApplicationStageRddOperationGraphAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSparkApplicationStageRddOperationGraphSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.AccessSparkApplicationEnvironmentInfo</c> and
        /// <c>BatchControllerClient.AccessSparkApplicationEnvironmentInfoAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSparkApplicationEnvironmentInfoSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SummarizeSparkApplicationJobs</c> and
        /// <c>BatchControllerClient.SummarizeSparkApplicationJobsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SummarizeSparkApplicationJobsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SummarizeSparkApplicationStages</c> and
        /// <c>BatchControllerClient.SummarizeSparkApplicationStagesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SummarizeSparkApplicationStagesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SummarizeSparkApplicationStageAttemptTasks</c> and
        /// <c>BatchControllerClient.SummarizeSparkApplicationStageAttemptTasksAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SummarizeSparkApplicationStageAttemptTasksSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SummarizeSparkApplicationExecutors</c> and
        /// <c>BatchControllerClient.SummarizeSparkApplicationExecutorsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SummarizeSparkApplicationExecutorsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.SearchSparkApplicationNativeSqlQueries</c> and
        /// <c>BatchControllerClient.SearchSparkApplicationNativeSqlQueriesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSparkApplicationNativeSqlQueriesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.AccessSparkApplicationNativeSqlQuery</c> and
        /// <c>BatchControllerClient.AccessSparkApplicationNativeSqlQueryAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSparkApplicationNativeSqlQuerySettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>BatchControllerClient.AccessSparkApplicationNativeBuildInfo</c> and
        /// <c>BatchControllerClient.AccessSparkApplicationNativeBuildInfoAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSparkApplicationNativeBuildInfoSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// The settings to use for the <see cref="gciv::IAMPolicyClient"/> associated with the client.
        /// </summary>
        public gciv::IAMPolicySettings IAMPolicySettings { get; set; } = gciv::IAMPolicySettings.GetDefault();

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="BatchControllerSettings"/> object.</returns>
        public BatchControllerSettings Clone() => new BatchControllerSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="BatchControllerClient"/> to provide simple configuration of credentials, endpoint
    /// etc.
    /// </summary>
    public sealed partial class BatchControllerClientBuilder : gaxgrpc::ClientBuilderBase<BatchControllerClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public BatchControllerSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public BatchControllerClientBuilder() : base(BatchControllerClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref BatchControllerClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<BatchControllerClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override BatchControllerClient Build()
        {
            BatchControllerClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<BatchControllerClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<BatchControllerClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private BatchControllerClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return BatchControllerClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<BatchControllerClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return BatchControllerClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => BatchControllerClient.ChannelPool;
    }

    /// <summary>BatchController client wrapper, for convenient use.</summary>
    /// <remarks>
    /// The BatchController provides methods to manage batch workloads.
    /// </remarks>
    public abstract partial class BatchControllerClient
    {
        /// <summary>
        /// The default endpoint for the BatchController service, which is a host of "dataproc.googleapis.com" and a
        /// port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "dataproc.googleapis.com:443";

        /// <summary>The default BatchController scopes.</summary>
        /// <remarks>
        /// The default BatchController scopes are:
        /// <list type="bullet">
        /// <item><description>https://www.googleapis.com/auth/cloud-platform</description></item>
        /// <item><description>https://www.googleapis.com/auth/dataproc</description></item>
        /// <item><description>https://www.googleapis.com/auth/dataproc.read-only</description></item>
        /// </list>
        /// </remarks>
        public static scg::IReadOnlyList<string> DefaultScopes { get; } = new sco::ReadOnlyCollection<string>(new string[]
        {
            "https://www.googleapis.com/auth/cloud-platform",
            "https://www.googleapis.com/auth/dataproc",
            "https://www.googleapis.com/auth/dataproc.read-only",
        });

        /// <summary>The service metadata associated with this client type.</summary>
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(BatchController.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Grpc | gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="BatchControllerClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="BatchControllerClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="BatchControllerClient"/>.</returns>
        public static stt::Task<BatchControllerClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new BatchControllerClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="BatchControllerClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="BatchControllerClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="BatchControllerClient"/>.</returns>
        public static BatchControllerClient Create() => new BatchControllerClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="BatchControllerClient"/> which uses the specified call invoker for remote operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="BatchControllerSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="BatchControllerClient"/>.</returns>
        internal static BatchControllerClient Create(grpccore::CallInvoker callInvoker, BatchControllerSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            BatchController.BatchControllerClient grpcClient = new BatchController.BatchControllerClient(callInvoker);
            return new BatchControllerClientImpl(grpcClient, settings, logger);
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

        /// <summary>The underlying gRPC BatchController client</summary>
        public virtual BatchController.BatchControllerClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>The <see cref="gciv::IAMPolicyClient"/> associated with this client.</summary>
        public virtual gciv::IAMPolicyClient IAMPolicyClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Creates a batch workload that executes asynchronously.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Batch, BatchOperationMetadata> CreateBatch(CreateBatchRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates a batch workload that executes asynchronously.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Batch, BatchOperationMetadata>> CreateBatchAsync(CreateBatchRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Creates a batch workload that executes asynchronously.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Batch, BatchOperationMetadata>> CreateBatchAsync(CreateBatchRequest request, st::CancellationToken cancellationToken) =>
            CreateBatchAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>The long-running operations client for <c>CreateBatch</c>.</summary>
        public virtual lro::OperationsClient CreateBatchOperationsClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Poll an operation once, using an <c>operationName</c> from a previous invocation of <c>CreateBatch</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The result of polling the operation.</returns>
        public virtual lro::Operation<Batch, BatchOperationMetadata> PollOnceCreateBatch(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<Batch, BatchOperationMetadata>.PollOnceFromName(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), CreateBatchOperationsClient, callSettings);

        /// <summary>
        /// Asynchronously poll an operation once, using an <c>operationName</c> from a previous invocation of
        /// <c>CreateBatch</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A task representing the result of polling the operation.</returns>
        public virtual stt::Task<lro::Operation<Batch, BatchOperationMetadata>> PollOnceCreateBatchAsync(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<Batch, BatchOperationMetadata>.PollOnceFromNameAsync(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), CreateBatchOperationsClient, callSettings);

        /// <summary>
        /// Creates a batch workload that executes asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this batch will be created.
        /// </param>
        /// <param name="batch">
        /// Required. The batch to create.
        /// </param>
        /// <param name="batchId">
        /// Optional. The ID to use for the batch, which will become the final
        /// component of the batch's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters are `/[a-z][0-9]-/`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Batch, BatchOperationMetadata> CreateBatch(string parent, Batch batch, string batchId, gaxgrpc::CallSettings callSettings = null) =>
            CreateBatch(new CreateBatchRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Batch = gax::GaxPreconditions.CheckNotNull(batch, nameof(batch)),
                BatchId = batchId ?? "",
            }, callSettings);

        /// <summary>
        /// Creates a batch workload that executes asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this batch will be created.
        /// </param>
        /// <param name="batch">
        /// Required. The batch to create.
        /// </param>
        /// <param name="batchId">
        /// Optional. The ID to use for the batch, which will become the final
        /// component of the batch's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters are `/[a-z][0-9]-/`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Batch, BatchOperationMetadata>> CreateBatchAsync(string parent, Batch batch, string batchId, gaxgrpc::CallSettings callSettings = null) =>
            CreateBatchAsync(new CreateBatchRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Batch = gax::GaxPreconditions.CheckNotNull(batch, nameof(batch)),
                BatchId = batchId ?? "",
            }, callSettings);

        /// <summary>
        /// Creates a batch workload that executes asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this batch will be created.
        /// </param>
        /// <param name="batch">
        /// Required. The batch to create.
        /// </param>
        /// <param name="batchId">
        /// Optional. The ID to use for the batch, which will become the final
        /// component of the batch's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters are `/[a-z][0-9]-/`.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Batch, BatchOperationMetadata>> CreateBatchAsync(string parent, Batch batch, string batchId, st::CancellationToken cancellationToken) =>
            CreateBatchAsync(parent, batch, batchId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Creates a batch workload that executes asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this batch will be created.
        /// </param>
        /// <param name="batch">
        /// Required. The batch to create.
        /// </param>
        /// <param name="batchId">
        /// Optional. The ID to use for the batch, which will become the final
        /// component of the batch's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters are `/[a-z][0-9]-/`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Batch, BatchOperationMetadata> CreateBatch(gagr::LocationName parent, Batch batch, string batchId, gaxgrpc::CallSettings callSettings = null) =>
            CreateBatch(new CreateBatchRequest
            {
                ParentAsLocationName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Batch = gax::GaxPreconditions.CheckNotNull(batch, nameof(batch)),
                BatchId = batchId ?? "",
            }, callSettings);

        /// <summary>
        /// Creates a batch workload that executes asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this batch will be created.
        /// </param>
        /// <param name="batch">
        /// Required. The batch to create.
        /// </param>
        /// <param name="batchId">
        /// Optional. The ID to use for the batch, which will become the final
        /// component of the batch's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters are `/[a-z][0-9]-/`.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Batch, BatchOperationMetadata>> CreateBatchAsync(gagr::LocationName parent, Batch batch, string batchId, gaxgrpc::CallSettings callSettings = null) =>
            CreateBatchAsync(new CreateBatchRequest
            {
                ParentAsLocationName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Batch = gax::GaxPreconditions.CheckNotNull(batch, nameof(batch)),
                BatchId = batchId ?? "",
            }, callSettings);

        /// <summary>
        /// Creates a batch workload that executes asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this batch will be created.
        /// </param>
        /// <param name="batch">
        /// Required. The batch to create.
        /// </param>
        /// <param name="batchId">
        /// Optional. The ID to use for the batch, which will become the final
        /// component of the batch's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters are `/[a-z][0-9]-/`.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Batch, BatchOperationMetadata>> CreateBatchAsync(gagr::LocationName parent, Batch batch, string batchId, st::CancellationToken cancellationToken) =>
            CreateBatchAsync(parent, batch, batchId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets the batch workload resource representation.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Batch GetBatch(GetBatchRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets the batch workload resource representation.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Batch> GetBatchAsync(GetBatchRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets the batch workload resource representation.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Batch> GetBatchAsync(GetBatchRequest request, st::CancellationToken cancellationToken) =>
            GetBatchAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets the batch workload resource representation.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Batch GetBatch(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetBatch(new GetBatchRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the batch workload resource representation.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Batch> GetBatchAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetBatchAsync(new GetBatchRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the batch workload resource representation.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Batch> GetBatchAsync(string name, st::CancellationToken cancellationToken) =>
            GetBatchAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets the batch workload resource representation.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Batch GetBatch(BatchName name, gaxgrpc::CallSettings callSettings = null) =>
            GetBatch(new GetBatchRequest
            {
                BatchName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the batch workload resource representation.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Batch> GetBatchAsync(BatchName name, gaxgrpc::CallSettings callSettings = null) =>
            GetBatchAsync(new GetBatchRequest
            {
                BatchName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the batch workload resource representation.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Batch> GetBatchAsync(BatchName name, st::CancellationToken cancellationToken) =>
            GetBatchAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Lists batch workloads.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="Batch"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListBatchesResponse, Batch> ListBatches(ListBatchesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists batch workloads.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="Batch"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListBatchesResponse, Batch> ListBatchesAsync(ListBatchesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists batch workloads.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of batches.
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
        /// <returns>A pageable sequence of <see cref="Batch"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListBatchesResponse, Batch> ListBatches(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListBatchesRequest request = new ListBatchesRequest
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
            return ListBatches(request, callSettings);
        }

        /// <summary>
        /// Lists batch workloads.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of batches.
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
        /// <returns>A pageable asynchronous sequence of <see cref="Batch"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListBatchesResponse, Batch> ListBatchesAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListBatchesRequest request = new ListBatchesRequest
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
            return ListBatchesAsync(request, callSettings);
        }

        /// <summary>
        /// Lists batch workloads.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of batches.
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
        /// <returns>A pageable sequence of <see cref="Batch"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListBatchesResponse, Batch> ListBatches(gagr::LocationName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListBatchesRequest request = new ListBatchesRequest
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
            return ListBatches(request, callSettings);
        }

        /// <summary>
        /// Lists batch workloads.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of batches.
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
        /// <returns>A pageable asynchronous sequence of <see cref="Batch"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListBatchesResponse, Batch> ListBatchesAsync(gagr::LocationName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListBatchesRequest request = new ListBatchesRequest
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
            return ListBatchesAsync(request, callSettings);
        }

        /// <summary>
        /// Deletes the batch workload resource. If the batch is not in a
        /// `CANCELLED`, `SUCCEEDED` or `FAILED`
        /// [`State`][google.cloud.dataproc.v1.Batch.State], the delete operation fails
        /// and the response returns `FAILED_PRECONDITION`.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual void DeleteBatch(DeleteBatchRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deletes the batch workload resource. If the batch is not in a
        /// `CANCELLED`, `SUCCEEDED` or `FAILED`
        /// [`State`][google.cloud.dataproc.v1.Batch.State], the delete operation fails
        /// and the response returns `FAILED_PRECONDITION`.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteBatchAsync(DeleteBatchRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deletes the batch workload resource. If the batch is not in a
        /// `CANCELLED`, `SUCCEEDED` or `FAILED`
        /// [`State`][google.cloud.dataproc.v1.Batch.State], the delete operation fails
        /// and the response returns `FAILED_PRECONDITION`.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteBatchAsync(DeleteBatchRequest request, st::CancellationToken cancellationToken) =>
            DeleteBatchAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deletes the batch workload resource. If the batch is not in a
        /// `CANCELLED`, `SUCCEEDED` or `FAILED`
        /// [`State`][google.cloud.dataproc.v1.Batch.State], the delete operation fails
        /// and the response returns `FAILED_PRECONDITION`.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual void DeleteBatch(string name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteBatch(new DeleteBatchRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the batch workload resource. If the batch is not in a
        /// `CANCELLED`, `SUCCEEDED` or `FAILED`
        /// [`State`][google.cloud.dataproc.v1.Batch.State], the delete operation fails
        /// and the response returns `FAILED_PRECONDITION`.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteBatchAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteBatchAsync(new DeleteBatchRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the batch workload resource. If the batch is not in a
        /// `CANCELLED`, `SUCCEEDED` or `FAILED`
        /// [`State`][google.cloud.dataproc.v1.Batch.State], the delete operation fails
        /// and the response returns `FAILED_PRECONDITION`.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteBatchAsync(string name, st::CancellationToken cancellationToken) =>
            DeleteBatchAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deletes the batch workload resource. If the batch is not in a
        /// `CANCELLED`, `SUCCEEDED` or `FAILED`
        /// [`State`][google.cloud.dataproc.v1.Batch.State], the delete operation fails
        /// and the response returns `FAILED_PRECONDITION`.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual void DeleteBatch(BatchName name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteBatch(new DeleteBatchRequest
            {
                BatchName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the batch workload resource. If the batch is not in a
        /// `CANCELLED`, `SUCCEEDED` or `FAILED`
        /// [`State`][google.cloud.dataproc.v1.Batch.State], the delete operation fails
        /// and the response returns `FAILED_PRECONDITION`.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteBatchAsync(BatchName name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteBatchAsync(new DeleteBatchRequest
            {
                BatchName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the batch workload resource. If the batch is not in a
        /// `CANCELLED`, `SUCCEEDED` or `FAILED`
        /// [`State`][google.cloud.dataproc.v1.Batch.State], the delete operation fails
        /// and the response returns `FAILED_PRECONDITION`.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task DeleteBatchAsync(BatchName name, st::CancellationToken cancellationToken) =>
            DeleteBatchAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a batch
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SparkApplication"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationsResponse, SparkApplication> SearchSparkApplications(SearchSparkApplicationsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a batch
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SparkApplication"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationsResponse, SparkApplication> SearchSparkApplicationsAsync(SearchSparkApplicationsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a batch
        /// </summary>
        /// <param name="parent">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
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
        /// <returns>A pageable sequence of <see cref="SparkApplication"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationsResponse, SparkApplication> SearchSparkApplications(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationsRequest request = new SearchSparkApplicationsRequest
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
            return SearchSparkApplications(request, callSettings);
        }

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a batch
        /// </summary>
        /// <param name="parent">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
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
        /// <returns>A pageable asynchronous sequence of <see cref="SparkApplication"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationsResponse, SparkApplication> SearchSparkApplicationsAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationsRequest request = new SearchSparkApplicationsRequest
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
            return SearchSparkApplicationsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a batch
        /// </summary>
        /// <param name="parent">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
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
        /// <returns>A pageable sequence of <see cref="SparkApplication"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationsResponse, SparkApplication> SearchSparkApplications(BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationsRequest request = new SearchSparkApplicationsRequest
            {
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplications(request, callSettings);
        }

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a batch
        /// </summary>
        /// <param name="parent">
        /// Required. The fully qualified name of the batch to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID"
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
        /// <returns>A pageable asynchronous sequence of <see cref="SparkApplication"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationsResponse, SparkApplication> SearchSparkApplicationsAsync(BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationsRequest request = new SearchSparkApplicationsRequest
            {
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationResponse AccessSparkApplication(AccessSparkApplicationRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationResponse> AccessSparkApplicationAsync(AccessSparkApplicationRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationResponse> AccessSparkApplicationAsync(AccessSparkApplicationRequest request, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationResponse AccessSparkApplication(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplication(new AccessSparkApplicationRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationResponse> AccessSparkApplicationAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationAsync(new AccessSparkApplicationRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationResponse> AccessSparkApplicationAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationResponse AccessSparkApplication(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplication(new AccessSparkApplicationRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationResponse> AccessSparkApplicationAsync(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationAsync(new AccessSparkApplicationRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationResponse> AccessSparkApplicationAsync(SparkApplicationName name, BatchName parent, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="JobData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationJobsResponse, JobData> SearchSparkApplicationJobs(SearchSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="JobData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationJobsResponse, JobData> SearchSparkApplicationJobsAsync(SearchSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable sequence of <see cref="JobData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationJobsResponse, JobData> SearchSparkApplicationJobs(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationJobsRequest request = new SearchSparkApplicationJobsRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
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
            return SearchSparkApplicationJobs(request, callSettings);
        }

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable asynchronous sequence of <see cref="JobData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationJobsResponse, JobData> SearchSparkApplicationJobsAsync(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationJobsRequest request = new SearchSparkApplicationJobsRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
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
            return SearchSparkApplicationJobsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable sequence of <see cref="JobData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationJobsResponse, JobData> SearchSparkApplicationJobs(SparkApplicationName name, BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationJobsRequest request = new SearchSparkApplicationJobsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationJobs(request, callSettings);
        }

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable asynchronous sequence of <see cref="JobData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationJobsResponse, JobData> SearchSparkApplicationJobsAsync(SparkApplicationName name, BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationJobsRequest request = new SearchSparkApplicationJobsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationJobsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationJobResponse AccessSparkApplicationJob(AccessSparkApplicationJobRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationJobResponse> AccessSparkApplicationJobAsync(AccessSparkApplicationJobRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationJobResponse> AccessSparkApplicationJobAsync(AccessSparkApplicationJobRequest request, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationJobAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationJobResponse AccessSparkApplicationJob(string name, string parent, long jobId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationJob(new AccessSparkApplicationJobRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                JobId = jobId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationJobResponse> AccessSparkApplicationJobAsync(string name, string parent, long jobId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationJobAsync(new AccessSparkApplicationJobRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                JobId = jobId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationJobResponse> AccessSparkApplicationJobAsync(string name, string parent, long jobId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationJobAsync(name, parent, jobId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationJobResponse AccessSparkApplicationJob(SparkApplicationName name, BatchName parent, long jobId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationJob(new AccessSparkApplicationJobRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                JobId = jobId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationJobResponse> AccessSparkApplicationJobAsync(SparkApplicationName name, BatchName parent, long jobId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationJobAsync(new AccessSparkApplicationJobRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                JobId = jobId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationJobResponse> AccessSparkApplicationJobAsync(SparkApplicationName name, BatchName parent, long jobId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationJobAsync(name, parent, jobId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationStagesResponse, StageData> SearchSparkApplicationStages(SearchSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationStagesResponse, StageData> SearchSparkApplicationStagesAsync(SearchSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationStagesResponse, StageData> SearchSparkApplicationStages(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStagesRequest request = new SearchSparkApplicationStagesRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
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
            return SearchSparkApplicationStages(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationStagesResponse, StageData> SearchSparkApplicationStagesAsync(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStagesRequest request = new SearchSparkApplicationStagesRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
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
            return SearchSparkApplicationStagesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationStagesResponse, StageData> SearchSparkApplicationStages(SparkApplicationName name, BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStagesRequest request = new SearchSparkApplicationStagesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationStages(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationStagesResponse, StageData> SearchSparkApplicationStagesAsync(SparkApplicationName name, BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStagesRequest request = new SearchSparkApplicationStagesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationStagesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> SearchSparkApplicationStageAttempts(SearchSparkApplicationStageAttemptsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> SearchSparkApplicationStageAttemptsAsync(SearchSparkApplicationStageAttemptsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID for which attempts are to be fetched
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
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> SearchSparkApplicationStageAttempts(string name, string parent, long stageId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStageAttemptsRequest request = new SearchSparkApplicationStageAttemptsRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationStageAttempts(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID for which attempts are to be fetched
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
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> SearchSparkApplicationStageAttemptsAsync(string name, string parent, long stageId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStageAttemptsRequest request = new SearchSparkApplicationStageAttemptsRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationStageAttemptsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID for which attempts are to be fetched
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
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> SearchSparkApplicationStageAttempts(SparkApplicationName name, BatchName parent, long stageId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStageAttemptsRequest request = new SearchSparkApplicationStageAttemptsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationStageAttempts(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID for which attempts are to be fetched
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
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> SearchSparkApplicationStageAttemptsAsync(SparkApplicationName name, BatchName parent, long stageId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStageAttemptsRequest request = new SearchSparkApplicationStageAttemptsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationStageAttemptsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationStageAttemptResponse AccessSparkApplicationStageAttempt(AccessSparkApplicationStageAttemptRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageAttemptResponse> AccessSparkApplicationStageAttemptAsync(AccessSparkApplicationStageAttemptRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageAttemptResponse> AccessSparkApplicationStageAttemptAsync(AccessSparkApplicationStageAttemptRequest request, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationStageAttemptAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationStageAttemptResponse AccessSparkApplicationStageAttempt(string name, string parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationStageAttempt(new AccessSparkApplicationStageAttemptRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageAttemptResponse> AccessSparkApplicationStageAttemptAsync(string name, string parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationStageAttemptAsync(new AccessSparkApplicationStageAttemptRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageAttemptResponse> AccessSparkApplicationStageAttemptAsync(string name, string parent, long stageId, int stageAttemptId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationStageAttemptAsync(name, parent, stageId, stageAttemptId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationStageAttemptResponse AccessSparkApplicationStageAttempt(SparkApplicationName name, BatchName parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationStageAttempt(new AccessSparkApplicationStageAttemptRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageAttemptResponse> AccessSparkApplicationStageAttemptAsync(SparkApplicationName name, BatchName parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationStageAttemptAsync(new AccessSparkApplicationStageAttemptRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageAttemptResponse> AccessSparkApplicationStageAttemptAsync(SparkApplicationName name, BatchName parent, long stageId, int stageAttemptId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationStageAttemptAsync(name, parent, stageId, stageAttemptId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="TaskData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> SearchSparkApplicationStageAttemptTasks(SearchSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="TaskData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> SearchSparkApplicationStageAttemptTasksAsync(SearchSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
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
        /// <returns>A pageable sequence of <see cref="TaskData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> SearchSparkApplicationStageAttemptTasks(string name, string parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStageAttemptTasksRequest request = new SearchSparkApplicationStageAttemptTasksRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationStageAttemptTasks(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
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
        /// <returns>A pageable asynchronous sequence of <see cref="TaskData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> SearchSparkApplicationStageAttemptTasksAsync(string name, string parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStageAttemptTasksRequest request = new SearchSparkApplicationStageAttemptTasksRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationStageAttemptTasksAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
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
        /// <returns>A pageable sequence of <see cref="TaskData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> SearchSparkApplicationStageAttemptTasks(SparkApplicationName name, BatchName parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStageAttemptTasksRequest request = new SearchSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationStageAttemptTasks(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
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
        /// <returns>A pageable asynchronous sequence of <see cref="TaskData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> SearchSparkApplicationStageAttemptTasksAsync(SparkApplicationName name, BatchName parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationStageAttemptTasksRequest request = new SearchSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationStageAttemptTasksAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> SearchSparkApplicationExecutors(SearchSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> SearchSparkApplicationExecutorsAsync(SearchSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> SearchSparkApplicationExecutors(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationExecutorsRequest request = new SearchSparkApplicationExecutorsRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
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
            return SearchSparkApplicationExecutors(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> SearchSparkApplicationExecutorsAsync(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationExecutorsRequest request = new SearchSparkApplicationExecutorsRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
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
            return SearchSparkApplicationExecutorsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> SearchSparkApplicationExecutors(SparkApplicationName name, BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationExecutorsRequest request = new SearchSparkApplicationExecutorsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationExecutors(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> SearchSparkApplicationExecutorsAsync(SparkApplicationName name, BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationExecutorsRequest request = new SearchSparkApplicationExecutorsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationExecutorsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSparkApplicationExecutorStageSummary(SearchSparkApplicationExecutorStageSummaryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSparkApplicationExecutorStageSummaryAsync(SearchSparkApplicationExecutorStageSummaryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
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
        /// <returns>A pageable sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSparkApplicationExecutorStageSummary(string name, string parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationExecutorStageSummaryRequest request = new SearchSparkApplicationExecutorStageSummaryRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationExecutorStageSummary(request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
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
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSparkApplicationExecutorStageSummaryAsync(string name, string parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationExecutorStageSummaryRequest request = new SearchSparkApplicationExecutorStageSummaryRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationExecutorStageSummaryAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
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
        /// <returns>A pageable sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSparkApplicationExecutorStageSummary(SparkApplicationName name, BatchName parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationExecutorStageSummaryRequest request = new SearchSparkApplicationExecutorStageSummaryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationExecutorStageSummary(request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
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
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSparkApplicationExecutorStageSummaryAsync(SparkApplicationName name, BatchName parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationExecutorStageSummaryRequest request = new SearchSparkApplicationExecutorStageSummaryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationExecutorStageSummaryAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSparkApplicationSqlQueries(SearchSparkApplicationSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSparkApplicationSqlQueriesAsync(SearchSparkApplicationSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSparkApplicationSqlQueries(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationSqlQueriesRequest request = new SearchSparkApplicationSqlQueriesRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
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
            return SearchSparkApplicationSqlQueries(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable asynchronous sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSparkApplicationSqlQueriesAsync(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationSqlQueriesRequest request = new SearchSparkApplicationSqlQueriesRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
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
            return SearchSparkApplicationSqlQueriesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSparkApplicationSqlQueries(SparkApplicationName name, BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationSqlQueriesRequest request = new SearchSparkApplicationSqlQueriesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationSqlQueries(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable asynchronous sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSparkApplicationSqlQueriesAsync(SparkApplicationName name, BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationSqlQueriesRequest request = new SearchSparkApplicationSqlQueriesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationSqlQueriesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationSqlQueryResponse AccessSparkApplicationSqlQuery(AccessSparkApplicationSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlQueryResponse> AccessSparkApplicationSqlQueryAsync(AccessSparkApplicationSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlQueryResponse> AccessSparkApplicationSqlQueryAsync(AccessSparkApplicationSqlQueryRequest request, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationSqlQueryAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationSqlQueryResponse AccessSparkApplicationSqlQuery(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationSqlQuery(new AccessSparkApplicationSqlQueryRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlQueryResponse> AccessSparkApplicationSqlQueryAsync(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationSqlQueryAsync(new AccessSparkApplicationSqlQueryRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlQueryResponse> AccessSparkApplicationSqlQueryAsync(string name, string parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationSqlQueryAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationSqlQueryResponse AccessSparkApplicationSqlQuery(SparkApplicationName name, BatchName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationSqlQuery(new AccessSparkApplicationSqlQueryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlQueryResponse> AccessSparkApplicationSqlQueryAsync(SparkApplicationName name, BatchName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationSqlQueryAsync(new AccessSparkApplicationSqlQueryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlQueryResponse> AccessSparkApplicationSqlQueryAsync(SparkApplicationName name, BatchName parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationSqlQueryAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationSqlSparkPlanGraphResponse AccessSparkApplicationSqlSparkPlanGraph(AccessSparkApplicationSqlSparkPlanGraphRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlSparkPlanGraphResponse> AccessSparkApplicationSqlSparkPlanGraphAsync(AccessSparkApplicationSqlSparkPlanGraphRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlSparkPlanGraphResponse> AccessSparkApplicationSqlSparkPlanGraphAsync(AccessSparkApplicationSqlSparkPlanGraphRequest request, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationSqlSparkPlanGraphAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationSqlSparkPlanGraphResponse AccessSparkApplicationSqlSparkPlanGraph(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationSqlSparkPlanGraph(new AccessSparkApplicationSqlSparkPlanGraphRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlSparkPlanGraphResponse> AccessSparkApplicationSqlSparkPlanGraphAsync(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationSqlSparkPlanGraphAsync(new AccessSparkApplicationSqlSparkPlanGraphRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlSparkPlanGraphResponse> AccessSparkApplicationSqlSparkPlanGraphAsync(string name, string parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationSqlSparkPlanGraphAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationSqlSparkPlanGraphResponse AccessSparkApplicationSqlSparkPlanGraph(SparkApplicationName name, BatchName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationSqlSparkPlanGraph(new AccessSparkApplicationSqlSparkPlanGraphRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlSparkPlanGraphResponse> AccessSparkApplicationSqlSparkPlanGraphAsync(SparkApplicationName name, BatchName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationSqlSparkPlanGraphAsync(new AccessSparkApplicationSqlSparkPlanGraphRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationSqlSparkPlanGraphResponse> AccessSparkApplicationSqlSparkPlanGraphAsync(SparkApplicationName name, BatchName parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationSqlSparkPlanGraphAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationStageRddOperationGraphResponse AccessSparkApplicationStageRddOperationGraph(AccessSparkApplicationStageRddOperationGraphRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageRddOperationGraphResponse> AccessSparkApplicationStageRddOperationGraphAsync(AccessSparkApplicationStageRddOperationGraphRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageRddOperationGraphResponse> AccessSparkApplicationStageRddOperationGraphAsync(AccessSparkApplicationStageRddOperationGraphRequest request, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationStageRddOperationGraphAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationStageRddOperationGraphResponse AccessSparkApplicationStageRddOperationGraph(string name, string parent, long stageId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationStageRddOperationGraph(new AccessSparkApplicationStageRddOperationGraphRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
            }, callSettings);

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageRddOperationGraphResponse> AccessSparkApplicationStageRddOperationGraphAsync(string name, string parent, long stageId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationStageRddOperationGraphAsync(new AccessSparkApplicationStageRddOperationGraphRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
            }, callSettings);

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageRddOperationGraphResponse> AccessSparkApplicationStageRddOperationGraphAsync(string name, string parent, long stageId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationStageRddOperationGraphAsync(name, parent, stageId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationStageRddOperationGraphResponse AccessSparkApplicationStageRddOperationGraph(SparkApplicationName name, BatchName parent, long stageId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationStageRddOperationGraph(new AccessSparkApplicationStageRddOperationGraphRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
            }, callSettings);

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageRddOperationGraphResponse> AccessSparkApplicationStageRddOperationGraphAsync(SparkApplicationName name, BatchName parent, long stageId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationStageRddOperationGraphAsync(new AccessSparkApplicationStageRddOperationGraphRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
            }, callSettings);

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationStageRddOperationGraphResponse> AccessSparkApplicationStageRddOperationGraphAsync(SparkApplicationName name, BatchName parent, long stageId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationStageRddOperationGraphAsync(name, parent, stageId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationEnvironmentInfoResponse AccessSparkApplicationEnvironmentInfo(AccessSparkApplicationEnvironmentInfoRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationEnvironmentInfoResponse> AccessSparkApplicationEnvironmentInfoAsync(AccessSparkApplicationEnvironmentInfoRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationEnvironmentInfoResponse> AccessSparkApplicationEnvironmentInfoAsync(AccessSparkApplicationEnvironmentInfoRequest request, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationEnvironmentInfoAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationEnvironmentInfoResponse AccessSparkApplicationEnvironmentInfo(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationEnvironmentInfo(new AccessSparkApplicationEnvironmentInfoRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationEnvironmentInfoResponse> AccessSparkApplicationEnvironmentInfoAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationEnvironmentInfoAsync(new AccessSparkApplicationEnvironmentInfoRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationEnvironmentInfoResponse> AccessSparkApplicationEnvironmentInfoAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationEnvironmentInfoAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationEnvironmentInfoResponse AccessSparkApplicationEnvironmentInfo(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationEnvironmentInfo(new AccessSparkApplicationEnvironmentInfoRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationEnvironmentInfoResponse> AccessSparkApplicationEnvironmentInfoAsync(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationEnvironmentInfoAsync(new AccessSparkApplicationEnvironmentInfoRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationEnvironmentInfoResponse> AccessSparkApplicationEnvironmentInfoAsync(SparkApplicationName name, BatchName parent, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationEnvironmentInfoAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationJobsResponse SummarizeSparkApplicationJobs(SummarizeSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationJobsResponse> SummarizeSparkApplicationJobsAsync(SummarizeSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationJobsResponse> SummarizeSparkApplicationJobsAsync(SummarizeSparkApplicationJobsRequest request, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationJobsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationJobsResponse SummarizeSparkApplicationJobs(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationJobs(new SummarizeSparkApplicationJobsRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationJobsResponse> SummarizeSparkApplicationJobsAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationJobsAsync(new SummarizeSparkApplicationJobsRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationJobsResponse> SummarizeSparkApplicationJobsAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationJobsAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationJobsResponse SummarizeSparkApplicationJobs(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationJobs(new SummarizeSparkApplicationJobsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationJobsResponse> SummarizeSparkApplicationJobsAsync(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationJobsAsync(new SummarizeSparkApplicationJobsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationJobsResponse> SummarizeSparkApplicationJobsAsync(SparkApplicationName name, BatchName parent, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationJobsAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationStagesResponse SummarizeSparkApplicationStages(SummarizeSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStagesResponse> SummarizeSparkApplicationStagesAsync(SummarizeSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStagesResponse> SummarizeSparkApplicationStagesAsync(SummarizeSparkApplicationStagesRequest request, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationStagesAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationStagesResponse SummarizeSparkApplicationStages(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationStages(new SummarizeSparkApplicationStagesRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStagesResponse> SummarizeSparkApplicationStagesAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationStagesAsync(new SummarizeSparkApplicationStagesRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStagesResponse> SummarizeSparkApplicationStagesAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationStagesAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationStagesResponse SummarizeSparkApplicationStages(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationStages(new SummarizeSparkApplicationStagesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStagesResponse> SummarizeSparkApplicationStagesAsync(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationStagesAsync(new SummarizeSparkApplicationStagesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStagesResponse> SummarizeSparkApplicationStagesAsync(SparkApplicationName name, BatchName parent, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationStagesAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationStageAttemptTasksResponse SummarizeSparkApplicationStageAttemptTasks(SummarizeSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStageAttemptTasksResponse> SummarizeSparkApplicationStageAttemptTasksAsync(SummarizeSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStageAttemptTasksResponse> SummarizeSparkApplicationStageAttemptTasksAsync(SummarizeSparkApplicationStageAttemptTasksRequest request, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationStageAttemptTasksAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationStageAttemptTasksResponse SummarizeSparkApplicationStageAttemptTasks(string name, string parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationStageAttemptTasks(new SummarizeSparkApplicationStageAttemptTasksRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStageAttemptTasksResponse> SummarizeSparkApplicationStageAttemptTasksAsync(string name, string parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationStageAttemptTasksAsync(new SummarizeSparkApplicationStageAttemptTasksRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStageAttemptTasksResponse> SummarizeSparkApplicationStageAttemptTasksAsync(string name, string parent, long stageId, int stageAttemptId, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationStageAttemptTasksResponse SummarizeSparkApplicationStageAttemptTasks(SparkApplicationName name, BatchName parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationStageAttemptTasks(new SummarizeSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStageAttemptTasksResponse> SummarizeSparkApplicationStageAttemptTasksAsync(SparkApplicationName name, BatchName parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationStageAttemptTasksAsync(new SummarizeSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationStageAttemptTasksResponse> SummarizeSparkApplicationStageAttemptTasksAsync(SparkApplicationName name, BatchName parent, long stageId, int stageAttemptId, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationExecutorsResponse SummarizeSparkApplicationExecutors(SummarizeSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationExecutorsResponse> SummarizeSparkApplicationExecutorsAsync(SummarizeSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationExecutorsResponse> SummarizeSparkApplicationExecutorsAsync(SummarizeSparkApplicationExecutorsRequest request, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationExecutorsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationExecutorsResponse SummarizeSparkApplicationExecutors(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationExecutors(new SummarizeSparkApplicationExecutorsRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationExecutorsResponse> SummarizeSparkApplicationExecutorsAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationExecutorsAsync(new SummarizeSparkApplicationExecutorsRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationExecutorsResponse> SummarizeSparkApplicationExecutorsAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationExecutorsAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSparkApplicationExecutorsResponse SummarizeSparkApplicationExecutors(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationExecutors(new SummarizeSparkApplicationExecutorsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationExecutorsResponse> SummarizeSparkApplicationExecutorsAsync(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSparkApplicationExecutorsAsync(new SummarizeSparkApplicationExecutorsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSparkApplicationExecutorsResponse> SummarizeSparkApplicationExecutorsAsync(SparkApplicationName name, BatchName parent, st::CancellationToken cancellationToken) =>
            SummarizeSparkApplicationExecutorsAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSparkApplicationNativeSqlQueries(SearchSparkApplicationNativeSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSparkApplicationNativeSqlQueriesAsync(SearchSparkApplicationNativeSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSparkApplicationNativeSqlQueries(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationNativeSqlQueriesRequest request = new SearchSparkApplicationNativeSqlQueriesRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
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
            return SearchSparkApplicationNativeSqlQueries(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable asynchronous sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSparkApplicationNativeSqlQueriesAsync(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationNativeSqlQueriesRequest request = new SearchSparkApplicationNativeSqlQueriesRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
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
            return SearchSparkApplicationNativeSqlQueriesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSparkApplicationNativeSqlQueries(SparkApplicationName name, BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationNativeSqlQueriesRequest request = new SearchSparkApplicationNativeSqlQueriesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationNativeSqlQueries(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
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
        /// <returns>A pageable asynchronous sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSparkApplicationNativeSqlQueriesAsync(SparkApplicationName name, BatchName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSparkApplicationNativeSqlQueriesRequest request = new SearchSparkApplicationNativeSqlQueriesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSparkApplicationNativeSqlQueriesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationNativeSqlQueryResponse AccessSparkApplicationNativeSqlQuery(AccessSparkApplicationNativeSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeSqlQueryResponse> AccessSparkApplicationNativeSqlQueryAsync(AccessSparkApplicationNativeSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeSqlQueryResponse> AccessSparkApplicationNativeSqlQueryAsync(AccessSparkApplicationNativeSqlQueryRequest request, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationNativeSqlQueryAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationNativeSqlQueryResponse AccessSparkApplicationNativeSqlQuery(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationNativeSqlQuery(new AccessSparkApplicationNativeSqlQueryRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeSqlQueryResponse> AccessSparkApplicationNativeSqlQueryAsync(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationNativeSqlQueryAsync(new AccessSparkApplicationNativeSqlQueryRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeSqlQueryResponse> AccessSparkApplicationNativeSqlQueryAsync(string name, string parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationNativeSqlQueryAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationNativeSqlQueryResponse AccessSparkApplicationNativeSqlQuery(SparkApplicationName name, BatchName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationNativeSqlQuery(new AccessSparkApplicationNativeSqlQueryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeSqlQueryResponse> AccessSparkApplicationNativeSqlQueryAsync(SparkApplicationName name, BatchName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationNativeSqlQueryAsync(new AccessSparkApplicationNativeSqlQueryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeSqlQueryResponse> AccessSparkApplicationNativeSqlQueryAsync(SparkApplicationName name, BatchName parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationNativeSqlQueryAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain build data for Native Job
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationNativeBuildInfoResponse AccessSparkApplicationNativeBuildInfo(AccessSparkApplicationNativeBuildInfoRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain build data for Native Job
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeBuildInfoResponse> AccessSparkApplicationNativeBuildInfoAsync(AccessSparkApplicationNativeBuildInfoRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain build data for Native Job
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeBuildInfoResponse> AccessSparkApplicationNativeBuildInfoAsync(AccessSparkApplicationNativeBuildInfoRequest request, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationNativeBuildInfoAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain build data for Native Job
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationNativeBuildInfoResponse AccessSparkApplicationNativeBuildInfo(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationNativeBuildInfo(new AccessSparkApplicationNativeBuildInfoRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain build data for Native Job
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeBuildInfoResponse> AccessSparkApplicationNativeBuildInfoAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationNativeBuildInfoAsync(new AccessSparkApplicationNativeBuildInfoRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain build data for Native Job
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeBuildInfoResponse> AccessSparkApplicationNativeBuildInfoAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationNativeBuildInfoAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain build data for Native Job
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSparkApplicationNativeBuildInfoResponse AccessSparkApplicationNativeBuildInfo(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationNativeBuildInfo(new AccessSparkApplicationNativeBuildInfoRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain build data for Native Job
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeBuildInfoResponse> AccessSparkApplicationNativeBuildInfoAsync(SparkApplicationName name, BatchName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSparkApplicationNativeBuildInfoAsync(new AccessSparkApplicationNativeBuildInfoRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsBatchName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain build data for Native Job
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/batches/BATCH_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Batch) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSparkApplicationNativeBuildInfoResponse> AccessSparkApplicationNativeBuildInfoAsync(SparkApplicationName name, BatchName parent, st::CancellationToken cancellationToken) =>
            AccessSparkApplicationNativeBuildInfoAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));
    }

    /// <summary>BatchController client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// The BatchController provides methods to manage batch workloads.
    /// </remarks>
    public sealed partial class BatchControllerClientImpl : BatchControllerClient
    {
        private readonly gaxgrpc::ApiCall<CreateBatchRequest, lro::Operation> _callCreateBatch;

        private readonly gaxgrpc::ApiCall<GetBatchRequest, Batch> _callGetBatch;

        private readonly gaxgrpc::ApiCall<ListBatchesRequest, ListBatchesResponse> _callListBatches;

        private readonly gaxgrpc::ApiCall<DeleteBatchRequest, wkt::Empty> _callDeleteBatch;

        private readonly gaxgrpc::ApiCall<SearchSparkApplicationsRequest, SearchSparkApplicationsResponse> _callSearchSparkApplications;

        private readonly gaxgrpc::ApiCall<AccessSparkApplicationRequest, AccessSparkApplicationResponse> _callAccessSparkApplication;

        private readonly gaxgrpc::ApiCall<SearchSparkApplicationJobsRequest, SearchSparkApplicationJobsResponse> _callSearchSparkApplicationJobs;

        private readonly gaxgrpc::ApiCall<AccessSparkApplicationJobRequest, AccessSparkApplicationJobResponse> _callAccessSparkApplicationJob;

        private readonly gaxgrpc::ApiCall<SearchSparkApplicationStagesRequest, SearchSparkApplicationStagesResponse> _callSearchSparkApplicationStages;

        private readonly gaxgrpc::ApiCall<SearchSparkApplicationStageAttemptsRequest, SearchSparkApplicationStageAttemptsResponse> _callSearchSparkApplicationStageAttempts;

        private readonly gaxgrpc::ApiCall<AccessSparkApplicationStageAttemptRequest, AccessSparkApplicationStageAttemptResponse> _callAccessSparkApplicationStageAttempt;

        private readonly gaxgrpc::ApiCall<SearchSparkApplicationStageAttemptTasksRequest, SearchSparkApplicationStageAttemptTasksResponse> _callSearchSparkApplicationStageAttemptTasks;

        private readonly gaxgrpc::ApiCall<SearchSparkApplicationExecutorsRequest, SearchSparkApplicationExecutorsResponse> _callSearchSparkApplicationExecutors;

        private readonly gaxgrpc::ApiCall<SearchSparkApplicationExecutorStageSummaryRequest, SearchSparkApplicationExecutorStageSummaryResponse> _callSearchSparkApplicationExecutorStageSummary;

        private readonly gaxgrpc::ApiCall<SearchSparkApplicationSqlQueriesRequest, SearchSparkApplicationSqlQueriesResponse> _callSearchSparkApplicationSqlQueries;

        private readonly gaxgrpc::ApiCall<AccessSparkApplicationSqlQueryRequest, AccessSparkApplicationSqlQueryResponse> _callAccessSparkApplicationSqlQuery;

        private readonly gaxgrpc::ApiCall<AccessSparkApplicationSqlSparkPlanGraphRequest, AccessSparkApplicationSqlSparkPlanGraphResponse> _callAccessSparkApplicationSqlSparkPlanGraph;

        private readonly gaxgrpc::ApiCall<AccessSparkApplicationStageRddOperationGraphRequest, AccessSparkApplicationStageRddOperationGraphResponse> _callAccessSparkApplicationStageRddOperationGraph;

        private readonly gaxgrpc::ApiCall<AccessSparkApplicationEnvironmentInfoRequest, AccessSparkApplicationEnvironmentInfoResponse> _callAccessSparkApplicationEnvironmentInfo;

        private readonly gaxgrpc::ApiCall<SummarizeSparkApplicationJobsRequest, SummarizeSparkApplicationJobsResponse> _callSummarizeSparkApplicationJobs;

        private readonly gaxgrpc::ApiCall<SummarizeSparkApplicationStagesRequest, SummarizeSparkApplicationStagesResponse> _callSummarizeSparkApplicationStages;

        private readonly gaxgrpc::ApiCall<SummarizeSparkApplicationStageAttemptTasksRequest, SummarizeSparkApplicationStageAttemptTasksResponse> _callSummarizeSparkApplicationStageAttemptTasks;

        private readonly gaxgrpc::ApiCall<SummarizeSparkApplicationExecutorsRequest, SummarizeSparkApplicationExecutorsResponse> _callSummarizeSparkApplicationExecutors;

        private readonly gaxgrpc::ApiCall<SearchSparkApplicationNativeSqlQueriesRequest, SearchSparkApplicationNativeSqlQueriesResponse> _callSearchSparkApplicationNativeSqlQueries;

        private readonly gaxgrpc::ApiCall<AccessSparkApplicationNativeSqlQueryRequest, AccessSparkApplicationNativeSqlQueryResponse> _callAccessSparkApplicationNativeSqlQuery;

        private readonly gaxgrpc::ApiCall<AccessSparkApplicationNativeBuildInfoRequest, AccessSparkApplicationNativeBuildInfoResponse> _callAccessSparkApplicationNativeBuildInfo;

        /// <summary>
        /// Constructs a client wrapper for the BatchController service, with the specified gRPC client and settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">The base <see cref="BatchControllerSettings"/> used within this client.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public BatchControllerClientImpl(BatchController.BatchControllerClient grpcClient, BatchControllerSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            BatchControllerSettings effectiveSettings = settings ?? BatchControllerSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            CreateBatchOperationsClient = new lro::OperationsClientImpl(grpcClient.CreateOperationsClient(), effectiveSettings.CreateBatchOperationsSettings, logger);
            IAMPolicyClient = new gciv::IAMPolicyClientImpl(grpcClient.CreateIAMPolicyClient(), effectiveSettings.IAMPolicySettings, logger);
            _callCreateBatch = clientHelper.BuildApiCall<CreateBatchRequest, lro::Operation>("CreateBatch", grpcClient.CreateBatchAsync, grpcClient.CreateBatch, effectiveSettings.CreateBatchSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callCreateBatch);
            Modify_CreateBatchApiCall(ref _callCreateBatch);
            _callGetBatch = clientHelper.BuildApiCall<GetBatchRequest, Batch>("GetBatch", grpcClient.GetBatchAsync, grpcClient.GetBatch, effectiveSettings.GetBatchSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetBatch);
            Modify_GetBatchApiCall(ref _callGetBatch);
            _callListBatches = clientHelper.BuildApiCall<ListBatchesRequest, ListBatchesResponse>("ListBatches", grpcClient.ListBatchesAsync, grpcClient.ListBatches, effectiveSettings.ListBatchesSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListBatches);
            Modify_ListBatchesApiCall(ref _callListBatches);
            _callDeleteBatch = clientHelper.BuildApiCall<DeleteBatchRequest, wkt::Empty>("DeleteBatch", grpcClient.DeleteBatchAsync, grpcClient.DeleteBatch, effectiveSettings.DeleteBatchSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callDeleteBatch);
            Modify_DeleteBatchApiCall(ref _callDeleteBatch);
            _callSearchSparkApplications = clientHelper.BuildApiCall<SearchSparkApplicationsRequest, SearchSparkApplicationsResponse>("SearchSparkApplications", grpcClient.SearchSparkApplicationsAsync, grpcClient.SearchSparkApplications, effectiveSettings.SearchSparkApplicationsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callSearchSparkApplications);
            Modify_SearchSparkApplicationsApiCall(ref _callSearchSparkApplications);
            _callAccessSparkApplication = clientHelper.BuildApiCall<AccessSparkApplicationRequest, AccessSparkApplicationResponse>("AccessSparkApplication", grpcClient.AccessSparkApplicationAsync, grpcClient.AccessSparkApplication, effectiveSettings.AccessSparkApplicationSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSparkApplication);
            Modify_AccessSparkApplicationApiCall(ref _callAccessSparkApplication);
            _callSearchSparkApplicationJobs = clientHelper.BuildApiCall<SearchSparkApplicationJobsRequest, SearchSparkApplicationJobsResponse>("SearchSparkApplicationJobs", grpcClient.SearchSparkApplicationJobsAsync, grpcClient.SearchSparkApplicationJobs, effectiveSettings.SearchSparkApplicationJobsSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSparkApplicationJobs);
            Modify_SearchSparkApplicationJobsApiCall(ref _callSearchSparkApplicationJobs);
            _callAccessSparkApplicationJob = clientHelper.BuildApiCall<AccessSparkApplicationJobRequest, AccessSparkApplicationJobResponse>("AccessSparkApplicationJob", grpcClient.AccessSparkApplicationJobAsync, grpcClient.AccessSparkApplicationJob, effectiveSettings.AccessSparkApplicationJobSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSparkApplicationJob);
            Modify_AccessSparkApplicationJobApiCall(ref _callAccessSparkApplicationJob);
            _callSearchSparkApplicationStages = clientHelper.BuildApiCall<SearchSparkApplicationStagesRequest, SearchSparkApplicationStagesResponse>("SearchSparkApplicationStages", grpcClient.SearchSparkApplicationStagesAsync, grpcClient.SearchSparkApplicationStages, effectiveSettings.SearchSparkApplicationStagesSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSparkApplicationStages);
            Modify_SearchSparkApplicationStagesApiCall(ref _callSearchSparkApplicationStages);
            _callSearchSparkApplicationStageAttempts = clientHelper.BuildApiCall<SearchSparkApplicationStageAttemptsRequest, SearchSparkApplicationStageAttemptsResponse>("SearchSparkApplicationStageAttempts", grpcClient.SearchSparkApplicationStageAttemptsAsync, grpcClient.SearchSparkApplicationStageAttempts, effectiveSettings.SearchSparkApplicationStageAttemptsSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSparkApplicationStageAttempts);
            Modify_SearchSparkApplicationStageAttemptsApiCall(ref _callSearchSparkApplicationStageAttempts);
            _callAccessSparkApplicationStageAttempt = clientHelper.BuildApiCall<AccessSparkApplicationStageAttemptRequest, AccessSparkApplicationStageAttemptResponse>("AccessSparkApplicationStageAttempt", grpcClient.AccessSparkApplicationStageAttemptAsync, grpcClient.AccessSparkApplicationStageAttempt, effectiveSettings.AccessSparkApplicationStageAttemptSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSparkApplicationStageAttempt);
            Modify_AccessSparkApplicationStageAttemptApiCall(ref _callAccessSparkApplicationStageAttempt);
            _callSearchSparkApplicationStageAttemptTasks = clientHelper.BuildApiCall<SearchSparkApplicationStageAttemptTasksRequest, SearchSparkApplicationStageAttemptTasksResponse>("SearchSparkApplicationStageAttemptTasks", grpcClient.SearchSparkApplicationStageAttemptTasksAsync, grpcClient.SearchSparkApplicationStageAttemptTasks, effectiveSettings.SearchSparkApplicationStageAttemptTasksSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSparkApplicationStageAttemptTasks);
            Modify_SearchSparkApplicationStageAttemptTasksApiCall(ref _callSearchSparkApplicationStageAttemptTasks);
            _callSearchSparkApplicationExecutors = clientHelper.BuildApiCall<SearchSparkApplicationExecutorsRequest, SearchSparkApplicationExecutorsResponse>("SearchSparkApplicationExecutors", grpcClient.SearchSparkApplicationExecutorsAsync, grpcClient.SearchSparkApplicationExecutors, effectiveSettings.SearchSparkApplicationExecutorsSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSparkApplicationExecutors);
            Modify_SearchSparkApplicationExecutorsApiCall(ref _callSearchSparkApplicationExecutors);
            _callSearchSparkApplicationExecutorStageSummary = clientHelper.BuildApiCall<SearchSparkApplicationExecutorStageSummaryRequest, SearchSparkApplicationExecutorStageSummaryResponse>("SearchSparkApplicationExecutorStageSummary", grpcClient.SearchSparkApplicationExecutorStageSummaryAsync, grpcClient.SearchSparkApplicationExecutorStageSummary, effectiveSettings.SearchSparkApplicationExecutorStageSummarySettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSparkApplicationExecutorStageSummary);
            Modify_SearchSparkApplicationExecutorStageSummaryApiCall(ref _callSearchSparkApplicationExecutorStageSummary);
            _callSearchSparkApplicationSqlQueries = clientHelper.BuildApiCall<SearchSparkApplicationSqlQueriesRequest, SearchSparkApplicationSqlQueriesResponse>("SearchSparkApplicationSqlQueries", grpcClient.SearchSparkApplicationSqlQueriesAsync, grpcClient.SearchSparkApplicationSqlQueries, effectiveSettings.SearchSparkApplicationSqlQueriesSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSparkApplicationSqlQueries);
            Modify_SearchSparkApplicationSqlQueriesApiCall(ref _callSearchSparkApplicationSqlQueries);
            _callAccessSparkApplicationSqlQuery = clientHelper.BuildApiCall<AccessSparkApplicationSqlQueryRequest, AccessSparkApplicationSqlQueryResponse>("AccessSparkApplicationSqlQuery", grpcClient.AccessSparkApplicationSqlQueryAsync, grpcClient.AccessSparkApplicationSqlQuery, effectiveSettings.AccessSparkApplicationSqlQuerySettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSparkApplicationSqlQuery);
            Modify_AccessSparkApplicationSqlQueryApiCall(ref _callAccessSparkApplicationSqlQuery);
            _callAccessSparkApplicationSqlSparkPlanGraph = clientHelper.BuildApiCall<AccessSparkApplicationSqlSparkPlanGraphRequest, AccessSparkApplicationSqlSparkPlanGraphResponse>("AccessSparkApplicationSqlSparkPlanGraph", grpcClient.AccessSparkApplicationSqlSparkPlanGraphAsync, grpcClient.AccessSparkApplicationSqlSparkPlanGraph, effectiveSettings.AccessSparkApplicationSqlSparkPlanGraphSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSparkApplicationSqlSparkPlanGraph);
            Modify_AccessSparkApplicationSqlSparkPlanGraphApiCall(ref _callAccessSparkApplicationSqlSparkPlanGraph);
            _callAccessSparkApplicationStageRddOperationGraph = clientHelper.BuildApiCall<AccessSparkApplicationStageRddOperationGraphRequest, AccessSparkApplicationStageRddOperationGraphResponse>("AccessSparkApplicationStageRddOperationGraph", grpcClient.AccessSparkApplicationStageRddOperationGraphAsync, grpcClient.AccessSparkApplicationStageRddOperationGraph, effectiveSettings.AccessSparkApplicationStageRddOperationGraphSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSparkApplicationStageRddOperationGraph);
            Modify_AccessSparkApplicationStageRddOperationGraphApiCall(ref _callAccessSparkApplicationStageRddOperationGraph);
            _callAccessSparkApplicationEnvironmentInfo = clientHelper.BuildApiCall<AccessSparkApplicationEnvironmentInfoRequest, AccessSparkApplicationEnvironmentInfoResponse>("AccessSparkApplicationEnvironmentInfo", grpcClient.AccessSparkApplicationEnvironmentInfoAsync, grpcClient.AccessSparkApplicationEnvironmentInfo, effectiveSettings.AccessSparkApplicationEnvironmentInfoSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSparkApplicationEnvironmentInfo);
            Modify_AccessSparkApplicationEnvironmentInfoApiCall(ref _callAccessSparkApplicationEnvironmentInfo);
            _callSummarizeSparkApplicationJobs = clientHelper.BuildApiCall<SummarizeSparkApplicationJobsRequest, SummarizeSparkApplicationJobsResponse>("SummarizeSparkApplicationJobs", grpcClient.SummarizeSparkApplicationJobsAsync, grpcClient.SummarizeSparkApplicationJobs, effectiveSettings.SummarizeSparkApplicationJobsSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSummarizeSparkApplicationJobs);
            Modify_SummarizeSparkApplicationJobsApiCall(ref _callSummarizeSparkApplicationJobs);
            _callSummarizeSparkApplicationStages = clientHelper.BuildApiCall<SummarizeSparkApplicationStagesRequest, SummarizeSparkApplicationStagesResponse>("SummarizeSparkApplicationStages", grpcClient.SummarizeSparkApplicationStagesAsync, grpcClient.SummarizeSparkApplicationStages, effectiveSettings.SummarizeSparkApplicationStagesSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSummarizeSparkApplicationStages);
            Modify_SummarizeSparkApplicationStagesApiCall(ref _callSummarizeSparkApplicationStages);
            _callSummarizeSparkApplicationStageAttemptTasks = clientHelper.BuildApiCall<SummarizeSparkApplicationStageAttemptTasksRequest, SummarizeSparkApplicationStageAttemptTasksResponse>("SummarizeSparkApplicationStageAttemptTasks", grpcClient.SummarizeSparkApplicationStageAttemptTasksAsync, grpcClient.SummarizeSparkApplicationStageAttemptTasks, effectiveSettings.SummarizeSparkApplicationStageAttemptTasksSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSummarizeSparkApplicationStageAttemptTasks);
            Modify_SummarizeSparkApplicationStageAttemptTasksApiCall(ref _callSummarizeSparkApplicationStageAttemptTasks);
            _callSummarizeSparkApplicationExecutors = clientHelper.BuildApiCall<SummarizeSparkApplicationExecutorsRequest, SummarizeSparkApplicationExecutorsResponse>("SummarizeSparkApplicationExecutors", grpcClient.SummarizeSparkApplicationExecutorsAsync, grpcClient.SummarizeSparkApplicationExecutors, effectiveSettings.SummarizeSparkApplicationExecutorsSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSummarizeSparkApplicationExecutors);
            Modify_SummarizeSparkApplicationExecutorsApiCall(ref _callSummarizeSparkApplicationExecutors);
            _callSearchSparkApplicationNativeSqlQueries = clientHelper.BuildApiCall<SearchSparkApplicationNativeSqlQueriesRequest, SearchSparkApplicationNativeSqlQueriesResponse>("SearchSparkApplicationNativeSqlQueries", grpcClient.SearchSparkApplicationNativeSqlQueriesAsync, grpcClient.SearchSparkApplicationNativeSqlQueries, effectiveSettings.SearchSparkApplicationNativeSqlQueriesSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSparkApplicationNativeSqlQueries);
            Modify_SearchSparkApplicationNativeSqlQueriesApiCall(ref _callSearchSparkApplicationNativeSqlQueries);
            _callAccessSparkApplicationNativeSqlQuery = clientHelper.BuildApiCall<AccessSparkApplicationNativeSqlQueryRequest, AccessSparkApplicationNativeSqlQueryResponse>("AccessSparkApplicationNativeSqlQuery", grpcClient.AccessSparkApplicationNativeSqlQueryAsync, grpcClient.AccessSparkApplicationNativeSqlQuery, effectiveSettings.AccessSparkApplicationNativeSqlQuerySettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSparkApplicationNativeSqlQuery);
            Modify_AccessSparkApplicationNativeSqlQueryApiCall(ref _callAccessSparkApplicationNativeSqlQuery);
            _callAccessSparkApplicationNativeBuildInfo = clientHelper.BuildApiCall<AccessSparkApplicationNativeBuildInfoRequest, AccessSparkApplicationNativeBuildInfoResponse>("AccessSparkApplicationNativeBuildInfo", grpcClient.AccessSparkApplicationNativeBuildInfoAsync, grpcClient.AccessSparkApplicationNativeBuildInfo, effectiveSettings.AccessSparkApplicationNativeBuildInfoSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSparkApplicationNativeBuildInfo);
            Modify_AccessSparkApplicationNativeBuildInfoApiCall(ref _callAccessSparkApplicationNativeBuildInfo);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_CreateBatchApiCall(ref gaxgrpc::ApiCall<CreateBatchRequest, lro::Operation> call);

        partial void Modify_GetBatchApiCall(ref gaxgrpc::ApiCall<GetBatchRequest, Batch> call);

        partial void Modify_ListBatchesApiCall(ref gaxgrpc::ApiCall<ListBatchesRequest, ListBatchesResponse> call);

        partial void Modify_DeleteBatchApiCall(ref gaxgrpc::ApiCall<DeleteBatchRequest, wkt::Empty> call);

        partial void Modify_SearchSparkApplicationsApiCall(ref gaxgrpc::ApiCall<SearchSparkApplicationsRequest, SearchSparkApplicationsResponse> call);

        partial void Modify_AccessSparkApplicationApiCall(ref gaxgrpc::ApiCall<AccessSparkApplicationRequest, AccessSparkApplicationResponse> call);

        partial void Modify_SearchSparkApplicationJobsApiCall(ref gaxgrpc::ApiCall<SearchSparkApplicationJobsRequest, SearchSparkApplicationJobsResponse> call);

        partial void Modify_AccessSparkApplicationJobApiCall(ref gaxgrpc::ApiCall<AccessSparkApplicationJobRequest, AccessSparkApplicationJobResponse> call);

        partial void Modify_SearchSparkApplicationStagesApiCall(ref gaxgrpc::ApiCall<SearchSparkApplicationStagesRequest, SearchSparkApplicationStagesResponse> call);

        partial void Modify_SearchSparkApplicationStageAttemptsApiCall(ref gaxgrpc::ApiCall<SearchSparkApplicationStageAttemptsRequest, SearchSparkApplicationStageAttemptsResponse> call);

        partial void Modify_AccessSparkApplicationStageAttemptApiCall(ref gaxgrpc::ApiCall<AccessSparkApplicationStageAttemptRequest, AccessSparkApplicationStageAttemptResponse> call);

        partial void Modify_SearchSparkApplicationStageAttemptTasksApiCall(ref gaxgrpc::ApiCall<SearchSparkApplicationStageAttemptTasksRequest, SearchSparkApplicationStageAttemptTasksResponse> call);

        partial void Modify_SearchSparkApplicationExecutorsApiCall(ref gaxgrpc::ApiCall<SearchSparkApplicationExecutorsRequest, SearchSparkApplicationExecutorsResponse> call);

        partial void Modify_SearchSparkApplicationExecutorStageSummaryApiCall(ref gaxgrpc::ApiCall<SearchSparkApplicationExecutorStageSummaryRequest, SearchSparkApplicationExecutorStageSummaryResponse> call);

        partial void Modify_SearchSparkApplicationSqlQueriesApiCall(ref gaxgrpc::ApiCall<SearchSparkApplicationSqlQueriesRequest, SearchSparkApplicationSqlQueriesResponse> call);

        partial void Modify_AccessSparkApplicationSqlQueryApiCall(ref gaxgrpc::ApiCall<AccessSparkApplicationSqlQueryRequest, AccessSparkApplicationSqlQueryResponse> call);

        partial void Modify_AccessSparkApplicationSqlSparkPlanGraphApiCall(ref gaxgrpc::ApiCall<AccessSparkApplicationSqlSparkPlanGraphRequest, AccessSparkApplicationSqlSparkPlanGraphResponse> call);

        partial void Modify_AccessSparkApplicationStageRddOperationGraphApiCall(ref gaxgrpc::ApiCall<AccessSparkApplicationStageRddOperationGraphRequest, AccessSparkApplicationStageRddOperationGraphResponse> call);

        partial void Modify_AccessSparkApplicationEnvironmentInfoApiCall(ref gaxgrpc::ApiCall<AccessSparkApplicationEnvironmentInfoRequest, AccessSparkApplicationEnvironmentInfoResponse> call);

        partial void Modify_SummarizeSparkApplicationJobsApiCall(ref gaxgrpc::ApiCall<SummarizeSparkApplicationJobsRequest, SummarizeSparkApplicationJobsResponse> call);

        partial void Modify_SummarizeSparkApplicationStagesApiCall(ref gaxgrpc::ApiCall<SummarizeSparkApplicationStagesRequest, SummarizeSparkApplicationStagesResponse> call);

        partial void Modify_SummarizeSparkApplicationStageAttemptTasksApiCall(ref gaxgrpc::ApiCall<SummarizeSparkApplicationStageAttemptTasksRequest, SummarizeSparkApplicationStageAttemptTasksResponse> call);

        partial void Modify_SummarizeSparkApplicationExecutorsApiCall(ref gaxgrpc::ApiCall<SummarizeSparkApplicationExecutorsRequest, SummarizeSparkApplicationExecutorsResponse> call);

        partial void Modify_SearchSparkApplicationNativeSqlQueriesApiCall(ref gaxgrpc::ApiCall<SearchSparkApplicationNativeSqlQueriesRequest, SearchSparkApplicationNativeSqlQueriesResponse> call);

        partial void Modify_AccessSparkApplicationNativeSqlQueryApiCall(ref gaxgrpc::ApiCall<AccessSparkApplicationNativeSqlQueryRequest, AccessSparkApplicationNativeSqlQueryResponse> call);

        partial void Modify_AccessSparkApplicationNativeBuildInfoApiCall(ref gaxgrpc::ApiCall<AccessSparkApplicationNativeBuildInfoRequest, AccessSparkApplicationNativeBuildInfoResponse> call);

        partial void OnConstruction(BatchController.BatchControllerClient grpcClient, BatchControllerSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC BatchController client</summary>
        public override BatchController.BatchControllerClient GrpcClient { get; }

        /// <summary>The <see cref="gciv::IAMPolicyClient"/> associated with this client.</summary>
        public override gciv::IAMPolicyClient IAMPolicyClient { get; }

        partial void Modify_CreateBatchRequest(ref CreateBatchRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_GetBatchRequest(ref GetBatchRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListBatchesRequest(ref ListBatchesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_DeleteBatchRequest(ref DeleteBatchRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSparkApplicationsRequest(ref SearchSparkApplicationsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSparkApplicationRequest(ref AccessSparkApplicationRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSparkApplicationJobsRequest(ref SearchSparkApplicationJobsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSparkApplicationJobRequest(ref AccessSparkApplicationJobRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSparkApplicationStagesRequest(ref SearchSparkApplicationStagesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSparkApplicationStageAttemptsRequest(ref SearchSparkApplicationStageAttemptsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSparkApplicationStageAttemptRequest(ref AccessSparkApplicationStageAttemptRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSparkApplicationStageAttemptTasksRequest(ref SearchSparkApplicationStageAttemptTasksRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSparkApplicationExecutorsRequest(ref SearchSparkApplicationExecutorsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSparkApplicationExecutorStageSummaryRequest(ref SearchSparkApplicationExecutorStageSummaryRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSparkApplicationSqlQueriesRequest(ref SearchSparkApplicationSqlQueriesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSparkApplicationSqlQueryRequest(ref AccessSparkApplicationSqlQueryRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSparkApplicationSqlSparkPlanGraphRequest(ref AccessSparkApplicationSqlSparkPlanGraphRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSparkApplicationStageRddOperationGraphRequest(ref AccessSparkApplicationStageRddOperationGraphRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSparkApplicationEnvironmentInfoRequest(ref AccessSparkApplicationEnvironmentInfoRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SummarizeSparkApplicationJobsRequest(ref SummarizeSparkApplicationJobsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SummarizeSparkApplicationStagesRequest(ref SummarizeSparkApplicationStagesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SummarizeSparkApplicationStageAttemptTasksRequest(ref SummarizeSparkApplicationStageAttemptTasksRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SummarizeSparkApplicationExecutorsRequest(ref SummarizeSparkApplicationExecutorsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSparkApplicationNativeSqlQueriesRequest(ref SearchSparkApplicationNativeSqlQueriesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSparkApplicationNativeSqlQueryRequest(ref AccessSparkApplicationNativeSqlQueryRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSparkApplicationNativeBuildInfoRequest(ref AccessSparkApplicationNativeBuildInfoRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>The long-running operations client for <c>CreateBatch</c>.</summary>
        public override lro::OperationsClient CreateBatchOperationsClient { get; }

        /// <summary>
        /// Creates a batch workload that executes asynchronously.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override lro::Operation<Batch, BatchOperationMetadata> CreateBatch(CreateBatchRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateBatchRequest(ref request, ref callSettings);
            return new lro::Operation<Batch, BatchOperationMetadata>(_callCreateBatch.Sync(request, callSettings), CreateBatchOperationsClient);
        }

        /// <summary>
        /// Creates a batch workload that executes asynchronously.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override async stt::Task<lro::Operation<Batch, BatchOperationMetadata>> CreateBatchAsync(CreateBatchRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateBatchRequest(ref request, ref callSettings);
            return new lro::Operation<Batch, BatchOperationMetadata>(await _callCreateBatch.Async(request, callSettings).ConfigureAwait(false), CreateBatchOperationsClient);
        }

        /// <summary>
        /// Gets the batch workload resource representation.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override Batch GetBatch(GetBatchRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetBatchRequest(ref request, ref callSettings);
            return _callGetBatch.Sync(request, callSettings);
        }

        /// <summary>
        /// Gets the batch workload resource representation.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<Batch> GetBatchAsync(GetBatchRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetBatchRequest(ref request, ref callSettings);
            return _callGetBatch.Async(request, callSettings);
        }

        /// <summary>
        /// Lists batch workloads.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="Batch"/> resources.</returns>
        public override gax::PagedEnumerable<ListBatchesResponse, Batch> ListBatches(ListBatchesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListBatchesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListBatchesRequest, ListBatchesResponse, Batch>(_callListBatches, request, callSettings);
        }

        /// <summary>
        /// Lists batch workloads.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="Batch"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListBatchesResponse, Batch> ListBatchesAsync(ListBatchesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListBatchesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListBatchesRequest, ListBatchesResponse, Batch>(_callListBatches, request, callSettings);
        }

        /// <summary>
        /// Deletes the batch workload resource. If the batch is not in a
        /// `CANCELLED`, `SUCCEEDED` or `FAILED`
        /// [`State`][google.cloud.dataproc.v1.Batch.State], the delete operation fails
        /// and the response returns `FAILED_PRECONDITION`.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override void DeleteBatch(DeleteBatchRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_DeleteBatchRequest(ref request, ref callSettings);
            _callDeleteBatch.Sync(request, callSettings);
        }

        /// <summary>
        /// Deletes the batch workload resource. If the batch is not in a
        /// `CANCELLED`, `SUCCEEDED` or `FAILED`
        /// [`State`][google.cloud.dataproc.v1.Batch.State], the delete operation fails
        /// and the response returns `FAILED_PRECONDITION`.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task DeleteBatchAsync(DeleteBatchRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_DeleteBatchRequest(ref request, ref callSettings);
            return _callDeleteBatch.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a batch
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SparkApplication"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSparkApplicationsResponse, SparkApplication> SearchSparkApplications(SearchSparkApplicationsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSparkApplicationsRequest, SearchSparkApplicationsResponse, SparkApplication>(_callSearchSparkApplications, request, callSettings);
        }

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a batch
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SparkApplication"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSparkApplicationsResponse, SparkApplication> SearchSparkApplicationsAsync(SearchSparkApplicationsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSparkApplicationsRequest, SearchSparkApplicationsResponse, SparkApplication>(_callSearchSparkApplications, request, callSettings);
        }

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSparkApplicationResponse AccessSparkApplication(AccessSparkApplicationRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationRequest(ref request, ref callSettings);
            return _callAccessSparkApplication.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSparkApplicationResponse> AccessSparkApplicationAsync(AccessSparkApplicationRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationRequest(ref request, ref callSettings);
            return _callAccessSparkApplication.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="JobData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSparkApplicationJobsResponse, JobData> SearchSparkApplicationJobs(SearchSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationJobsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSparkApplicationJobsRequest, SearchSparkApplicationJobsResponse, JobData>(_callSearchSparkApplicationJobs, request, callSettings);
        }

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="JobData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSparkApplicationJobsResponse, JobData> SearchSparkApplicationJobsAsync(SearchSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationJobsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSparkApplicationJobsRequest, SearchSparkApplicationJobsResponse, JobData>(_callSearchSparkApplicationJobs, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSparkApplicationJobResponse AccessSparkApplicationJob(AccessSparkApplicationJobRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationJobRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationJob.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSparkApplicationJobResponse> AccessSparkApplicationJobAsync(AccessSparkApplicationJobRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationJobRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationJob.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSparkApplicationStagesResponse, StageData> SearchSparkApplicationStages(SearchSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationStagesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSparkApplicationStagesRequest, SearchSparkApplicationStagesResponse, StageData>(_callSearchSparkApplicationStages, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSparkApplicationStagesResponse, StageData> SearchSparkApplicationStagesAsync(SearchSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationStagesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSparkApplicationStagesRequest, SearchSparkApplicationStagesResponse, StageData>(_callSearchSparkApplicationStages, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> SearchSparkApplicationStageAttempts(SearchSparkApplicationStageAttemptsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationStageAttemptsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSparkApplicationStageAttemptsRequest, SearchSparkApplicationStageAttemptsResponse, StageData>(_callSearchSparkApplicationStageAttempts, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> SearchSparkApplicationStageAttemptsAsync(SearchSparkApplicationStageAttemptsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationStageAttemptsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSparkApplicationStageAttemptsRequest, SearchSparkApplicationStageAttemptsResponse, StageData>(_callSearchSparkApplicationStageAttempts, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSparkApplicationStageAttemptResponse AccessSparkApplicationStageAttempt(AccessSparkApplicationStageAttemptRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationStageAttemptRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationStageAttempt.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSparkApplicationStageAttemptResponse> AccessSparkApplicationStageAttemptAsync(AccessSparkApplicationStageAttemptRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationStageAttemptRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationStageAttempt.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="TaskData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> SearchSparkApplicationStageAttemptTasks(SearchSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationStageAttemptTasksRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSparkApplicationStageAttemptTasksRequest, SearchSparkApplicationStageAttemptTasksResponse, TaskData>(_callSearchSparkApplicationStageAttemptTasks, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="TaskData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> SearchSparkApplicationStageAttemptTasksAsync(SearchSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationStageAttemptTasksRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSparkApplicationStageAttemptTasksRequest, SearchSparkApplicationStageAttemptTasksResponse, TaskData>(_callSearchSparkApplicationStageAttemptTasks, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> SearchSparkApplicationExecutors(SearchSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationExecutorsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSparkApplicationExecutorsRequest, SearchSparkApplicationExecutorsResponse, ExecutorSummary>(_callSearchSparkApplicationExecutors, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> SearchSparkApplicationExecutorsAsync(SearchSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationExecutorsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSparkApplicationExecutorsRequest, SearchSparkApplicationExecutorsResponse, ExecutorSummary>(_callSearchSparkApplicationExecutors, request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSparkApplicationExecutorStageSummary(SearchSparkApplicationExecutorStageSummaryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationExecutorStageSummaryRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSparkApplicationExecutorStageSummaryRequest, SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary>(_callSearchSparkApplicationExecutorStageSummary, request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSparkApplicationExecutorStageSummaryAsync(SearchSparkApplicationExecutorStageSummaryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationExecutorStageSummaryRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSparkApplicationExecutorStageSummaryRequest, SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary>(_callSearchSparkApplicationExecutorStageSummary, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSparkApplicationSqlQueries(SearchSparkApplicationSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationSqlQueriesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSparkApplicationSqlQueriesRequest, SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData>(_callSearchSparkApplicationSqlQueries, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSparkApplicationSqlQueriesAsync(SearchSparkApplicationSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationSqlQueriesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSparkApplicationSqlQueriesRequest, SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData>(_callSearchSparkApplicationSqlQueries, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSparkApplicationSqlQueryResponse AccessSparkApplicationSqlQuery(AccessSparkApplicationSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationSqlQueryRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationSqlQuery.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSparkApplicationSqlQueryResponse> AccessSparkApplicationSqlQueryAsync(AccessSparkApplicationSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationSqlQueryRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationSqlQuery.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSparkApplicationSqlSparkPlanGraphResponse AccessSparkApplicationSqlSparkPlanGraph(AccessSparkApplicationSqlSparkPlanGraphRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationSqlSparkPlanGraphRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationSqlSparkPlanGraph.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSparkApplicationSqlSparkPlanGraphResponse> AccessSparkApplicationSqlSparkPlanGraphAsync(AccessSparkApplicationSqlSparkPlanGraphRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationSqlSparkPlanGraphRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationSqlSparkPlanGraph.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSparkApplicationStageRddOperationGraphResponse AccessSparkApplicationStageRddOperationGraph(AccessSparkApplicationStageRddOperationGraphRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationStageRddOperationGraphRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationStageRddOperationGraph.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSparkApplicationStageRddOperationGraphResponse> AccessSparkApplicationStageRddOperationGraphAsync(AccessSparkApplicationStageRddOperationGraphRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationStageRddOperationGraphRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationStageRddOperationGraph.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSparkApplicationEnvironmentInfoResponse AccessSparkApplicationEnvironmentInfo(AccessSparkApplicationEnvironmentInfoRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationEnvironmentInfoRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationEnvironmentInfo.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSparkApplicationEnvironmentInfoResponse> AccessSparkApplicationEnvironmentInfoAsync(AccessSparkApplicationEnvironmentInfoRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationEnvironmentInfoRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationEnvironmentInfo.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override SummarizeSparkApplicationJobsResponse SummarizeSparkApplicationJobs(SummarizeSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSparkApplicationJobsRequest(ref request, ref callSettings);
            return _callSummarizeSparkApplicationJobs.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<SummarizeSparkApplicationJobsResponse> SummarizeSparkApplicationJobsAsync(SummarizeSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSparkApplicationJobsRequest(ref request, ref callSettings);
            return _callSummarizeSparkApplicationJobs.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override SummarizeSparkApplicationStagesResponse SummarizeSparkApplicationStages(SummarizeSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSparkApplicationStagesRequest(ref request, ref callSettings);
            return _callSummarizeSparkApplicationStages.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<SummarizeSparkApplicationStagesResponse> SummarizeSparkApplicationStagesAsync(SummarizeSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSparkApplicationStagesRequest(ref request, ref callSettings);
            return _callSummarizeSparkApplicationStages.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override SummarizeSparkApplicationStageAttemptTasksResponse SummarizeSparkApplicationStageAttemptTasks(SummarizeSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSparkApplicationStageAttemptTasksRequest(ref request, ref callSettings);
            return _callSummarizeSparkApplicationStageAttemptTasks.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<SummarizeSparkApplicationStageAttemptTasksResponse> SummarizeSparkApplicationStageAttemptTasksAsync(SummarizeSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSparkApplicationStageAttemptTasksRequest(ref request, ref callSettings);
            return _callSummarizeSparkApplicationStageAttemptTasks.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override SummarizeSparkApplicationExecutorsResponse SummarizeSparkApplicationExecutors(SummarizeSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSparkApplicationExecutorsRequest(ref request, ref callSettings);
            return _callSummarizeSparkApplicationExecutors.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<SummarizeSparkApplicationExecutorsResponse> SummarizeSparkApplicationExecutorsAsync(SummarizeSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSparkApplicationExecutorsRequest(ref request, ref callSettings);
            return _callSummarizeSparkApplicationExecutors.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSparkApplicationNativeSqlQueries(SearchSparkApplicationNativeSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationNativeSqlQueriesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSparkApplicationNativeSqlQueriesRequest, SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData>(_callSearchSparkApplicationNativeSqlQueries, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSparkApplicationNativeSqlQueriesAsync(SearchSparkApplicationNativeSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSparkApplicationNativeSqlQueriesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSparkApplicationNativeSqlQueriesRequest, SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData>(_callSearchSparkApplicationNativeSqlQueries, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSparkApplicationNativeSqlQueryResponse AccessSparkApplicationNativeSqlQuery(AccessSparkApplicationNativeSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationNativeSqlQueryRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationNativeSqlQuery.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSparkApplicationNativeSqlQueryResponse> AccessSparkApplicationNativeSqlQueryAsync(AccessSparkApplicationNativeSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationNativeSqlQueryRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationNativeSqlQuery.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain build data for Native Job
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSparkApplicationNativeBuildInfoResponse AccessSparkApplicationNativeBuildInfo(AccessSparkApplicationNativeBuildInfoRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationNativeBuildInfoRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationNativeBuildInfo.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain build data for Native Job
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSparkApplicationNativeBuildInfoResponse> AccessSparkApplicationNativeBuildInfoAsync(AccessSparkApplicationNativeBuildInfoRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSparkApplicationNativeBuildInfoRequest(ref request, ref callSettings);
            return _callAccessSparkApplicationNativeBuildInfo.Async(request, callSettings);
        }
    }

    public partial class ListBatchesRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSparkApplicationsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSparkApplicationJobsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSparkApplicationStagesRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSparkApplicationStageAttemptsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSparkApplicationStageAttemptTasksRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSparkApplicationExecutorsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSparkApplicationExecutorStageSummaryRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSparkApplicationSqlQueriesRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSparkApplicationNativeSqlQueriesRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListBatchesResponse : gaxgrpc::IPageResponse<Batch>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<Batch> GetEnumerator() => Batches.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSparkApplicationsResponse : gaxgrpc::IPageResponse<SparkApplication>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<SparkApplication> GetEnumerator() => SparkApplications.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSparkApplicationJobsResponse : gaxgrpc::IPageResponse<JobData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<JobData> GetEnumerator() => SparkApplicationJobs.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSparkApplicationStagesResponse : gaxgrpc::IPageResponse<StageData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<StageData> GetEnumerator() => SparkApplicationStages.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSparkApplicationStageAttemptsResponse : gaxgrpc::IPageResponse<StageData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<StageData> GetEnumerator() => SparkApplicationStageAttempts.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSparkApplicationStageAttemptTasksResponse : gaxgrpc::IPageResponse<TaskData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<TaskData> GetEnumerator() => SparkApplicationStageAttemptTasks.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSparkApplicationExecutorsResponse : gaxgrpc::IPageResponse<ExecutorSummary>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<ExecutorSummary> GetEnumerator() => SparkApplicationExecutors.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSparkApplicationExecutorStageSummaryResponse : gaxgrpc::IPageResponse<ExecutorStageSummary>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<ExecutorStageSummary> GetEnumerator() => SparkApplicationStageExecutors.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSparkApplicationSqlQueriesResponse : gaxgrpc::IPageResponse<SqlExecutionUiData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<SqlExecutionUiData> GetEnumerator() => SparkApplicationSqlQueries.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSparkApplicationNativeSqlQueriesResponse : gaxgrpc::IPageResponse<NativeSqlExecutionUiData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<NativeSqlExecutionUiData> GetEnumerator() =>
            SparkApplicationNativeSqlQueries.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public static partial class BatchController
    {
        public partial class BatchControllerClient
        {
            /// <summary>
            /// Creates a new instance of <see cref="lro::Operations.OperationsClient"/> using the same call invoker as
            /// this client.
            /// </summary>
            /// <returns>A new Operations client for the same target as this client.</returns>
            public virtual lro::Operations.OperationsClient CreateOperationsClient() =>
                new lro::Operations.OperationsClient(CallInvoker);
        }
    }

    public static partial class BatchController
    {
        public partial class BatchControllerClient
        {
            /// <summary>
            /// Creates a new instance of <see cref="gciv::IAMPolicy.IAMPolicyClient"/> using the same call invoker as
            /// this client.
            /// </summary>
            /// <returns>
            /// A new <see cref="gciv::IAMPolicy.IAMPolicyClient"/> for the same target as this client.
            /// </returns>
            public virtual gciv::IAMPolicy.IAMPolicyClient CreateIAMPolicyClient() =>
                new gciv::IAMPolicy.IAMPolicyClient(CallInvoker);
        }
    }
}
