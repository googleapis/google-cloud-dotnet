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

namespace Google.Cloud.Dataproc.V1
{
    /// <summary>Settings for <see cref="SessionControllerClient"/> instances.</summary>
    public sealed partial class SessionControllerSettings : gaxgrpc::ServiceSettingsBase
    {
        /// <summary>Get a new instance of the default <see cref="SessionControllerSettings"/>.</summary>
        /// <returns>A new instance of the default <see cref="SessionControllerSettings"/>.</returns>
        public static SessionControllerSettings GetDefault() => new SessionControllerSettings();

        /// <summary>Constructs a new <see cref="SessionControllerSettings"/> object with default settings.</summary>
        public SessionControllerSettings()
        {
        }

        private SessionControllerSettings(SessionControllerSettings existing) : base(existing)
        {
            gax::GaxPreconditions.CheckNotNull(existing, nameof(existing));
            CreateSessionSettings = existing.CreateSessionSettings;
            CreateSessionOperationsSettings = existing.CreateSessionOperationsSettings.Clone();
            GetSessionSettings = existing.GetSessionSettings;
            ListSessionsSettings = existing.ListSessionsSettings;
            TerminateSessionSettings = existing.TerminateSessionSettings;
            TerminateSessionOperationsSettings = existing.TerminateSessionOperationsSettings.Clone();
            DeleteSessionSettings = existing.DeleteSessionSettings;
            DeleteSessionOperationsSettings = existing.DeleteSessionOperationsSettings.Clone();
            SearchSessionSparkApplicationsSettings = existing.SearchSessionSparkApplicationsSettings;
            AccessSessionSparkApplicationSettings = existing.AccessSessionSparkApplicationSettings;
            SearchSessionSparkApplicationJobsSettings = existing.SearchSessionSparkApplicationJobsSettings;
            AccessSessionSparkApplicationJobSettings = existing.AccessSessionSparkApplicationJobSettings;
            SearchSessionSparkApplicationStagesSettings = existing.SearchSessionSparkApplicationStagesSettings;
            SearchSessionSparkApplicationStageAttemptsSettings = existing.SearchSessionSparkApplicationStageAttemptsSettings;
            AccessSessionSparkApplicationStageAttemptSettings = existing.AccessSessionSparkApplicationStageAttemptSettings;
            SearchSessionSparkApplicationStageAttemptTasksSettings = existing.SearchSessionSparkApplicationStageAttemptTasksSettings;
            SearchSessionSparkApplicationExecutorsSettings = existing.SearchSessionSparkApplicationExecutorsSettings;
            SearchSessionSparkApplicationExecutorStageSummarySettings = existing.SearchSessionSparkApplicationExecutorStageSummarySettings;
            SearchSessionSparkApplicationSqlQueriesSettings = existing.SearchSessionSparkApplicationSqlQueriesSettings;
            AccessSessionSparkApplicationSqlQuerySettings = existing.AccessSessionSparkApplicationSqlQuerySettings;
            AccessSessionSparkApplicationSqlSparkPlanGraphSettings = existing.AccessSessionSparkApplicationSqlSparkPlanGraphSettings;
            AccessSessionSparkApplicationStageRddOperationGraphSettings = existing.AccessSessionSparkApplicationStageRddOperationGraphSettings;
            AccessSessionSparkApplicationEnvironmentInfoSettings = existing.AccessSessionSparkApplicationEnvironmentInfoSettings;
            SummarizeSessionSparkApplicationJobsSettings = existing.SummarizeSessionSparkApplicationJobsSettings;
            SummarizeSessionSparkApplicationStagesSettings = existing.SummarizeSessionSparkApplicationStagesSettings;
            SummarizeSessionSparkApplicationStageAttemptTasksSettings = existing.SummarizeSessionSparkApplicationStageAttemptTasksSettings;
            SummarizeSessionSparkApplicationExecutorsSettings = existing.SummarizeSessionSparkApplicationExecutorsSettings;
            SearchSessionSparkApplicationNativeSqlQueriesSettings = existing.SearchSessionSparkApplicationNativeSqlQueriesSettings;
            AccessSessionSparkApplicationNativeSqlQuerySettings = existing.AccessSessionSparkApplicationNativeSqlQuerySettings;
            AccessSessionSparkApplicationNativeBuildInfoSettings = existing.AccessSessionSparkApplicationNativeBuildInfoSettings;
            IAMPolicySettings = existing.IAMPolicySettings;
            OnCopy(existing);
        }

        partial void OnCopy(SessionControllerSettings existing);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.CreateSession</c> and <c>SessionControllerClient.CreateSessionAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings CreateSessionSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// Long Running Operation settings for calls to <c>SessionControllerClient.CreateSession</c> and
        /// <c>SessionControllerClient.CreateSessionAsync</c>.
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
        public lro::OperationsSettings CreateSessionOperationsSettings { get; set; } = new lro::OperationsSettings
        {
            DefaultPollSettings = new gax::PollSettings(gax::Expiration.FromTimeout(sys::TimeSpan.FromHours(24)), sys::TimeSpan.FromSeconds(20), 1.5, sys::TimeSpan.FromSeconds(45)),
        };

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.GetSession</c> and <c>SessionControllerClient.GetSessionAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings GetSessionSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.ListSessions</c> and <c>SessionControllerClient.ListSessionsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings ListSessionsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.TerminateSession</c> and <c>SessionControllerClient.TerminateSessionAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings TerminateSessionSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// Long Running Operation settings for calls to <c>SessionControllerClient.TerminateSession</c> and
        /// <c>SessionControllerClient.TerminateSessionAsync</c>.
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
        public lro::OperationsSettings TerminateSessionOperationsSettings { get; set; } = new lro::OperationsSettings
        {
            DefaultPollSettings = new gax::PollSettings(gax::Expiration.FromTimeout(sys::TimeSpan.FromHours(24)), sys::TimeSpan.FromSeconds(20), 1.5, sys::TimeSpan.FromSeconds(45)),
        };

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.DeleteSession</c> and <c>SessionControllerClient.DeleteSessionAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings DeleteSessionSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// Long Running Operation settings for calls to <c>SessionControllerClient.DeleteSession</c> and
        /// <c>SessionControllerClient.DeleteSessionAsync</c>.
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
        public lro::OperationsSettings DeleteSessionOperationsSettings { get; set; } = new lro::OperationsSettings
        {
            DefaultPollSettings = new gax::PollSettings(gax::Expiration.FromTimeout(sys::TimeSpan.FromHours(24)), sys::TimeSpan.FromSeconds(20), 1.5, sys::TimeSpan.FromSeconds(45)),
        };

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SearchSessionSparkApplications</c> and
        /// <c>SessionControllerClient.SearchSessionSparkApplicationsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSessionSparkApplicationsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.AccessSessionSparkApplication</c> and
        /// <c>SessionControllerClient.AccessSessionSparkApplicationAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSessionSparkApplicationSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SearchSessionSparkApplicationJobs</c> and
        /// <c>SessionControllerClient.SearchSessionSparkApplicationJobsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSessionSparkApplicationJobsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.AccessSessionSparkApplicationJob</c> and
        /// <c>SessionControllerClient.AccessSessionSparkApplicationJobAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSessionSparkApplicationJobSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SearchSessionSparkApplicationStages</c> and
        /// <c>SessionControllerClient.SearchSessionSparkApplicationStagesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSessionSparkApplicationStagesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SearchSessionSparkApplicationStageAttempts</c> and
        /// <c>SessionControllerClient.SearchSessionSparkApplicationStageAttemptsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSessionSparkApplicationStageAttemptsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.AccessSessionSparkApplicationStageAttempt</c> and
        /// <c>SessionControllerClient.AccessSessionSparkApplicationStageAttemptAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSessionSparkApplicationStageAttemptSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SearchSessionSparkApplicationStageAttemptTasks</c> and
        /// <c>SessionControllerClient.SearchSessionSparkApplicationStageAttemptTasksAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSessionSparkApplicationStageAttemptTasksSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SearchSessionSparkApplicationExecutors</c> and
        /// <c>SessionControllerClient.SearchSessionSparkApplicationExecutorsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSessionSparkApplicationExecutorsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SearchSessionSparkApplicationExecutorStageSummary</c> and
        /// <c>SessionControllerClient.SearchSessionSparkApplicationExecutorStageSummaryAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSessionSparkApplicationExecutorStageSummarySettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SearchSessionSparkApplicationSqlQueries</c> and
        /// <c>SessionControllerClient.SearchSessionSparkApplicationSqlQueriesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSessionSparkApplicationSqlQueriesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.AccessSessionSparkApplicationSqlQuery</c> and
        /// <c>SessionControllerClient.AccessSessionSparkApplicationSqlQueryAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSessionSparkApplicationSqlQuerySettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.AccessSessionSparkApplicationSqlSparkPlanGraph</c> and
        /// <c>SessionControllerClient.AccessSessionSparkApplicationSqlSparkPlanGraphAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSessionSparkApplicationSqlSparkPlanGraphSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.AccessSessionSparkApplicationStageRddOperationGraph</c> and
        /// <c>SessionControllerClient.AccessSessionSparkApplicationStageRddOperationGraphAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSessionSparkApplicationStageRddOperationGraphSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.AccessSessionSparkApplicationEnvironmentInfo</c> and
        /// <c>SessionControllerClient.AccessSessionSparkApplicationEnvironmentInfoAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSessionSparkApplicationEnvironmentInfoSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SummarizeSessionSparkApplicationJobs</c> and
        /// <c>SessionControllerClient.SummarizeSessionSparkApplicationJobsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SummarizeSessionSparkApplicationJobsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SummarizeSessionSparkApplicationStages</c> and
        /// <c>SessionControllerClient.SummarizeSessionSparkApplicationStagesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SummarizeSessionSparkApplicationStagesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SummarizeSessionSparkApplicationStageAttemptTasks</c> and
        /// <c>SessionControllerClient.SummarizeSessionSparkApplicationStageAttemptTasksAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SummarizeSessionSparkApplicationStageAttemptTasksSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SummarizeSessionSparkApplicationExecutors</c> and
        /// <c>SessionControllerClient.SummarizeSessionSparkApplicationExecutorsAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SummarizeSessionSparkApplicationExecutorsSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.SearchSessionSparkApplicationNativeSqlQueries</c> and
        /// <c>SessionControllerClient.SearchSessionSparkApplicationNativeSqlQueriesAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings SearchSessionSparkApplicationNativeSqlQueriesSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.AccessSessionSparkApplicationNativeSqlQuery</c> and
        /// <c>SessionControllerClient.AccessSessionSparkApplicationNativeSqlQueryAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSessionSparkApplicationNativeSqlQuerySettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// <see cref="gaxgrpc::CallSettings"/> for synchronous and asynchronous calls to
        /// <c>SessionControllerClient.AccessSessionSparkApplicationNativeBuildInfo</c> and
        /// <c>SessionControllerClient.AccessSessionSparkApplicationNativeBuildInfoAsync</c>.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This call will not be retried.</description></item>
        /// <item><description>No timeout is applied.</description></item>
        /// </list>
        /// </remarks>
        public gaxgrpc::CallSettings AccessSessionSparkApplicationNativeBuildInfoSettings { get; set; } = gaxgrpc::CallSettings.FromExpiration(gax::Expiration.None);

        /// <summary>
        /// The settings to use for the <see cref="gciv::IAMPolicyClient"/> associated with the client.
        /// </summary>
        public gciv::IAMPolicySettings IAMPolicySettings { get; set; } = gciv::IAMPolicySettings.GetDefault();

        /// <summary>Creates a deep clone of this object, with all the same property values.</summary>
        /// <returns>A deep clone of this <see cref="SessionControllerSettings"/> object.</returns>
        public SessionControllerSettings Clone() => new SessionControllerSettings(this);
    }

    /// <summary>
    /// Builder class for <see cref="SessionControllerClient"/> to provide simple configuration of credentials, endpoint
    /// etc.
    /// </summary>
    public sealed partial class SessionControllerClientBuilder : gaxgrpc::ClientBuilderBase<SessionControllerClient>
    {
        /// <summary>The settings to use for RPCs, or <c>null</c> for the default settings.</summary>
        public SessionControllerSettings Settings { get; set; }

        /// <summary>Creates a new builder with default settings.</summary>
        public SessionControllerClientBuilder() : base(SessionControllerClient.ServiceMetadata)
        {
        }

        partial void InterceptBuild(ref SessionControllerClient client);

        partial void InterceptBuildAsync(st::CancellationToken cancellationToken, ref stt::Task<SessionControllerClient> task);

        /// <summary>Builds the resulting client.</summary>
        public override SessionControllerClient Build()
        {
            SessionControllerClient client = null;
            InterceptBuild(ref client);
            return client ?? BuildImpl();
        }

        /// <summary>Builds the resulting client asynchronously.</summary>
        public override stt::Task<SessionControllerClient> BuildAsync(st::CancellationToken cancellationToken = default)
        {
            stt::Task<SessionControllerClient> task = null;
            InterceptBuildAsync(cancellationToken, ref task);
            return task ?? BuildAsyncImpl(cancellationToken);
        }

        private SessionControllerClient BuildImpl()
        {
            Validate();
            grpccore::CallInvoker callInvoker = CreateCallInvoker();
            return SessionControllerClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        private async stt::Task<SessionControllerClient> BuildAsyncImpl(st::CancellationToken cancellationToken)
        {
            Validate();
            grpccore::CallInvoker callInvoker = await CreateCallInvokerAsync(cancellationToken).ConfigureAwait(false);
            return SessionControllerClient.Create(callInvoker, GetEffectiveSettings(Settings?.Clone()), Logger);
        }

        /// <summary>Returns the channel pool to use when no other options are specified.</summary>
        protected override gaxgrpc::ChannelPool GetChannelPool() => SessionControllerClient.ChannelPool;
    }

    /// <summary>SessionController client wrapper, for convenient use.</summary>
    /// <remarks>
    /// The `SessionController` provides methods to manage interactive sessions.
    /// </remarks>
    public abstract partial class SessionControllerClient
    {
        /// <summary>
        /// The default endpoint for the SessionController service, which is a host of "dataproc.googleapis.com" and a
        /// port of 443.
        /// </summary>
        public static string DefaultEndpoint { get; } = "dataproc.googleapis.com:443";

        /// <summary>The default SessionController scopes.</summary>
        /// <remarks>
        /// The default SessionController scopes are:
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
        public static gaxgrpc::ServiceMetadata ServiceMetadata { get; } = new gaxgrpc::ServiceMetadata(SessionController.Descriptor, DefaultEndpoint, DefaultScopes, true, gax::ApiTransports.Grpc | gax::ApiTransports.Rest, PackageApiMetadata.ApiMetadata);

        internal static gaxgrpc::ChannelPool ChannelPool { get; } = new gaxgrpc::ChannelPool(ServiceMetadata);

        /// <summary>
        /// Asynchronously creates a <see cref="SessionControllerClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="SessionControllerClientBuilder"/>.
        /// </summary>
        /// <param name="cancellationToken">
        /// The <see cref="st::CancellationToken"/> to use while creating the client.
        /// </param>
        /// <returns>The task representing the created <see cref="SessionControllerClient"/>.</returns>
        public static stt::Task<SessionControllerClient> CreateAsync(st::CancellationToken cancellationToken = default) =>
            new SessionControllerClientBuilder().BuildAsync(cancellationToken);

        /// <summary>
        /// Synchronously creates a <see cref="SessionControllerClient"/> using the default credentials, endpoint and
        /// settings. To specify custom credentials or other settings, use <see cref="SessionControllerClientBuilder"/>.
        /// </summary>
        /// <returns>The created <see cref="SessionControllerClient"/>.</returns>
        public static SessionControllerClient Create() => new SessionControllerClientBuilder().Build();

        /// <summary>
        /// Creates a <see cref="SessionControllerClient"/> which uses the specified call invoker for remote operations.
        /// </summary>
        /// <param name="callInvoker">
        /// The <see cref="grpccore::CallInvoker"/> for remote operations. Must not be null.
        /// </param>
        /// <param name="settings">Optional <see cref="SessionControllerSettings"/>.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/>.</param>
        /// <returns>The created <see cref="SessionControllerClient"/>.</returns>
        internal static SessionControllerClient Create(grpccore::CallInvoker callInvoker, SessionControllerSettings settings = null, mel::ILogger logger = null)
        {
            gax::GaxPreconditions.CheckNotNull(callInvoker, nameof(callInvoker));
            grpcinter::Interceptor interceptor = settings?.Interceptor;
            if (interceptor != null)
            {
                callInvoker = grpcinter::CallInvokerExtensions.Intercept(callInvoker, interceptor);
            }
            SessionController.SessionControllerClient grpcClient = new SessionController.SessionControllerClient(callInvoker);
            return new SessionControllerClientImpl(grpcClient, settings, logger);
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

        /// <summary>The underlying gRPC SessionController client</summary>
        public virtual SessionController.SessionControllerClient GrpcClient => throw new sys::NotImplementedException();

        /// <summary>The <see cref="gciv::IAMPolicyClient"/> associated with this client.</summary>
        public virtual gciv::IAMPolicyClient IAMPolicyClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Create an interactive session asynchronously.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> CreateSession(CreateSessionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Create an interactive session asynchronously.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> CreateSessionAsync(CreateSessionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Create an interactive session asynchronously.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> CreateSessionAsync(CreateSessionRequest request, st::CancellationToken cancellationToken) =>
            CreateSessionAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>The long-running operations client for <c>CreateSession</c>.</summary>
        public virtual lro::OperationsClient CreateSessionOperationsClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Poll an operation once, using an <c>operationName</c> from a previous invocation of <c>CreateSession</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The result of polling the operation.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> PollOnceCreateSession(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<Session, SessionOperationMetadata>.PollOnceFromName(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), CreateSessionOperationsClient, callSettings);

        /// <summary>
        /// Asynchronously poll an operation once, using an <c>operationName</c> from a previous invocation of
        /// <c>CreateSession</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A task representing the result of polling the operation.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> PollOnceCreateSessionAsync(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<Session, SessionOperationMetadata>.PollOnceFromNameAsync(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), CreateSessionOperationsClient, callSettings);

        /// <summary>
        /// Create an interactive session asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this session will be created.
        /// </param>
        /// <param name="session">
        /// Required. The interactive session to create.
        /// </param>
        /// <param name="sessionId">
        /// Required. The ID to use for the session, which becomes the final component
        /// of the session's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters
        /// are /[a-z][0-9]-/.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> CreateSession(string parent, Session session, string sessionId, gaxgrpc::CallSettings callSettings = null) =>
            CreateSession(new CreateSessionRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Session = gax::GaxPreconditions.CheckNotNull(session, nameof(session)),
                SessionId = gax::GaxPreconditions.CheckNotNullOrEmpty(sessionId, nameof(sessionId)),
            }, callSettings);

        /// <summary>
        /// Create an interactive session asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this session will be created.
        /// </param>
        /// <param name="session">
        /// Required. The interactive session to create.
        /// </param>
        /// <param name="sessionId">
        /// Required. The ID to use for the session, which becomes the final component
        /// of the session's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters
        /// are /[a-z][0-9]-/.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> CreateSessionAsync(string parent, Session session, string sessionId, gaxgrpc::CallSettings callSettings = null) =>
            CreateSessionAsync(new CreateSessionRequest
            {
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
                Session = gax::GaxPreconditions.CheckNotNull(session, nameof(session)),
                SessionId = gax::GaxPreconditions.CheckNotNullOrEmpty(sessionId, nameof(sessionId)),
            }, callSettings);

        /// <summary>
        /// Create an interactive session asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this session will be created.
        /// </param>
        /// <param name="session">
        /// Required. The interactive session to create.
        /// </param>
        /// <param name="sessionId">
        /// Required. The ID to use for the session, which becomes the final component
        /// of the session's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters
        /// are /[a-z][0-9]-/.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> CreateSessionAsync(string parent, Session session, string sessionId, st::CancellationToken cancellationToken) =>
            CreateSessionAsync(parent, session, sessionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Create an interactive session asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this session will be created.
        /// </param>
        /// <param name="session">
        /// Required. The interactive session to create.
        /// </param>
        /// <param name="sessionId">
        /// Required. The ID to use for the session, which becomes the final component
        /// of the session's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters
        /// are /[a-z][0-9]-/.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> CreateSession(gagr::LocationName parent, Session session, string sessionId, gaxgrpc::CallSettings callSettings = null) =>
            CreateSession(new CreateSessionRequest
            {
                ParentAsLocationName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Session = gax::GaxPreconditions.CheckNotNull(session, nameof(session)),
                SessionId = gax::GaxPreconditions.CheckNotNullOrEmpty(sessionId, nameof(sessionId)),
            }, callSettings);

        /// <summary>
        /// Create an interactive session asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this session will be created.
        /// </param>
        /// <param name="session">
        /// Required. The interactive session to create.
        /// </param>
        /// <param name="sessionId">
        /// Required. The ID to use for the session, which becomes the final component
        /// of the session's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters
        /// are /[a-z][0-9]-/.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> CreateSessionAsync(gagr::LocationName parent, Session session, string sessionId, gaxgrpc::CallSettings callSettings = null) =>
            CreateSessionAsync(new CreateSessionRequest
            {
                ParentAsLocationName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                Session = gax::GaxPreconditions.CheckNotNull(session, nameof(session)),
                SessionId = gax::GaxPreconditions.CheckNotNullOrEmpty(sessionId, nameof(sessionId)),
            }, callSettings);

        /// <summary>
        /// Create an interactive session asynchronously.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent resource where this session will be created.
        /// </param>
        /// <param name="session">
        /// Required. The interactive session to create.
        /// </param>
        /// <param name="sessionId">
        /// Required. The ID to use for the session, which becomes the final component
        /// of the session's resource name.
        /// 
        /// This value must be 4-63 characters. Valid characters
        /// are /[a-z][0-9]-/.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> CreateSessionAsync(gagr::LocationName parent, Session session, string sessionId, st::CancellationToken cancellationToken) =>
            CreateSessionAsync(parent, session, sessionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets the resource representation for an interactive session.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Session GetSession(GetSessionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets the resource representation for an interactive session.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Session> GetSessionAsync(GetSessionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Gets the resource representation for an interactive session.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Session> GetSessionAsync(GetSessionRequest request, st::CancellationToken cancellationToken) =>
            GetSessionAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets the resource representation for an interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session to retrieve.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Session GetSession(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetSession(new GetSessionRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the resource representation for an interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session to retrieve.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Session> GetSessionAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            GetSessionAsync(new GetSessionRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the resource representation for an interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session to retrieve.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Session> GetSessionAsync(string name, st::CancellationToken cancellationToken) =>
            GetSessionAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Gets the resource representation for an interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session to retrieve.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual Session GetSession(SessionName name, gaxgrpc::CallSettings callSettings = null) =>
            GetSession(new GetSessionRequest
            {
                SessionName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the resource representation for an interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session to retrieve.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Session> GetSessionAsync(SessionName name, gaxgrpc::CallSettings callSettings = null) =>
            GetSessionAsync(new GetSessionRequest
            {
                SessionName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Gets the resource representation for an interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session to retrieve.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<Session> GetSessionAsync(SessionName name, st::CancellationToken cancellationToken) =>
            GetSessionAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Lists interactive sessions.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="Session"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListSessionsResponse, Session> ListSessions(ListSessionsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists interactive sessions.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="Session"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListSessionsResponse, Session> ListSessionsAsync(ListSessionsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Lists interactive sessions.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of sessions.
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
        /// <returns>A pageable sequence of <see cref="Session"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListSessionsResponse, Session> ListSessions(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListSessionsRequest request = new ListSessionsRequest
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
            return ListSessions(request, callSettings);
        }

        /// <summary>
        /// Lists interactive sessions.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of sessions.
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
        /// <returns>A pageable asynchronous sequence of <see cref="Session"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListSessionsResponse, Session> ListSessionsAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListSessionsRequest request = new ListSessionsRequest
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
            return ListSessionsAsync(request, callSettings);
        }

        /// <summary>
        /// Lists interactive sessions.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of sessions.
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
        /// <returns>A pageable sequence of <see cref="Session"/> resources.</returns>
        public virtual gax::PagedEnumerable<ListSessionsResponse, Session> ListSessions(gagr::LocationName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListSessionsRequest request = new ListSessionsRequest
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
            return ListSessions(request, callSettings);
        }

        /// <summary>
        /// Lists interactive sessions.
        /// </summary>
        /// <param name="parent">
        /// Required. The parent, which owns this collection of sessions.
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
        /// <returns>A pageable asynchronous sequence of <see cref="Session"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<ListSessionsResponse, Session> ListSessionsAsync(gagr::LocationName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            ListSessionsRequest request = new ListSessionsRequest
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
            return ListSessionsAsync(request, callSettings);
        }

        /// <summary>
        /// Terminates the interactive session.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> TerminateSession(TerminateSessionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Terminates the interactive session.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> TerminateSessionAsync(TerminateSessionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Terminates the interactive session.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> TerminateSessionAsync(TerminateSessionRequest request, st::CancellationToken cancellationToken) =>
            TerminateSessionAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>The long-running operations client for <c>TerminateSession</c>.</summary>
        public virtual lro::OperationsClient TerminateSessionOperationsClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Poll an operation once, using an <c>operationName</c> from a previous invocation of <c>TerminateSession</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The result of polling the operation.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> PollOnceTerminateSession(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<Session, SessionOperationMetadata>.PollOnceFromName(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), TerminateSessionOperationsClient, callSettings);

        /// <summary>
        /// Asynchronously poll an operation once, using an <c>operationName</c> from a previous invocation of
        /// <c>TerminateSession</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A task representing the result of polling the operation.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> PollOnceTerminateSessionAsync(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<Session, SessionOperationMetadata>.PollOnceFromNameAsync(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), TerminateSessionOperationsClient, callSettings);

        /// <summary>
        /// Terminates the interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to terminate.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> TerminateSession(string name, gaxgrpc::CallSettings callSettings = null) =>
            TerminateSession(new TerminateSessionRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Terminates the interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to terminate.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> TerminateSessionAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            TerminateSessionAsync(new TerminateSessionRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Terminates the interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to terminate.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> TerminateSessionAsync(string name, st::CancellationToken cancellationToken) =>
            TerminateSessionAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Terminates the interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to terminate.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> TerminateSession(SessionName name, gaxgrpc::CallSettings callSettings = null) =>
            TerminateSession(new TerminateSessionRequest
            {
                SessionName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Terminates the interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to terminate.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> TerminateSessionAsync(SessionName name, gaxgrpc::CallSettings callSettings = null) =>
            TerminateSessionAsync(new TerminateSessionRequest
            {
                SessionName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Terminates the interactive session.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to terminate.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> TerminateSessionAsync(SessionName name, st::CancellationToken cancellationToken) =>
            TerminateSessionAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deletes the interactive session resource. If the session is not in terminal
        /// state, it is terminated, and then deleted.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> DeleteSession(DeleteSessionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deletes the interactive session resource. If the session is not in terminal
        /// state, it is terminated, and then deleted.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> DeleteSessionAsync(DeleteSessionRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Deletes the interactive session resource. If the session is not in terminal
        /// state, it is terminated, and then deleted.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> DeleteSessionAsync(DeleteSessionRequest request, st::CancellationToken cancellationToken) =>
            DeleteSessionAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>The long-running operations client for <c>DeleteSession</c>.</summary>
        public virtual lro::OperationsClient DeleteSessionOperationsClient => throw new sys::NotImplementedException();

        /// <summary>
        /// Poll an operation once, using an <c>operationName</c> from a previous invocation of <c>DeleteSession</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The result of polling the operation.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> PollOnceDeleteSession(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<Session, SessionOperationMetadata>.PollOnceFromName(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), DeleteSessionOperationsClient, callSettings);

        /// <summary>
        /// Asynchronously poll an operation once, using an <c>operationName</c> from a previous invocation of
        /// <c>DeleteSession</c>.
        /// </summary>
        /// <param name="operationName">
        /// The name of a previously invoked operation. Must not be <c>null</c> or empty.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A task representing the result of polling the operation.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> PollOnceDeleteSessionAsync(string operationName, gaxgrpc::CallSettings callSettings = null) =>
            lro::Operation<Session, SessionOperationMetadata>.PollOnceFromNameAsync(gax::GaxPreconditions.CheckNotNullOrEmpty(operationName, nameof(operationName)), DeleteSessionOperationsClient, callSettings);

        /// <summary>
        /// Deletes the interactive session resource. If the session is not in terminal
        /// state, it is terminated, and then deleted.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to delete.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> DeleteSession(string name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteSession(new DeleteSessionRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the interactive session resource. If the session is not in terminal
        /// state, it is terminated, and then deleted.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to delete.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> DeleteSessionAsync(string name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteSessionAsync(new DeleteSessionRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the interactive session resource. If the session is not in terminal
        /// state, it is terminated, and then deleted.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to delete.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> DeleteSessionAsync(string name, st::CancellationToken cancellationToken) =>
            DeleteSessionAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Deletes the interactive session resource. If the session is not in terminal
        /// state, it is terminated, and then deleted.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to delete.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual lro::Operation<Session, SessionOperationMetadata> DeleteSession(SessionName name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteSession(new DeleteSessionRequest
            {
                SessionName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the interactive session resource. If the session is not in terminal
        /// state, it is terminated, and then deleted.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to delete.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> DeleteSessionAsync(SessionName name, gaxgrpc::CallSettings callSettings = null) =>
            DeleteSessionAsync(new DeleteSessionRequest
            {
                SessionName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
            }, callSettings);

        /// <summary>
        /// Deletes the interactive session resource. If the session is not in terminal
        /// state, it is terminated, and then deleted.
        /// </summary>
        /// <param name="name">
        /// Required. The name of the session resource to delete.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<lro::Operation<Session, SessionOperationMetadata>> DeleteSessionAsync(SessionName name, st::CancellationToken cancellationToken) =>
            DeleteSessionAsync(name, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a session
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SparkApplication"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> SearchSessionSparkApplications(SearchSessionSparkApplicationsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a session
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SparkApplication"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> SearchSessionSparkApplicationsAsync(SearchSessionSparkApplicationsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a session
        /// </summary>
        /// <param name="parent">
        /// Required. The fully qualified name of the session to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID"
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> SearchSessionSparkApplications(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationsRequest request = new SearchSessionSparkApplicationsRequest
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
            return SearchSessionSparkApplications(request, callSettings);
        }

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a session
        /// </summary>
        /// <param name="parent">
        /// Required. The fully qualified name of the session to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID"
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> SearchSessionSparkApplicationsAsync(string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationsRequest request = new SearchSessionSparkApplicationsRequest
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
            return SearchSessionSparkApplicationsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a session
        /// </summary>
        /// <param name="parent">
        /// Required. The fully qualified name of the session to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID"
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> SearchSessionSparkApplications(SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationsRequest request = new SearchSessionSparkApplicationsRequest
            {
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplications(request, callSettings);
        }

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a session
        /// </summary>
        /// <param name="parent">
        /// Required. The fully qualified name of the session to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID"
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> SearchSessionSparkApplicationsAsync(SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationsRequest request = new SearchSessionSparkApplicationsRequest
            {
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplicationsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationResponse AccessSessionSparkApplication(AccessSessionSparkApplicationRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationResponse> AccessSessionSparkApplicationAsync(AccessSessionSparkApplicationRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationResponse> AccessSessionSparkApplicationAsync(AccessSessionSparkApplicationRequest request, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationResponse AccessSessionSparkApplication(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplication(new AccessSessionSparkApplicationRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationResponse> AccessSessionSparkApplicationAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationAsync(new AccessSessionSparkApplicationRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationResponse> AccessSessionSparkApplicationAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationResponse AccessSessionSparkApplication(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplication(new AccessSessionSparkApplicationRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationResponse> AccessSessionSparkApplicationAsync(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationAsync(new AccessSessionSparkApplicationRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationResponse> AccessSessionSparkApplicationAsync(SparkApplicationName name, SessionName parent, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="JobData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> SearchSessionSparkApplicationJobs(SearchSessionSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="JobData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> SearchSessionSparkApplicationJobsAsync(SearchSessionSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> SearchSessionSparkApplicationJobs(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationJobsRequest request = new SearchSessionSparkApplicationJobsRequest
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
            return SearchSessionSparkApplicationJobs(request, callSettings);
        }

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> SearchSessionSparkApplicationJobsAsync(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationJobsRequest request = new SearchSessionSparkApplicationJobsRequest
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
            return SearchSessionSparkApplicationJobsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> SearchSessionSparkApplicationJobs(SparkApplicationName name, SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationJobsRequest request = new SearchSessionSparkApplicationJobsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplicationJobs(request, callSettings);
        }

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> SearchSessionSparkApplicationJobsAsync(SparkApplicationName name, SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationJobsRequest request = new SearchSessionSparkApplicationJobsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplicationJobsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationJobResponse AccessSessionSparkApplicationJob(AccessSessionSparkApplicationJobRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationJobResponse> AccessSessionSparkApplicationJobAsync(AccessSessionSparkApplicationJobRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationJobResponse> AccessSessionSparkApplicationJobAsync(AccessSessionSparkApplicationJobRequest request, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationJobAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationJobResponse AccessSessionSparkApplicationJob(string name, string parent, long jobId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationJob(new AccessSessionSparkApplicationJobRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationJobResponse> AccessSessionSparkApplicationJobAsync(string name, string parent, long jobId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationJobAsync(new AccessSessionSparkApplicationJobRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationJobResponse> AccessSessionSparkApplicationJobAsync(string name, string parent, long jobId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationJobAsync(name, parent, jobId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationJobResponse AccessSessionSparkApplicationJob(SparkApplicationName name, SessionName parent, long jobId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationJob(new AccessSessionSparkApplicationJobRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                JobId = jobId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationJobResponse> AccessSessionSparkApplicationJobAsync(SparkApplicationName name, SessionName parent, long jobId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationJobAsync(new AccessSessionSparkApplicationJobRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                JobId = jobId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="jobId">
        /// Required. Job ID to fetch data for.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationJobResponse> AccessSessionSparkApplicationJobAsync(SparkApplicationName name, SessionName parent, long jobId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationJobAsync(name, parent, jobId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> SearchSessionSparkApplicationStages(SearchSessionSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> SearchSessionSparkApplicationStagesAsync(SearchSessionSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> SearchSessionSparkApplicationStages(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStagesRequest request = new SearchSessionSparkApplicationStagesRequest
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
            return SearchSessionSparkApplicationStages(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> SearchSessionSparkApplicationStagesAsync(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStagesRequest request = new SearchSessionSparkApplicationStagesRequest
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
            return SearchSessionSparkApplicationStagesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> SearchSessionSparkApplicationStages(SparkApplicationName name, SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStagesRequest request = new SearchSessionSparkApplicationStagesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplicationStages(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> SearchSessionSparkApplicationStagesAsync(SparkApplicationName name, SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStagesRequest request = new SearchSessionSparkApplicationStagesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplicationStagesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> SearchSessionSparkApplicationStageAttempts(SearchSessionSparkApplicationStageAttemptsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> SearchSessionSparkApplicationStageAttemptsAsync(SearchSessionSparkApplicationStageAttemptsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> SearchSessionSparkApplicationStageAttempts(string name, string parent, long stageId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStageAttemptsRequest request = new SearchSessionSparkApplicationStageAttemptsRequest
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
            return SearchSessionSparkApplicationStageAttempts(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> SearchSessionSparkApplicationStageAttemptsAsync(string name, string parent, long stageId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStageAttemptsRequest request = new SearchSessionSparkApplicationStageAttemptsRequest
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
            return SearchSessionSparkApplicationStageAttemptsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> SearchSessionSparkApplicationStageAttempts(SparkApplicationName name, SessionName parent, long stageId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStageAttemptsRequest request = new SearchSessionSparkApplicationStageAttemptsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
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
            return SearchSessionSparkApplicationStageAttempts(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> SearchSessionSparkApplicationStageAttemptsAsync(SparkApplicationName name, SessionName parent, long stageId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStageAttemptsRequest request = new SearchSessionSparkApplicationStageAttemptsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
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
            return SearchSessionSparkApplicationStageAttemptsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationStageAttemptResponse AccessSessionSparkApplicationStageAttempt(AccessSessionSparkApplicationStageAttemptRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageAttemptResponse> AccessSessionSparkApplicationStageAttemptAsync(AccessSessionSparkApplicationStageAttemptRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageAttemptResponse> AccessSessionSparkApplicationStageAttemptAsync(AccessSessionSparkApplicationStageAttemptRequest request, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationStageAttemptAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationStageAttemptResponse AccessSessionSparkApplicationStageAttempt(string name, string parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationStageAttempt(new AccessSessionSparkApplicationStageAttemptRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageAttemptResponse> AccessSessionSparkApplicationStageAttemptAsync(string name, string parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationStageAttemptAsync(new AccessSessionSparkApplicationStageAttemptRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageAttemptResponse> AccessSessionSparkApplicationStageAttemptAsync(string name, string parent, long stageId, int stageAttemptId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationStageAttemptAsync(name, parent, stageId, stageAttemptId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationStageAttemptResponse AccessSessionSparkApplicationStageAttempt(SparkApplicationName name, SessionName parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationStageAttempt(new AccessSessionSparkApplicationStageAttemptRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageAttemptResponse> AccessSessionSparkApplicationStageAttemptAsync(SparkApplicationName name, SessionName parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationStageAttemptAsync(new AccessSessionSparkApplicationStageAttemptRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageAttemptResponse> AccessSessionSparkApplicationStageAttemptAsync(SparkApplicationName name, SessionName parent, long stageId, int stageAttemptId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationStageAttemptAsync(name, parent, stageId, stageAttemptId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="TaskData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> SearchSessionSparkApplicationStageAttemptTasks(SearchSessionSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="TaskData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> SearchSessionSparkApplicationStageAttemptTasksAsync(SearchSessionSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> SearchSessionSparkApplicationStageAttemptTasks(string name, string parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStageAttemptTasksRequest request = new SearchSessionSparkApplicationStageAttemptTasksRequest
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
            return SearchSessionSparkApplicationStageAttemptTasks(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> SearchSessionSparkApplicationStageAttemptTasksAsync(string name, string parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStageAttemptTasksRequest request = new SearchSessionSparkApplicationStageAttemptTasksRequest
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
            return SearchSessionSparkApplicationStageAttemptTasksAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> SearchSessionSparkApplicationStageAttemptTasks(SparkApplicationName name, SessionName parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStageAttemptTasksRequest request = new SearchSessionSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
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
            return SearchSessionSparkApplicationStageAttemptTasks(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> SearchSessionSparkApplicationStageAttemptTasksAsync(SparkApplicationName name, SessionName parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationStageAttemptTasksRequest request = new SearchSessionSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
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
            return SearchSessionSparkApplicationStageAttemptTasksAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> SearchSessionSparkApplicationExecutors(SearchSessionSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> SearchSessionSparkApplicationExecutorsAsync(SearchSessionSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> SearchSessionSparkApplicationExecutors(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationExecutorsRequest request = new SearchSessionSparkApplicationExecutorsRequest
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
            return SearchSessionSparkApplicationExecutors(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> SearchSessionSparkApplicationExecutorsAsync(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationExecutorsRequest request = new SearchSessionSparkApplicationExecutorsRequest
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
            return SearchSessionSparkApplicationExecutorsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> SearchSessionSparkApplicationExecutors(SparkApplicationName name, SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationExecutorsRequest request = new SearchSessionSparkApplicationExecutorsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplicationExecutors(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> SearchSessionSparkApplicationExecutorsAsync(SparkApplicationName name, SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationExecutorsRequest request = new SearchSessionSparkApplicationExecutorsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplicationExecutorsAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSessionSparkApplicationExecutorStageSummary(SearchSessionSparkApplicationExecutorStageSummaryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSessionSparkApplicationExecutorStageSummaryAsync(SearchSessionSparkApplicationExecutorStageSummaryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSessionSparkApplicationExecutorStageSummary(string name, string parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationExecutorStageSummaryRequest request = new SearchSessionSparkApplicationExecutorStageSummaryRequest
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
            return SearchSessionSparkApplicationExecutorStageSummary(request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSessionSparkApplicationExecutorStageSummaryAsync(string name, string parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationExecutorStageSummaryRequest request = new SearchSessionSparkApplicationExecutorStageSummaryRequest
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
            return SearchSessionSparkApplicationExecutorStageSummaryAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSessionSparkApplicationExecutorStageSummary(SparkApplicationName name, SessionName parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationExecutorStageSummaryRequest request = new SearchSessionSparkApplicationExecutorStageSummaryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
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
            return SearchSessionSparkApplicationExecutorStageSummary(request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSessionSparkApplicationExecutorStageSummaryAsync(SparkApplicationName name, SessionName parent, long stageId, int stageAttemptId, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationExecutorStageSummaryRequest request = new SearchSessionSparkApplicationExecutorStageSummaryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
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
            return SearchSessionSparkApplicationExecutorStageSummaryAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSessionSparkApplicationSqlQueries(SearchSessionSparkApplicationSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSessionSparkApplicationSqlQueriesAsync(SearchSessionSparkApplicationSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSessionSparkApplicationSqlQueries(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationSqlQueriesRequest request = new SearchSessionSparkApplicationSqlQueriesRequest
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
            return SearchSessionSparkApplicationSqlQueries(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSessionSparkApplicationSqlQueriesAsync(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationSqlQueriesRequest request = new SearchSessionSparkApplicationSqlQueriesRequest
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
            return SearchSessionSparkApplicationSqlQueriesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSessionSparkApplicationSqlQueries(SparkApplicationName name, SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationSqlQueriesRequest request = new SearchSessionSparkApplicationSqlQueriesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplicationSqlQueries(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSessionSparkApplicationSqlQueriesAsync(SparkApplicationName name, SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationSqlQueriesRequest request = new SearchSessionSparkApplicationSqlQueriesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplicationSqlQueriesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationSqlQueryResponse AccessSessionSparkApplicationSqlQuery(AccessSessionSparkApplicationSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlQueryResponse> AccessSessionSparkApplicationSqlQueryAsync(AccessSessionSparkApplicationSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlQueryResponse> AccessSessionSparkApplicationSqlQueryAsync(AccessSessionSparkApplicationSqlQueryRequest request, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationSqlQueryAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationSqlQueryResponse AccessSessionSparkApplicationSqlQuery(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationSqlQuery(new AccessSessionSparkApplicationSqlQueryRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlQueryResponse> AccessSessionSparkApplicationSqlQueryAsync(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationSqlQueryAsync(new AccessSessionSparkApplicationSqlQueryRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlQueryResponse> AccessSessionSparkApplicationSqlQueryAsync(string name, string parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationSqlQueryAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationSqlQueryResponse AccessSessionSparkApplicationSqlQuery(SparkApplicationName name, SessionName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationSqlQuery(new AccessSessionSparkApplicationSqlQueryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlQueryResponse> AccessSessionSparkApplicationSqlQueryAsync(SparkApplicationName name, SessionName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationSqlQueryAsync(new AccessSessionSparkApplicationSqlQueryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlQueryResponse> AccessSessionSparkApplicationSqlQueryAsync(SparkApplicationName name, SessionName parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationSqlQueryAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationSqlSparkPlanGraphResponse AccessSessionSparkApplicationSqlSparkPlanGraph(AccessSessionSparkApplicationSqlSparkPlanGraphRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlSparkPlanGraphResponse> AccessSessionSparkApplicationSqlSparkPlanGraphAsync(AccessSessionSparkApplicationSqlSparkPlanGraphRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlSparkPlanGraphResponse> AccessSessionSparkApplicationSqlSparkPlanGraphAsync(AccessSessionSparkApplicationSqlSparkPlanGraphRequest request, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationSqlSparkPlanGraphAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationSqlSparkPlanGraphResponse AccessSessionSparkApplicationSqlSparkPlanGraph(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationSqlSparkPlanGraph(new AccessSessionSparkApplicationSqlSparkPlanGraphRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlSparkPlanGraphResponse> AccessSessionSparkApplicationSqlSparkPlanGraphAsync(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationSqlSparkPlanGraphAsync(new AccessSessionSparkApplicationSqlSparkPlanGraphRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlSparkPlanGraphResponse> AccessSessionSparkApplicationSqlSparkPlanGraphAsync(string name, string parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationSqlSparkPlanGraphAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationSqlSparkPlanGraphResponse AccessSessionSparkApplicationSqlSparkPlanGraph(SparkApplicationName name, SessionName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationSqlSparkPlanGraph(new AccessSessionSparkApplicationSqlSparkPlanGraphRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlSparkPlanGraphResponse> AccessSessionSparkApplicationSqlSparkPlanGraphAsync(SparkApplicationName name, SessionName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationSqlSparkPlanGraphAsync(new AccessSessionSparkApplicationSqlSparkPlanGraphRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationSqlSparkPlanGraphResponse> AccessSessionSparkApplicationSqlSparkPlanGraphAsync(SparkApplicationName name, SessionName parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationSqlSparkPlanGraphAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationStageRddOperationGraphResponse AccessSessionSparkApplicationStageRddOperationGraph(AccessSessionSparkApplicationStageRddOperationGraphRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageRddOperationGraphResponse> AccessSessionSparkApplicationStageRddOperationGraphAsync(AccessSessionSparkApplicationStageRddOperationGraphRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageRddOperationGraphResponse> AccessSessionSparkApplicationStageRddOperationGraphAsync(AccessSessionSparkApplicationStageRddOperationGraphRequest request, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationStageRddOperationGraphAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationStageRddOperationGraphResponse AccessSessionSparkApplicationStageRddOperationGraph(string name, string parent, long stageId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationStageRddOperationGraph(new AccessSessionSparkApplicationStageRddOperationGraphRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageRddOperationGraphResponse> AccessSessionSparkApplicationStageRddOperationGraphAsync(string name, string parent, long stageId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationStageRddOperationGraphAsync(new AccessSessionSparkApplicationStageRddOperationGraphRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageRddOperationGraphResponse> AccessSessionSparkApplicationStageRddOperationGraphAsync(string name, string parent, long stageId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationStageRddOperationGraphAsync(name, parent, stageId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationStageRddOperationGraphResponse AccessSessionSparkApplicationStageRddOperationGraph(SparkApplicationName name, SessionName parent, long stageId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationStageRddOperationGraph(new AccessSessionSparkApplicationStageRddOperationGraphRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
            }, callSettings);

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageRddOperationGraphResponse> AccessSessionSparkApplicationStageRddOperationGraphAsync(SparkApplicationName name, SessionName parent, long stageId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationStageRddOperationGraphAsync(new AccessSessionSparkApplicationStageRddOperationGraphRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
            }, callSettings);

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationStageRddOperationGraphResponse> AccessSessionSparkApplicationStageRddOperationGraphAsync(SparkApplicationName name, SessionName parent, long stageId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationStageRddOperationGraphAsync(name, parent, stageId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationEnvironmentInfoResponse AccessSessionSparkApplicationEnvironmentInfo(AccessSessionSparkApplicationEnvironmentInfoRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationEnvironmentInfoResponse> AccessSessionSparkApplicationEnvironmentInfoAsync(AccessSessionSparkApplicationEnvironmentInfoRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationEnvironmentInfoResponse> AccessSessionSparkApplicationEnvironmentInfoAsync(AccessSessionSparkApplicationEnvironmentInfoRequest request, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationEnvironmentInfoAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationEnvironmentInfoResponse AccessSessionSparkApplicationEnvironmentInfo(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationEnvironmentInfo(new AccessSessionSparkApplicationEnvironmentInfoRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationEnvironmentInfoResponse> AccessSessionSparkApplicationEnvironmentInfoAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationEnvironmentInfoAsync(new AccessSessionSparkApplicationEnvironmentInfoRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationEnvironmentInfoResponse> AccessSessionSparkApplicationEnvironmentInfoAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationEnvironmentInfoAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationEnvironmentInfoResponse AccessSessionSparkApplicationEnvironmentInfo(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationEnvironmentInfo(new AccessSessionSparkApplicationEnvironmentInfoRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationEnvironmentInfoResponse> AccessSessionSparkApplicationEnvironmentInfoAsync(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationEnvironmentInfoAsync(new AccessSessionSparkApplicationEnvironmentInfoRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationEnvironmentInfoResponse> AccessSessionSparkApplicationEnvironmentInfoAsync(SparkApplicationName name, SessionName parent, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationEnvironmentInfoAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationJobsResponse SummarizeSessionSparkApplicationJobs(SummarizeSessionSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationJobsResponse> SummarizeSessionSparkApplicationJobsAsync(SummarizeSessionSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationJobsResponse> SummarizeSessionSparkApplicationJobsAsync(SummarizeSessionSparkApplicationJobsRequest request, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationJobsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationJobsResponse SummarizeSessionSparkApplicationJobs(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationJobs(new SummarizeSessionSparkApplicationJobsRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationJobsResponse> SummarizeSessionSparkApplicationJobsAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationJobsAsync(new SummarizeSessionSparkApplicationJobsRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationJobsResponse> SummarizeSessionSparkApplicationJobsAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationJobsAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationJobsResponse SummarizeSessionSparkApplicationJobs(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationJobs(new SummarizeSessionSparkApplicationJobsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationJobsResponse> SummarizeSessionSparkApplicationJobsAsync(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationJobsAsync(new SummarizeSessionSparkApplicationJobsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationJobsResponse> SummarizeSessionSparkApplicationJobsAsync(SparkApplicationName name, SessionName parent, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationJobsAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationStagesResponse SummarizeSessionSparkApplicationStages(SummarizeSessionSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStagesResponse> SummarizeSessionSparkApplicationStagesAsync(SummarizeSessionSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStagesResponse> SummarizeSessionSparkApplicationStagesAsync(SummarizeSessionSparkApplicationStagesRequest request, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationStagesAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationStagesResponse SummarizeSessionSparkApplicationStages(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationStages(new SummarizeSessionSparkApplicationStagesRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStagesResponse> SummarizeSessionSparkApplicationStagesAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationStagesAsync(new SummarizeSessionSparkApplicationStagesRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStagesResponse> SummarizeSessionSparkApplicationStagesAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationStagesAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationStagesResponse SummarizeSessionSparkApplicationStages(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationStages(new SummarizeSessionSparkApplicationStagesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStagesResponse> SummarizeSessionSparkApplicationStagesAsync(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationStagesAsync(new SummarizeSessionSparkApplicationStagesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStagesResponse> SummarizeSessionSparkApplicationStagesAsync(SparkApplicationName name, SessionName parent, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationStagesAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationStageAttemptTasksResponse SummarizeSessionSparkApplicationStageAttemptTasks(SummarizeSessionSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStageAttemptTasksResponse> SummarizeSessionSparkApplicationStageAttemptTasksAsync(SummarizeSessionSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStageAttemptTasksResponse> SummarizeSessionSparkApplicationStageAttemptTasksAsync(SummarizeSessionSparkApplicationStageAttemptTasksRequest request, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationStageAttemptTasksAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationStageAttemptTasksResponse SummarizeSessionSparkApplicationStageAttemptTasks(string name, string parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationStageAttemptTasks(new SummarizeSessionSparkApplicationStageAttemptTasksRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStageAttemptTasksResponse> SummarizeSessionSparkApplicationStageAttemptTasksAsync(string name, string parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationStageAttemptTasksAsync(new SummarizeSessionSparkApplicationStageAttemptTasksRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStageAttemptTasksResponse> SummarizeSessionSparkApplicationStageAttemptTasksAsync(string name, string parent, long stageId, int stageAttemptId, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationStageAttemptTasksResponse SummarizeSessionSparkApplicationStageAttemptTasks(SparkApplicationName name, SessionName parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationStageAttemptTasks(new SummarizeSessionSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStageAttemptTasksResponse> SummarizeSessionSparkApplicationStageAttemptTasksAsync(SparkApplicationName name, SessionName parent, long stageId, int stageAttemptId, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationStageAttemptTasksAsync(new SummarizeSessionSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                StageId = stageId,
                StageAttemptId = stageAttemptId,
            }, callSettings);

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="stageId">
        /// Required. Stage ID
        /// </param>
        /// <param name="stageAttemptId">
        /// Required. Stage Attempt ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationStageAttemptTasksResponse> SummarizeSessionSparkApplicationStageAttemptTasksAsync(SparkApplicationName name, SessionName parent, long stageId, int stageAttemptId, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationExecutorsResponse SummarizeSessionSparkApplicationExecutors(SummarizeSessionSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationExecutorsResponse> SummarizeSessionSparkApplicationExecutorsAsync(SummarizeSessionSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationExecutorsResponse> SummarizeSessionSparkApplicationExecutorsAsync(SummarizeSessionSparkApplicationExecutorsRequest request, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationExecutorsAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationExecutorsResponse SummarizeSessionSparkApplicationExecutors(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationExecutors(new SummarizeSessionSparkApplicationExecutorsRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationExecutorsResponse> SummarizeSessionSparkApplicationExecutorsAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationExecutorsAsync(new SummarizeSessionSparkApplicationExecutorsRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationExecutorsResponse> SummarizeSessionSparkApplicationExecutorsAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationExecutorsAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual SummarizeSessionSparkApplicationExecutorsResponse SummarizeSessionSparkApplicationExecutors(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationExecutors(new SummarizeSessionSparkApplicationExecutorsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationExecutorsResponse> SummarizeSessionSparkApplicationExecutorsAsync(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            SummarizeSessionSparkApplicationExecutorsAsync(new SummarizeSessionSparkApplicationExecutorsRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<SummarizeSessionSparkApplicationExecutorsResponse> SummarizeSessionSparkApplicationExecutorsAsync(SparkApplicationName name, SessionName parent, st::CancellationToken cancellationToken) =>
            SummarizeSessionSparkApplicationExecutorsAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSessionSparkApplicationNativeSqlQueries(SearchSessionSparkApplicationNativeSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSessionSparkApplicationNativeSqlQueriesAsync(SearchSessionSparkApplicationNativeSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSessionSparkApplicationNativeSqlQueries(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationNativeSqlQueriesRequest request = new SearchSessionSparkApplicationNativeSqlQueriesRequest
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
            return SearchSessionSparkApplicationNativeSqlQueries(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSessionSparkApplicationNativeSqlQueriesAsync(string name, string parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationNativeSqlQueriesRequest request = new SearchSessionSparkApplicationNativeSqlQueriesRequest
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
            return SearchSessionSparkApplicationNativeSqlQueriesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSessionSparkApplicationNativeSqlQueries(SparkApplicationName name, SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationNativeSqlQueriesRequest request = new SearchSessionSparkApplicationNativeSqlQueriesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplicationNativeSqlQueries(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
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
        public virtual gax::PagedAsyncEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSessionSparkApplicationNativeSqlQueriesAsync(SparkApplicationName name, SessionName parent, string pageToken = null, int? pageSize = null, gaxgrpc::CallSettings callSettings = null)
        {
            SearchSessionSparkApplicationNativeSqlQueriesRequest request = new SearchSessionSparkApplicationNativeSqlQueriesRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            };
            if (pageToken != null)
            {
                request.PageToken = pageToken;
            }
            if (pageSize != null)
            {
                request.PageSize = pageSize.Value;
            }
            return SearchSessionSparkApplicationNativeSqlQueriesAsync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationNativeSqlQueryResponse AccessSessionSparkApplicationNativeSqlQuery(AccessSessionSparkApplicationNativeSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeSqlQueryResponse> AccessSessionSparkApplicationNativeSqlQueryAsync(AccessSessionSparkApplicationNativeSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeSqlQueryResponse> AccessSessionSparkApplicationNativeSqlQueryAsync(AccessSessionSparkApplicationNativeSqlQueryRequest request, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationNativeSqlQueryAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationNativeSqlQueryResponse AccessSessionSparkApplicationNativeSqlQuery(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationNativeSqlQuery(new AccessSessionSparkApplicationNativeSqlQueryRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeSqlQueryResponse> AccessSessionSparkApplicationNativeSqlQueryAsync(string name, string parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationNativeSqlQueryAsync(new AccessSessionSparkApplicationNativeSqlQueryRequest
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
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeSqlQueryResponse> AccessSessionSparkApplicationNativeSqlQueryAsync(string name, string parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationNativeSqlQueryAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationNativeSqlQueryResponse AccessSessionSparkApplicationNativeSqlQuery(SparkApplicationName name, SessionName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationNativeSqlQuery(new AccessSessionSparkApplicationNativeSqlQueryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeSqlQueryResponse> AccessSessionSparkApplicationNativeSqlQueryAsync(SparkApplicationName name, SessionName parent, long executionId, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationNativeSqlQueryAsync(new AccessSessionSparkApplicationNativeSqlQueryRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
                ExecutionId = executionId,
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="executionId">
        /// Required. Execution ID
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeSqlQueryResponse> AccessSessionSparkApplicationNativeSqlQueryAsync(SparkApplicationName name, SessionName parent, long executionId, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationNativeSqlQueryAsync(name, parent, executionId, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to Native Build Information for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationNativeBuildInfoResponse AccessSessionSparkApplicationNativeBuildInfo(AccessSessionSparkApplicationNativeBuildInfoRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to Native Build Information for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeBuildInfoResponse> AccessSessionSparkApplicationNativeBuildInfoAsync(AccessSessionSparkApplicationNativeBuildInfoRequest request, gaxgrpc::CallSettings callSettings = null) =>
            throw new sys::NotImplementedException();

        /// <summary>
        /// Obtain data corresponding to Native Build Information for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeBuildInfoResponse> AccessSessionSparkApplicationNativeBuildInfoAsync(AccessSessionSparkApplicationNativeBuildInfoRequest request, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationNativeBuildInfoAsync(request, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to Native Build Information for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationNativeBuildInfoResponse AccessSessionSparkApplicationNativeBuildInfo(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationNativeBuildInfo(new AccessSessionSparkApplicationNativeBuildInfoRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to Native Build Information for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeBuildInfoResponse> AccessSessionSparkApplicationNativeBuildInfoAsync(string name, string parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationNativeBuildInfoAsync(new AccessSessionSparkApplicationNativeBuildInfoRequest
            {
                Name = gax::GaxPreconditions.CheckNotNullOrEmpty(name, nameof(name)),
                Parent = gax::GaxPreconditions.CheckNotNullOrEmpty(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to Native Build Information for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeBuildInfoResponse> AccessSessionSparkApplicationNativeBuildInfoAsync(string name, string parent, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationNativeBuildInfoAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));

        /// <summary>
        /// Obtain data corresponding to Native Build Information for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public virtual AccessSessionSparkApplicationNativeBuildInfoResponse AccessSessionSparkApplicationNativeBuildInfo(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationNativeBuildInfo(new AccessSessionSparkApplicationNativeBuildInfoRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to Native Build Information for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeBuildInfoResponse> AccessSessionSparkApplicationNativeBuildInfoAsync(SparkApplicationName name, SessionName parent, gaxgrpc::CallSettings callSettings = null) =>
            AccessSessionSparkApplicationNativeBuildInfoAsync(new AccessSessionSparkApplicationNativeBuildInfoRequest
            {
                SparkApplicationName = gax::GaxPreconditions.CheckNotNull(name, nameof(name)),
                ParentAsSessionName = gax::GaxPreconditions.CheckNotNull(parent, nameof(parent)),
            }, callSettings);

        /// <summary>
        /// Obtain data corresponding to Native Build Information for a Spark
        /// Application.
        /// </summary>
        /// <param name="name">
        /// Required. The fully qualified name of the spark application to retrieve
        /// in the format
        /// "projects/PROJECT_ID/locations/DATAPROC_REGION/sessions/SESSION_ID/sparkApplications/APPLICATION_ID"
        /// </param>
        /// <param name="parent">
        /// Required. Parent (Session) resource reference.
        /// </param>
        /// <param name="cancellationToken">A <see cref="st::CancellationToken"/> to use for this RPC.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public virtual stt::Task<AccessSessionSparkApplicationNativeBuildInfoResponse> AccessSessionSparkApplicationNativeBuildInfoAsync(SparkApplicationName name, SessionName parent, st::CancellationToken cancellationToken) =>
            AccessSessionSparkApplicationNativeBuildInfoAsync(name, parent, gaxgrpc::CallSettings.FromCancellationToken(cancellationToken));
    }

    /// <summary>SessionController client wrapper implementation, for convenient use.</summary>
    /// <remarks>
    /// The `SessionController` provides methods to manage interactive sessions.
    /// </remarks>
    public sealed partial class SessionControllerClientImpl : SessionControllerClient
    {
        private readonly gaxgrpc::ApiCall<CreateSessionRequest, lro::Operation> _callCreateSession;

        private readonly gaxgrpc::ApiCall<GetSessionRequest, Session> _callGetSession;

        private readonly gaxgrpc::ApiCall<ListSessionsRequest, ListSessionsResponse> _callListSessions;

        private readonly gaxgrpc::ApiCall<TerminateSessionRequest, lro::Operation> _callTerminateSession;

        private readonly gaxgrpc::ApiCall<DeleteSessionRequest, lro::Operation> _callDeleteSession;

        private readonly gaxgrpc::ApiCall<SearchSessionSparkApplicationsRequest, SearchSessionSparkApplicationsResponse> _callSearchSessionSparkApplications;

        private readonly gaxgrpc::ApiCall<AccessSessionSparkApplicationRequest, AccessSessionSparkApplicationResponse> _callAccessSessionSparkApplication;

        private readonly gaxgrpc::ApiCall<SearchSessionSparkApplicationJobsRequest, SearchSessionSparkApplicationJobsResponse> _callSearchSessionSparkApplicationJobs;

        private readonly gaxgrpc::ApiCall<AccessSessionSparkApplicationJobRequest, AccessSessionSparkApplicationJobResponse> _callAccessSessionSparkApplicationJob;

        private readonly gaxgrpc::ApiCall<SearchSessionSparkApplicationStagesRequest, SearchSessionSparkApplicationStagesResponse> _callSearchSessionSparkApplicationStages;

        private readonly gaxgrpc::ApiCall<SearchSessionSparkApplicationStageAttemptsRequest, SearchSessionSparkApplicationStageAttemptsResponse> _callSearchSessionSparkApplicationStageAttempts;

        private readonly gaxgrpc::ApiCall<AccessSessionSparkApplicationStageAttemptRequest, AccessSessionSparkApplicationStageAttemptResponse> _callAccessSessionSparkApplicationStageAttempt;

        private readonly gaxgrpc::ApiCall<SearchSessionSparkApplicationStageAttemptTasksRequest, SearchSessionSparkApplicationStageAttemptTasksResponse> _callSearchSessionSparkApplicationStageAttemptTasks;

        private readonly gaxgrpc::ApiCall<SearchSessionSparkApplicationExecutorsRequest, SearchSessionSparkApplicationExecutorsResponse> _callSearchSessionSparkApplicationExecutors;

        private readonly gaxgrpc::ApiCall<SearchSessionSparkApplicationExecutorStageSummaryRequest, SearchSessionSparkApplicationExecutorStageSummaryResponse> _callSearchSessionSparkApplicationExecutorStageSummary;

        private readonly gaxgrpc::ApiCall<SearchSessionSparkApplicationSqlQueriesRequest, SearchSessionSparkApplicationSqlQueriesResponse> _callSearchSessionSparkApplicationSqlQueries;

        private readonly gaxgrpc::ApiCall<AccessSessionSparkApplicationSqlQueryRequest, AccessSessionSparkApplicationSqlQueryResponse> _callAccessSessionSparkApplicationSqlQuery;

        private readonly gaxgrpc::ApiCall<AccessSessionSparkApplicationSqlSparkPlanGraphRequest, AccessSessionSparkApplicationSqlSparkPlanGraphResponse> _callAccessSessionSparkApplicationSqlSparkPlanGraph;

        private readonly gaxgrpc::ApiCall<AccessSessionSparkApplicationStageRddOperationGraphRequest, AccessSessionSparkApplicationStageRddOperationGraphResponse> _callAccessSessionSparkApplicationStageRddOperationGraph;

        private readonly gaxgrpc::ApiCall<AccessSessionSparkApplicationEnvironmentInfoRequest, AccessSessionSparkApplicationEnvironmentInfoResponse> _callAccessSessionSparkApplicationEnvironmentInfo;

        private readonly gaxgrpc::ApiCall<SummarizeSessionSparkApplicationJobsRequest, SummarizeSessionSparkApplicationJobsResponse> _callSummarizeSessionSparkApplicationJobs;

        private readonly gaxgrpc::ApiCall<SummarizeSessionSparkApplicationStagesRequest, SummarizeSessionSparkApplicationStagesResponse> _callSummarizeSessionSparkApplicationStages;

        private readonly gaxgrpc::ApiCall<SummarizeSessionSparkApplicationStageAttemptTasksRequest, SummarizeSessionSparkApplicationStageAttemptTasksResponse> _callSummarizeSessionSparkApplicationStageAttemptTasks;

        private readonly gaxgrpc::ApiCall<SummarizeSessionSparkApplicationExecutorsRequest, SummarizeSessionSparkApplicationExecutorsResponse> _callSummarizeSessionSparkApplicationExecutors;

        private readonly gaxgrpc::ApiCall<SearchSessionSparkApplicationNativeSqlQueriesRequest, SearchSessionSparkApplicationNativeSqlQueriesResponse> _callSearchSessionSparkApplicationNativeSqlQueries;

        private readonly gaxgrpc::ApiCall<AccessSessionSparkApplicationNativeSqlQueryRequest, AccessSessionSparkApplicationNativeSqlQueryResponse> _callAccessSessionSparkApplicationNativeSqlQuery;

        private readonly gaxgrpc::ApiCall<AccessSessionSparkApplicationNativeBuildInfoRequest, AccessSessionSparkApplicationNativeBuildInfoResponse> _callAccessSessionSparkApplicationNativeBuildInfo;

        /// <summary>
        /// Constructs a client wrapper for the SessionController service, with the specified gRPC client and settings.
        /// </summary>
        /// <param name="grpcClient">The underlying gRPC client.</param>
        /// <param name="settings">The base <see cref="SessionControllerSettings"/> used within this client.</param>
        /// <param name="logger">Optional <see cref="mel::ILogger"/> to use within this client.</param>
        public SessionControllerClientImpl(SessionController.SessionControllerClient grpcClient, SessionControllerSettings settings, mel::ILogger logger)
        {
            GrpcClient = grpcClient;
            SessionControllerSettings effectiveSettings = settings ?? SessionControllerSettings.GetDefault();
            gaxgrpc::ClientHelper clientHelper = new gaxgrpc::ClientHelper(new gaxgrpc::ClientHelper.Options
            {
                Settings = effectiveSettings,
                Logger = logger,
            });
            CreateSessionOperationsClient = new lro::OperationsClientImpl(grpcClient.CreateOperationsClient(), effectiveSettings.CreateSessionOperationsSettings, logger);
            TerminateSessionOperationsClient = new lro::OperationsClientImpl(grpcClient.CreateOperationsClient(), effectiveSettings.TerminateSessionOperationsSettings, logger);
            DeleteSessionOperationsClient = new lro::OperationsClientImpl(grpcClient.CreateOperationsClient(), effectiveSettings.DeleteSessionOperationsSettings, logger);
            IAMPolicyClient = new gciv::IAMPolicyClientImpl(grpcClient.CreateIAMPolicyClient(), effectiveSettings.IAMPolicySettings, logger);
            _callCreateSession = clientHelper.BuildApiCall<CreateSessionRequest, lro::Operation>("CreateSession", grpcClient.CreateSessionAsync, grpcClient.CreateSession, effectiveSettings.CreateSessionSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callCreateSession);
            Modify_CreateSessionApiCall(ref _callCreateSession);
            _callGetSession = clientHelper.BuildApiCall<GetSessionRequest, Session>("GetSession", grpcClient.GetSessionAsync, grpcClient.GetSession, effectiveSettings.GetSessionSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callGetSession);
            Modify_GetSessionApiCall(ref _callGetSession);
            _callListSessions = clientHelper.BuildApiCall<ListSessionsRequest, ListSessionsResponse>("ListSessions", grpcClient.ListSessionsAsync, grpcClient.ListSessions, effectiveSettings.ListSessionsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callListSessions);
            Modify_ListSessionsApiCall(ref _callListSessions);
            _callTerminateSession = clientHelper.BuildApiCall<TerminateSessionRequest, lro::Operation>("TerminateSession", grpcClient.TerminateSessionAsync, grpcClient.TerminateSession, effectiveSettings.TerminateSessionSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callTerminateSession);
            Modify_TerminateSessionApiCall(ref _callTerminateSession);
            _callDeleteSession = clientHelper.BuildApiCall<DeleteSessionRequest, lro::Operation>("DeleteSession", grpcClient.DeleteSessionAsync, grpcClient.DeleteSession, effectiveSettings.DeleteSessionSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callDeleteSession);
            Modify_DeleteSessionApiCall(ref _callDeleteSession);
            _callSearchSessionSparkApplications = clientHelper.BuildApiCall<SearchSessionSparkApplicationsRequest, SearchSessionSparkApplicationsResponse>("SearchSessionSparkApplications", grpcClient.SearchSessionSparkApplicationsAsync, grpcClient.SearchSessionSparkApplications, effectiveSettings.SearchSessionSparkApplicationsSettings).WithGoogleRequestParam("parent", request => request.Parent);
            Modify_ApiCall(ref _callSearchSessionSparkApplications);
            Modify_SearchSessionSparkApplicationsApiCall(ref _callSearchSessionSparkApplications);
            _callAccessSessionSparkApplication = clientHelper.BuildApiCall<AccessSessionSparkApplicationRequest, AccessSessionSparkApplicationResponse>("AccessSessionSparkApplication", grpcClient.AccessSessionSparkApplicationAsync, grpcClient.AccessSessionSparkApplication, effectiveSettings.AccessSessionSparkApplicationSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSessionSparkApplication);
            Modify_AccessSessionSparkApplicationApiCall(ref _callAccessSessionSparkApplication);
            _callSearchSessionSparkApplicationJobs = clientHelper.BuildApiCall<SearchSessionSparkApplicationJobsRequest, SearchSessionSparkApplicationJobsResponse>("SearchSessionSparkApplicationJobs", grpcClient.SearchSessionSparkApplicationJobsAsync, grpcClient.SearchSessionSparkApplicationJobs, effectiveSettings.SearchSessionSparkApplicationJobsSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSessionSparkApplicationJobs);
            Modify_SearchSessionSparkApplicationJobsApiCall(ref _callSearchSessionSparkApplicationJobs);
            _callAccessSessionSparkApplicationJob = clientHelper.BuildApiCall<AccessSessionSparkApplicationJobRequest, AccessSessionSparkApplicationJobResponse>("AccessSessionSparkApplicationJob", grpcClient.AccessSessionSparkApplicationJobAsync, grpcClient.AccessSessionSparkApplicationJob, effectiveSettings.AccessSessionSparkApplicationJobSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSessionSparkApplicationJob);
            Modify_AccessSessionSparkApplicationJobApiCall(ref _callAccessSessionSparkApplicationJob);
            _callSearchSessionSparkApplicationStages = clientHelper.BuildApiCall<SearchSessionSparkApplicationStagesRequest, SearchSessionSparkApplicationStagesResponse>("SearchSessionSparkApplicationStages", grpcClient.SearchSessionSparkApplicationStagesAsync, grpcClient.SearchSessionSparkApplicationStages, effectiveSettings.SearchSessionSparkApplicationStagesSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSessionSparkApplicationStages);
            Modify_SearchSessionSparkApplicationStagesApiCall(ref _callSearchSessionSparkApplicationStages);
            _callSearchSessionSparkApplicationStageAttempts = clientHelper.BuildApiCall<SearchSessionSparkApplicationStageAttemptsRequest, SearchSessionSparkApplicationStageAttemptsResponse>("SearchSessionSparkApplicationStageAttempts", grpcClient.SearchSessionSparkApplicationStageAttemptsAsync, grpcClient.SearchSessionSparkApplicationStageAttempts, effectiveSettings.SearchSessionSparkApplicationStageAttemptsSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSessionSparkApplicationStageAttempts);
            Modify_SearchSessionSparkApplicationStageAttemptsApiCall(ref _callSearchSessionSparkApplicationStageAttempts);
            _callAccessSessionSparkApplicationStageAttempt = clientHelper.BuildApiCall<AccessSessionSparkApplicationStageAttemptRequest, AccessSessionSparkApplicationStageAttemptResponse>("AccessSessionSparkApplicationStageAttempt", grpcClient.AccessSessionSparkApplicationStageAttemptAsync, grpcClient.AccessSessionSparkApplicationStageAttempt, effectiveSettings.AccessSessionSparkApplicationStageAttemptSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSessionSparkApplicationStageAttempt);
            Modify_AccessSessionSparkApplicationStageAttemptApiCall(ref _callAccessSessionSparkApplicationStageAttempt);
            _callSearchSessionSparkApplicationStageAttemptTasks = clientHelper.BuildApiCall<SearchSessionSparkApplicationStageAttemptTasksRequest, SearchSessionSparkApplicationStageAttemptTasksResponse>("SearchSessionSparkApplicationStageAttemptTasks", grpcClient.SearchSessionSparkApplicationStageAttemptTasksAsync, grpcClient.SearchSessionSparkApplicationStageAttemptTasks, effectiveSettings.SearchSessionSparkApplicationStageAttemptTasksSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSessionSparkApplicationStageAttemptTasks);
            Modify_SearchSessionSparkApplicationStageAttemptTasksApiCall(ref _callSearchSessionSparkApplicationStageAttemptTasks);
            _callSearchSessionSparkApplicationExecutors = clientHelper.BuildApiCall<SearchSessionSparkApplicationExecutorsRequest, SearchSessionSparkApplicationExecutorsResponse>("SearchSessionSparkApplicationExecutors", grpcClient.SearchSessionSparkApplicationExecutorsAsync, grpcClient.SearchSessionSparkApplicationExecutors, effectiveSettings.SearchSessionSparkApplicationExecutorsSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSessionSparkApplicationExecutors);
            Modify_SearchSessionSparkApplicationExecutorsApiCall(ref _callSearchSessionSparkApplicationExecutors);
            _callSearchSessionSparkApplicationExecutorStageSummary = clientHelper.BuildApiCall<SearchSessionSparkApplicationExecutorStageSummaryRequest, SearchSessionSparkApplicationExecutorStageSummaryResponse>("SearchSessionSparkApplicationExecutorStageSummary", grpcClient.SearchSessionSparkApplicationExecutorStageSummaryAsync, grpcClient.SearchSessionSparkApplicationExecutorStageSummary, effectiveSettings.SearchSessionSparkApplicationExecutorStageSummarySettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSessionSparkApplicationExecutorStageSummary);
            Modify_SearchSessionSparkApplicationExecutorStageSummaryApiCall(ref _callSearchSessionSparkApplicationExecutorStageSummary);
            _callSearchSessionSparkApplicationSqlQueries = clientHelper.BuildApiCall<SearchSessionSparkApplicationSqlQueriesRequest, SearchSessionSparkApplicationSqlQueriesResponse>("SearchSessionSparkApplicationSqlQueries", grpcClient.SearchSessionSparkApplicationSqlQueriesAsync, grpcClient.SearchSessionSparkApplicationSqlQueries, effectiveSettings.SearchSessionSparkApplicationSqlQueriesSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSessionSparkApplicationSqlQueries);
            Modify_SearchSessionSparkApplicationSqlQueriesApiCall(ref _callSearchSessionSparkApplicationSqlQueries);
            _callAccessSessionSparkApplicationSqlQuery = clientHelper.BuildApiCall<AccessSessionSparkApplicationSqlQueryRequest, AccessSessionSparkApplicationSqlQueryResponse>("AccessSessionSparkApplicationSqlQuery", grpcClient.AccessSessionSparkApplicationSqlQueryAsync, grpcClient.AccessSessionSparkApplicationSqlQuery, effectiveSettings.AccessSessionSparkApplicationSqlQuerySettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSessionSparkApplicationSqlQuery);
            Modify_AccessSessionSparkApplicationSqlQueryApiCall(ref _callAccessSessionSparkApplicationSqlQuery);
            _callAccessSessionSparkApplicationSqlSparkPlanGraph = clientHelper.BuildApiCall<AccessSessionSparkApplicationSqlSparkPlanGraphRequest, AccessSessionSparkApplicationSqlSparkPlanGraphResponse>("AccessSessionSparkApplicationSqlSparkPlanGraph", grpcClient.AccessSessionSparkApplicationSqlSparkPlanGraphAsync, grpcClient.AccessSessionSparkApplicationSqlSparkPlanGraph, effectiveSettings.AccessSessionSparkApplicationSqlSparkPlanGraphSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSessionSparkApplicationSqlSparkPlanGraph);
            Modify_AccessSessionSparkApplicationSqlSparkPlanGraphApiCall(ref _callAccessSessionSparkApplicationSqlSparkPlanGraph);
            _callAccessSessionSparkApplicationStageRddOperationGraph = clientHelper.BuildApiCall<AccessSessionSparkApplicationStageRddOperationGraphRequest, AccessSessionSparkApplicationStageRddOperationGraphResponse>("AccessSessionSparkApplicationStageRddOperationGraph", grpcClient.AccessSessionSparkApplicationStageRddOperationGraphAsync, grpcClient.AccessSessionSparkApplicationStageRddOperationGraph, effectiveSettings.AccessSessionSparkApplicationStageRddOperationGraphSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSessionSparkApplicationStageRddOperationGraph);
            Modify_AccessSessionSparkApplicationStageRddOperationGraphApiCall(ref _callAccessSessionSparkApplicationStageRddOperationGraph);
            _callAccessSessionSparkApplicationEnvironmentInfo = clientHelper.BuildApiCall<AccessSessionSparkApplicationEnvironmentInfoRequest, AccessSessionSparkApplicationEnvironmentInfoResponse>("AccessSessionSparkApplicationEnvironmentInfo", grpcClient.AccessSessionSparkApplicationEnvironmentInfoAsync, grpcClient.AccessSessionSparkApplicationEnvironmentInfo, effectiveSettings.AccessSessionSparkApplicationEnvironmentInfoSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSessionSparkApplicationEnvironmentInfo);
            Modify_AccessSessionSparkApplicationEnvironmentInfoApiCall(ref _callAccessSessionSparkApplicationEnvironmentInfo);
            _callSummarizeSessionSparkApplicationJobs = clientHelper.BuildApiCall<SummarizeSessionSparkApplicationJobsRequest, SummarizeSessionSparkApplicationJobsResponse>("SummarizeSessionSparkApplicationJobs", grpcClient.SummarizeSessionSparkApplicationJobsAsync, grpcClient.SummarizeSessionSparkApplicationJobs, effectiveSettings.SummarizeSessionSparkApplicationJobsSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSummarizeSessionSparkApplicationJobs);
            Modify_SummarizeSessionSparkApplicationJobsApiCall(ref _callSummarizeSessionSparkApplicationJobs);
            _callSummarizeSessionSparkApplicationStages = clientHelper.BuildApiCall<SummarizeSessionSparkApplicationStagesRequest, SummarizeSessionSparkApplicationStagesResponse>("SummarizeSessionSparkApplicationStages", grpcClient.SummarizeSessionSparkApplicationStagesAsync, grpcClient.SummarizeSessionSparkApplicationStages, effectiveSettings.SummarizeSessionSparkApplicationStagesSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSummarizeSessionSparkApplicationStages);
            Modify_SummarizeSessionSparkApplicationStagesApiCall(ref _callSummarizeSessionSparkApplicationStages);
            _callSummarizeSessionSparkApplicationStageAttemptTasks = clientHelper.BuildApiCall<SummarizeSessionSparkApplicationStageAttemptTasksRequest, SummarizeSessionSparkApplicationStageAttemptTasksResponse>("SummarizeSessionSparkApplicationStageAttemptTasks", grpcClient.SummarizeSessionSparkApplicationStageAttemptTasksAsync, grpcClient.SummarizeSessionSparkApplicationStageAttemptTasks, effectiveSettings.SummarizeSessionSparkApplicationStageAttemptTasksSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSummarizeSessionSparkApplicationStageAttemptTasks);
            Modify_SummarizeSessionSparkApplicationStageAttemptTasksApiCall(ref _callSummarizeSessionSparkApplicationStageAttemptTasks);
            _callSummarizeSessionSparkApplicationExecutors = clientHelper.BuildApiCall<SummarizeSessionSparkApplicationExecutorsRequest, SummarizeSessionSparkApplicationExecutorsResponse>("SummarizeSessionSparkApplicationExecutors", grpcClient.SummarizeSessionSparkApplicationExecutorsAsync, grpcClient.SummarizeSessionSparkApplicationExecutors, effectiveSettings.SummarizeSessionSparkApplicationExecutorsSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSummarizeSessionSparkApplicationExecutors);
            Modify_SummarizeSessionSparkApplicationExecutorsApiCall(ref _callSummarizeSessionSparkApplicationExecutors);
            _callSearchSessionSparkApplicationNativeSqlQueries = clientHelper.BuildApiCall<SearchSessionSparkApplicationNativeSqlQueriesRequest, SearchSessionSparkApplicationNativeSqlQueriesResponse>("SearchSessionSparkApplicationNativeSqlQueries", grpcClient.SearchSessionSparkApplicationNativeSqlQueriesAsync, grpcClient.SearchSessionSparkApplicationNativeSqlQueries, effectiveSettings.SearchSessionSparkApplicationNativeSqlQueriesSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callSearchSessionSparkApplicationNativeSqlQueries);
            Modify_SearchSessionSparkApplicationNativeSqlQueriesApiCall(ref _callSearchSessionSparkApplicationNativeSqlQueries);
            _callAccessSessionSparkApplicationNativeSqlQuery = clientHelper.BuildApiCall<AccessSessionSparkApplicationNativeSqlQueryRequest, AccessSessionSparkApplicationNativeSqlQueryResponse>("AccessSessionSparkApplicationNativeSqlQuery", grpcClient.AccessSessionSparkApplicationNativeSqlQueryAsync, grpcClient.AccessSessionSparkApplicationNativeSqlQuery, effectiveSettings.AccessSessionSparkApplicationNativeSqlQuerySettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSessionSparkApplicationNativeSqlQuery);
            Modify_AccessSessionSparkApplicationNativeSqlQueryApiCall(ref _callAccessSessionSparkApplicationNativeSqlQuery);
            _callAccessSessionSparkApplicationNativeBuildInfo = clientHelper.BuildApiCall<AccessSessionSparkApplicationNativeBuildInfoRequest, AccessSessionSparkApplicationNativeBuildInfoResponse>("AccessSessionSparkApplicationNativeBuildInfo", grpcClient.AccessSessionSparkApplicationNativeBuildInfoAsync, grpcClient.AccessSessionSparkApplicationNativeBuildInfo, effectiveSettings.AccessSessionSparkApplicationNativeBuildInfoSettings).WithGoogleRequestParam("name", request => request.Name);
            Modify_ApiCall(ref _callAccessSessionSparkApplicationNativeBuildInfo);
            Modify_AccessSessionSparkApplicationNativeBuildInfoApiCall(ref _callAccessSessionSparkApplicationNativeBuildInfo);
            OnConstruction(grpcClient, effectiveSettings, clientHelper);
        }

        partial void Modify_ApiCall<TRequest, TResponse>(ref gaxgrpc::ApiCall<TRequest, TResponse> call) where TRequest : class, proto::IMessage<TRequest> where TResponse : class, proto::IMessage<TResponse>;

        partial void Modify_CreateSessionApiCall(ref gaxgrpc::ApiCall<CreateSessionRequest, lro::Operation> call);

        partial void Modify_GetSessionApiCall(ref gaxgrpc::ApiCall<GetSessionRequest, Session> call);

        partial void Modify_ListSessionsApiCall(ref gaxgrpc::ApiCall<ListSessionsRequest, ListSessionsResponse> call);

        partial void Modify_TerminateSessionApiCall(ref gaxgrpc::ApiCall<TerminateSessionRequest, lro::Operation> call);

        partial void Modify_DeleteSessionApiCall(ref gaxgrpc::ApiCall<DeleteSessionRequest, lro::Operation> call);

        partial void Modify_SearchSessionSparkApplicationsApiCall(ref gaxgrpc::ApiCall<SearchSessionSparkApplicationsRequest, SearchSessionSparkApplicationsResponse> call);

        partial void Modify_AccessSessionSparkApplicationApiCall(ref gaxgrpc::ApiCall<AccessSessionSparkApplicationRequest, AccessSessionSparkApplicationResponse> call);

        partial void Modify_SearchSessionSparkApplicationJobsApiCall(ref gaxgrpc::ApiCall<SearchSessionSparkApplicationJobsRequest, SearchSessionSparkApplicationJobsResponse> call);

        partial void Modify_AccessSessionSparkApplicationJobApiCall(ref gaxgrpc::ApiCall<AccessSessionSparkApplicationJobRequest, AccessSessionSparkApplicationJobResponse> call);

        partial void Modify_SearchSessionSparkApplicationStagesApiCall(ref gaxgrpc::ApiCall<SearchSessionSparkApplicationStagesRequest, SearchSessionSparkApplicationStagesResponse> call);

        partial void Modify_SearchSessionSparkApplicationStageAttemptsApiCall(ref gaxgrpc::ApiCall<SearchSessionSparkApplicationStageAttemptsRequest, SearchSessionSparkApplicationStageAttemptsResponse> call);

        partial void Modify_AccessSessionSparkApplicationStageAttemptApiCall(ref gaxgrpc::ApiCall<AccessSessionSparkApplicationStageAttemptRequest, AccessSessionSparkApplicationStageAttemptResponse> call);

        partial void Modify_SearchSessionSparkApplicationStageAttemptTasksApiCall(ref gaxgrpc::ApiCall<SearchSessionSparkApplicationStageAttemptTasksRequest, SearchSessionSparkApplicationStageAttemptTasksResponse> call);

        partial void Modify_SearchSessionSparkApplicationExecutorsApiCall(ref gaxgrpc::ApiCall<SearchSessionSparkApplicationExecutorsRequest, SearchSessionSparkApplicationExecutorsResponse> call);

        partial void Modify_SearchSessionSparkApplicationExecutorStageSummaryApiCall(ref gaxgrpc::ApiCall<SearchSessionSparkApplicationExecutorStageSummaryRequest, SearchSessionSparkApplicationExecutorStageSummaryResponse> call);

        partial void Modify_SearchSessionSparkApplicationSqlQueriesApiCall(ref gaxgrpc::ApiCall<SearchSessionSparkApplicationSqlQueriesRequest, SearchSessionSparkApplicationSqlQueriesResponse> call);

        partial void Modify_AccessSessionSparkApplicationSqlQueryApiCall(ref gaxgrpc::ApiCall<AccessSessionSparkApplicationSqlQueryRequest, AccessSessionSparkApplicationSqlQueryResponse> call);

        partial void Modify_AccessSessionSparkApplicationSqlSparkPlanGraphApiCall(ref gaxgrpc::ApiCall<AccessSessionSparkApplicationSqlSparkPlanGraphRequest, AccessSessionSparkApplicationSqlSparkPlanGraphResponse> call);

        partial void Modify_AccessSessionSparkApplicationStageRddOperationGraphApiCall(ref gaxgrpc::ApiCall<AccessSessionSparkApplicationStageRddOperationGraphRequest, AccessSessionSparkApplicationStageRddOperationGraphResponse> call);

        partial void Modify_AccessSessionSparkApplicationEnvironmentInfoApiCall(ref gaxgrpc::ApiCall<AccessSessionSparkApplicationEnvironmentInfoRequest, AccessSessionSparkApplicationEnvironmentInfoResponse> call);

        partial void Modify_SummarizeSessionSparkApplicationJobsApiCall(ref gaxgrpc::ApiCall<SummarizeSessionSparkApplicationJobsRequest, SummarizeSessionSparkApplicationJobsResponse> call);

        partial void Modify_SummarizeSessionSparkApplicationStagesApiCall(ref gaxgrpc::ApiCall<SummarizeSessionSparkApplicationStagesRequest, SummarizeSessionSparkApplicationStagesResponse> call);

        partial void Modify_SummarizeSessionSparkApplicationStageAttemptTasksApiCall(ref gaxgrpc::ApiCall<SummarizeSessionSparkApplicationStageAttemptTasksRequest, SummarizeSessionSparkApplicationStageAttemptTasksResponse> call);

        partial void Modify_SummarizeSessionSparkApplicationExecutorsApiCall(ref gaxgrpc::ApiCall<SummarizeSessionSparkApplicationExecutorsRequest, SummarizeSessionSparkApplicationExecutorsResponse> call);

        partial void Modify_SearchSessionSparkApplicationNativeSqlQueriesApiCall(ref gaxgrpc::ApiCall<SearchSessionSparkApplicationNativeSqlQueriesRequest, SearchSessionSparkApplicationNativeSqlQueriesResponse> call);

        partial void Modify_AccessSessionSparkApplicationNativeSqlQueryApiCall(ref gaxgrpc::ApiCall<AccessSessionSparkApplicationNativeSqlQueryRequest, AccessSessionSparkApplicationNativeSqlQueryResponse> call);

        partial void Modify_AccessSessionSparkApplicationNativeBuildInfoApiCall(ref gaxgrpc::ApiCall<AccessSessionSparkApplicationNativeBuildInfoRequest, AccessSessionSparkApplicationNativeBuildInfoResponse> call);

        partial void OnConstruction(SessionController.SessionControllerClient grpcClient, SessionControllerSettings effectiveSettings, gaxgrpc::ClientHelper clientHelper);

        /// <summary>The underlying gRPC SessionController client</summary>
        public override SessionController.SessionControllerClient GrpcClient { get; }

        /// <summary>The <see cref="gciv::IAMPolicyClient"/> associated with this client.</summary>
        public override gciv::IAMPolicyClient IAMPolicyClient { get; }

        partial void Modify_CreateSessionRequest(ref CreateSessionRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_GetSessionRequest(ref GetSessionRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_ListSessionsRequest(ref ListSessionsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_TerminateSessionRequest(ref TerminateSessionRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_DeleteSessionRequest(ref DeleteSessionRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSessionSparkApplicationsRequest(ref SearchSessionSparkApplicationsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSessionSparkApplicationRequest(ref AccessSessionSparkApplicationRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSessionSparkApplicationJobsRequest(ref SearchSessionSparkApplicationJobsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSessionSparkApplicationJobRequest(ref AccessSessionSparkApplicationJobRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSessionSparkApplicationStagesRequest(ref SearchSessionSparkApplicationStagesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSessionSparkApplicationStageAttemptsRequest(ref SearchSessionSparkApplicationStageAttemptsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSessionSparkApplicationStageAttemptRequest(ref AccessSessionSparkApplicationStageAttemptRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSessionSparkApplicationStageAttemptTasksRequest(ref SearchSessionSparkApplicationStageAttemptTasksRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSessionSparkApplicationExecutorsRequest(ref SearchSessionSparkApplicationExecutorsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSessionSparkApplicationExecutorStageSummaryRequest(ref SearchSessionSparkApplicationExecutorStageSummaryRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSessionSparkApplicationSqlQueriesRequest(ref SearchSessionSparkApplicationSqlQueriesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSessionSparkApplicationSqlQueryRequest(ref AccessSessionSparkApplicationSqlQueryRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSessionSparkApplicationSqlSparkPlanGraphRequest(ref AccessSessionSparkApplicationSqlSparkPlanGraphRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSessionSparkApplicationStageRddOperationGraphRequest(ref AccessSessionSparkApplicationStageRddOperationGraphRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSessionSparkApplicationEnvironmentInfoRequest(ref AccessSessionSparkApplicationEnvironmentInfoRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SummarizeSessionSparkApplicationJobsRequest(ref SummarizeSessionSparkApplicationJobsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SummarizeSessionSparkApplicationStagesRequest(ref SummarizeSessionSparkApplicationStagesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SummarizeSessionSparkApplicationStageAttemptTasksRequest(ref SummarizeSessionSparkApplicationStageAttemptTasksRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SummarizeSessionSparkApplicationExecutorsRequest(ref SummarizeSessionSparkApplicationExecutorsRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_SearchSessionSparkApplicationNativeSqlQueriesRequest(ref SearchSessionSparkApplicationNativeSqlQueriesRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSessionSparkApplicationNativeSqlQueryRequest(ref AccessSessionSparkApplicationNativeSqlQueryRequest request, ref gaxgrpc::CallSettings settings);

        partial void Modify_AccessSessionSparkApplicationNativeBuildInfoRequest(ref AccessSessionSparkApplicationNativeBuildInfoRequest request, ref gaxgrpc::CallSettings settings);

        /// <summary>The long-running operations client for <c>CreateSession</c>.</summary>
        public override lro::OperationsClient CreateSessionOperationsClient { get; }

        /// <summary>
        /// Create an interactive session asynchronously.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override lro::Operation<Session, SessionOperationMetadata> CreateSession(CreateSessionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateSessionRequest(ref request, ref callSettings);
            return new lro::Operation<Session, SessionOperationMetadata>(_callCreateSession.Sync(request, callSettings), CreateSessionOperationsClient);
        }

        /// <summary>
        /// Create an interactive session asynchronously.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override async stt::Task<lro::Operation<Session, SessionOperationMetadata>> CreateSessionAsync(CreateSessionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_CreateSessionRequest(ref request, ref callSettings);
            return new lro::Operation<Session, SessionOperationMetadata>(await _callCreateSession.Async(request, callSettings).ConfigureAwait(false), CreateSessionOperationsClient);
        }

        /// <summary>
        /// Gets the resource representation for an interactive session.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override Session GetSession(GetSessionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetSessionRequest(ref request, ref callSettings);
            return _callGetSession.Sync(request, callSettings);
        }

        /// <summary>
        /// Gets the resource representation for an interactive session.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<Session> GetSessionAsync(GetSessionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_GetSessionRequest(ref request, ref callSettings);
            return _callGetSession.Async(request, callSettings);
        }

        /// <summary>
        /// Lists interactive sessions.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="Session"/> resources.</returns>
        public override gax::PagedEnumerable<ListSessionsResponse, Session> ListSessions(ListSessionsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListSessionsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<ListSessionsRequest, ListSessionsResponse, Session>(_callListSessions, request, callSettings);
        }

        /// <summary>
        /// Lists interactive sessions.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="Session"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<ListSessionsResponse, Session> ListSessionsAsync(ListSessionsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_ListSessionsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<ListSessionsRequest, ListSessionsResponse, Session>(_callListSessions, request, callSettings);
        }

        /// <summary>The long-running operations client for <c>TerminateSession</c>.</summary>
        public override lro::OperationsClient TerminateSessionOperationsClient { get; }

        /// <summary>
        /// Terminates the interactive session.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override lro::Operation<Session, SessionOperationMetadata> TerminateSession(TerminateSessionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_TerminateSessionRequest(ref request, ref callSettings);
            return new lro::Operation<Session, SessionOperationMetadata>(_callTerminateSession.Sync(request, callSettings), TerminateSessionOperationsClient);
        }

        /// <summary>
        /// Terminates the interactive session.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override async stt::Task<lro::Operation<Session, SessionOperationMetadata>> TerminateSessionAsync(TerminateSessionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_TerminateSessionRequest(ref request, ref callSettings);
            return new lro::Operation<Session, SessionOperationMetadata>(await _callTerminateSession.Async(request, callSettings).ConfigureAwait(false), TerminateSessionOperationsClient);
        }

        /// <summary>The long-running operations client for <c>DeleteSession</c>.</summary>
        public override lro::OperationsClient DeleteSessionOperationsClient { get; }

        /// <summary>
        /// Deletes the interactive session resource. If the session is not in terminal
        /// state, it is terminated, and then deleted.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override lro::Operation<Session, SessionOperationMetadata> DeleteSession(DeleteSessionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_DeleteSessionRequest(ref request, ref callSettings);
            return new lro::Operation<Session, SessionOperationMetadata>(_callDeleteSession.Sync(request, callSettings), DeleteSessionOperationsClient);
        }

        /// <summary>
        /// Deletes the interactive session resource. If the session is not in terminal
        /// state, it is terminated, and then deleted.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override async stt::Task<lro::Operation<Session, SessionOperationMetadata>> DeleteSessionAsync(DeleteSessionRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_DeleteSessionRequest(ref request, ref callSettings);
            return new lro::Operation<Session, SessionOperationMetadata>(await _callDeleteSession.Async(request, callSettings).ConfigureAwait(false), DeleteSessionOperationsClient);
        }

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a session
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SparkApplication"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> SearchSessionSparkApplications(SearchSessionSparkApplicationsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSessionSparkApplicationsRequest, SearchSessionSparkApplicationsResponse, SparkApplication>(_callSearchSessionSparkApplications, request, callSettings);
        }

        /// <summary>
        /// Obtain high level information and list of Spark Applications corresponding
        /// to a session
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SparkApplication"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> SearchSessionSparkApplicationsAsync(SearchSessionSparkApplicationsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSessionSparkApplicationsRequest, SearchSessionSparkApplicationsResponse, SparkApplication>(_callSearchSessionSparkApplications, request, callSettings);
        }

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSessionSparkApplicationResponse AccessSessionSparkApplication(AccessSessionSparkApplicationRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplication.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain high level information corresponding to a single Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSessionSparkApplicationResponse> AccessSessionSparkApplicationAsync(AccessSessionSparkApplicationRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplication.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="JobData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> SearchSessionSparkApplicationJobs(SearchSessionSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationJobsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSessionSparkApplicationJobsRequest, SearchSessionSparkApplicationJobsResponse, JobData>(_callSearchSessionSparkApplicationJobs, request, callSettings);
        }

        /// <summary>
        /// Obtain list of spark jobs corresponding to a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="JobData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> SearchSessionSparkApplicationJobsAsync(SearchSessionSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationJobsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSessionSparkApplicationJobsRequest, SearchSessionSparkApplicationJobsResponse, JobData>(_callSearchSessionSparkApplicationJobs, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSessionSparkApplicationJobResponse AccessSessionSparkApplicationJob(AccessSessionSparkApplicationJobRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationJobRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationJob.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark job for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSessionSparkApplicationJobResponse> AccessSessionSparkApplicationJobAsync(AccessSessionSparkApplicationJobRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationJobRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationJob.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> SearchSessionSparkApplicationStages(SearchSessionSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationStagesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSessionSparkApplicationStagesRequest, SearchSessionSparkApplicationStagesResponse, StageData>(_callSearchSessionSparkApplicationStages, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to stages for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> SearchSessionSparkApplicationStagesAsync(SearchSessionSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationStagesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSessionSparkApplicationStagesRequest, SearchSessionSparkApplicationStagesResponse, StageData>(_callSearchSessionSparkApplicationStages, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="StageData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> SearchSessionSparkApplicationStageAttempts(SearchSessionSparkApplicationStageAttemptsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationStageAttemptsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSessionSparkApplicationStageAttemptsRequest, SearchSessionSparkApplicationStageAttemptsResponse, StageData>(_callSearchSessionSparkApplicationStageAttempts, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempts for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="StageData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> SearchSessionSparkApplicationStageAttemptsAsync(SearchSessionSparkApplicationStageAttemptsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationStageAttemptsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptsRequest, SearchSessionSparkApplicationStageAttemptsResponse, StageData>(_callSearchSessionSparkApplicationStageAttempts, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSessionSparkApplicationStageAttemptResponse AccessSessionSparkApplicationStageAttempt(AccessSessionSparkApplicationStageAttemptRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationStageAttemptRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationStageAttempt.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a spark stage attempt for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSessionSparkApplicationStageAttemptResponse> AccessSessionSparkApplicationStageAttemptAsync(AccessSessionSparkApplicationStageAttemptRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationStageAttemptRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationStageAttempt.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="TaskData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> SearchSessionSparkApplicationStageAttemptTasks(SearchSessionSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationStageAttemptTasksRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSessionSparkApplicationStageAttemptTasksRequest, SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData>(_callSearchSessionSparkApplicationStageAttemptTasks, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to tasks for a spark stage attempt for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="TaskData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> SearchSessionSparkApplicationStageAttemptTasksAsync(SearchSessionSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationStageAttemptTasksRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptTasksRequest, SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData>(_callSearchSessionSparkApplicationStageAttemptTasks, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> SearchSessionSparkApplicationExecutors(SearchSessionSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationExecutorsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSessionSparkApplicationExecutorsRequest, SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary>(_callSearchSessionSparkApplicationExecutors, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to executors for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorSummary"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> SearchSessionSparkApplicationExecutorsAsync(SearchSessionSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationExecutorsRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSessionSparkApplicationExecutorsRequest, SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary>(_callSearchSessionSparkApplicationExecutors, request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSessionSparkApplicationExecutorStageSummary(SearchSessionSparkApplicationExecutorStageSummaryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationExecutorStageSummaryRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSessionSparkApplicationExecutorStageSummaryRequest, SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary>(_callSearchSessionSparkApplicationExecutorStageSummary, request, callSettings);
        }

        /// <summary>
        /// Obtain executor summary with respect to a spark stage attempt.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="ExecutorStageSummary"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> SearchSessionSparkApplicationExecutorStageSummaryAsync(SearchSessionSparkApplicationExecutorStageSummaryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationExecutorStageSummaryRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSessionSparkApplicationExecutorStageSummaryRequest, SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary>(_callSearchSessionSparkApplicationExecutorStageSummary, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSessionSparkApplicationSqlQueries(SearchSessionSparkApplicationSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationSqlQueriesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSessionSparkApplicationSqlQueriesRequest, SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData>(_callSearchSessionSparkApplicationSqlQueries, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="SqlExecutionUiData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> SearchSessionSparkApplicationSqlQueriesAsync(SearchSessionSparkApplicationSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationSqlQueriesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSessionSparkApplicationSqlQueriesRequest, SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData>(_callSearchSessionSparkApplicationSqlQueries, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSessionSparkApplicationSqlQueryResponse AccessSessionSparkApplicationSqlQuery(AccessSessionSparkApplicationSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationSqlQueryRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationSqlQuery.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSessionSparkApplicationSqlQueryResponse> AccessSessionSparkApplicationSqlQueryAsync(AccessSessionSparkApplicationSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationSqlQueryRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationSqlQuery.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSessionSparkApplicationSqlSparkPlanGraphResponse AccessSessionSparkApplicationSqlSparkPlanGraph(AccessSessionSparkApplicationSqlSparkPlanGraphRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationSqlSparkPlanGraphRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationSqlSparkPlanGraph.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain Spark Plan Graph for a Spark Application SQL execution. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSessionSparkApplicationSqlSparkPlanGraphResponse> AccessSessionSparkApplicationSqlSparkPlanGraphAsync(AccessSessionSparkApplicationSqlSparkPlanGraphRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationSqlSparkPlanGraphRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationSqlSparkPlanGraph.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSessionSparkApplicationStageRddOperationGraphResponse AccessSessionSparkApplicationStageRddOperationGraph(AccessSessionSparkApplicationStageRddOperationGraphRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationStageRddOperationGraphRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationStageRddOperationGraph.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain RDD operation graph for a Spark Application Stage. Limits
        /// the number of clusters returned as part of the graph to 10000.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSessionSparkApplicationStageRddOperationGraphResponse> AccessSessionSparkApplicationStageRddOperationGraphAsync(AccessSessionSparkApplicationStageRddOperationGraphRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationStageRddOperationGraphRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationStageRddOperationGraph.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSessionSparkApplicationEnvironmentInfoResponse AccessSessionSparkApplicationEnvironmentInfo(AccessSessionSparkApplicationEnvironmentInfoRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationEnvironmentInfoRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationEnvironmentInfo.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain environment details for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSessionSparkApplicationEnvironmentInfoResponse> AccessSessionSparkApplicationEnvironmentInfoAsync(AccessSessionSparkApplicationEnvironmentInfoRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationEnvironmentInfoRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationEnvironmentInfo.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override SummarizeSessionSparkApplicationJobsResponse SummarizeSessionSparkApplicationJobs(SummarizeSessionSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSessionSparkApplicationJobsRequest(ref request, ref callSettings);
            return _callSummarizeSessionSparkApplicationJobs.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Jobs for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<SummarizeSessionSparkApplicationJobsResponse> SummarizeSessionSparkApplicationJobsAsync(SummarizeSessionSparkApplicationJobsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSessionSparkApplicationJobsRequest(ref request, ref callSettings);
            return _callSummarizeSessionSparkApplicationJobs.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override SummarizeSessionSparkApplicationStagesResponse SummarizeSessionSparkApplicationStages(SummarizeSessionSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSessionSparkApplicationStagesRequest(ref request, ref callSettings);
            return _callSummarizeSessionSparkApplicationStages.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Stages for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<SummarizeSessionSparkApplicationStagesResponse> SummarizeSessionSparkApplicationStagesAsync(SummarizeSessionSparkApplicationStagesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSessionSparkApplicationStagesRequest(ref request, ref callSettings);
            return _callSummarizeSessionSparkApplicationStages.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override SummarizeSessionSparkApplicationStageAttemptTasksResponse SummarizeSessionSparkApplicationStageAttemptTasks(SummarizeSessionSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSessionSparkApplicationStageAttemptTasksRequest(ref request, ref callSettings);
            return _callSummarizeSessionSparkApplicationStageAttemptTasks.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Tasks for a Spark Application Stage Attempt
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<SummarizeSessionSparkApplicationStageAttemptTasksResponse> SummarizeSessionSparkApplicationStageAttemptTasksAsync(SummarizeSessionSparkApplicationStageAttemptTasksRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSessionSparkApplicationStageAttemptTasksRequest(ref request, ref callSettings);
            return _callSummarizeSessionSparkApplicationStageAttemptTasks.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override SummarizeSessionSparkApplicationExecutorsResponse SummarizeSessionSparkApplicationExecutors(SummarizeSessionSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSessionSparkApplicationExecutorsRequest(ref request, ref callSettings);
            return _callSummarizeSessionSparkApplicationExecutors.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain summary of Executor Summary for a Spark Application
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<SummarizeSessionSparkApplicationExecutorsResponse> SummarizeSessionSparkApplicationExecutorsAsync(SummarizeSessionSparkApplicationExecutorsRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SummarizeSessionSparkApplicationExecutorsRequest(ref request, ref callSettings);
            return _callSummarizeSessionSparkApplicationExecutors.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public override gax::PagedEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSessionSparkApplicationNativeSqlQueries(SearchSessionSparkApplicationNativeSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationNativeSqlQueriesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedEnumerable<SearchSessionSparkApplicationNativeSqlQueriesRequest, SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData>(_callSearchSessionSparkApplicationNativeSqlQueries, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native SQL Queries for a Spark Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A pageable asynchronous sequence of <see cref="NativeSqlExecutionUiData"/> resources.</returns>
        public override gax::PagedAsyncEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> SearchSessionSparkApplicationNativeSqlQueriesAsync(SearchSessionSparkApplicationNativeSqlQueriesRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_SearchSessionSparkApplicationNativeSqlQueriesRequest(ref request, ref callSettings);
            return new gaxgrpc::GrpcPagedAsyncEnumerable<SearchSessionSparkApplicationNativeSqlQueriesRequest, SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData>(_callSearchSessionSparkApplicationNativeSqlQueries, request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSessionSparkApplicationNativeSqlQueryResponse AccessSessionSparkApplicationNativeSqlQuery(AccessSessionSparkApplicationNativeSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationNativeSqlQueryRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationNativeSqlQuery.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to a particular Native SQL Query for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSessionSparkApplicationNativeSqlQueryResponse> AccessSessionSparkApplicationNativeSqlQueryAsync(AccessSessionSparkApplicationNativeSqlQueryRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationNativeSqlQueryRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationNativeSqlQuery.Async(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native Build Information for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>The RPC response.</returns>
        public override AccessSessionSparkApplicationNativeBuildInfoResponse AccessSessionSparkApplicationNativeBuildInfo(AccessSessionSparkApplicationNativeBuildInfoRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationNativeBuildInfoRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationNativeBuildInfo.Sync(request, callSettings);
        }

        /// <summary>
        /// Obtain data corresponding to Native Build Information for a Spark
        /// Application.
        /// </summary>
        /// <param name="request">The request object containing all of the parameters for the API call.</param>
        /// <param name="callSettings">If not null, applies overrides to this RPC call.</param>
        /// <returns>A Task containing the RPC response.</returns>
        public override stt::Task<AccessSessionSparkApplicationNativeBuildInfoResponse> AccessSessionSparkApplicationNativeBuildInfoAsync(AccessSessionSparkApplicationNativeBuildInfoRequest request, gaxgrpc::CallSettings callSettings = null)
        {
            Modify_AccessSessionSparkApplicationNativeBuildInfoRequest(ref request, ref callSettings);
            return _callAccessSessionSparkApplicationNativeBuildInfo.Async(request, callSettings);
        }
    }

    public partial class ListSessionsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSessionSparkApplicationsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSessionSparkApplicationJobsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSessionSparkApplicationStagesRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSessionSparkApplicationStageAttemptsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSessionSparkApplicationStageAttemptTasksRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSessionSparkApplicationExecutorsRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSessionSparkApplicationExecutorStageSummaryRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSessionSparkApplicationSqlQueriesRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class SearchSessionSparkApplicationNativeSqlQueriesRequest : gaxgrpc::IPageRequest
    {
    }

    public partial class ListSessionsResponse : gaxgrpc::IPageResponse<Session>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<Session> GetEnumerator() => Sessions.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSessionSparkApplicationsResponse : gaxgrpc::IPageResponse<SparkApplication>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<SparkApplication> GetEnumerator() => SparkApplications.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSessionSparkApplicationJobsResponse : gaxgrpc::IPageResponse<JobData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<JobData> GetEnumerator() => SparkApplicationJobs.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSessionSparkApplicationStagesResponse : gaxgrpc::IPageResponse<StageData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<StageData> GetEnumerator() => SparkApplicationStages.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSessionSparkApplicationStageAttemptsResponse : gaxgrpc::IPageResponse<StageData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<StageData> GetEnumerator() => SparkApplicationStageAttempts.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSessionSparkApplicationStageAttemptTasksResponse : gaxgrpc::IPageResponse<TaskData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<TaskData> GetEnumerator() => SparkApplicationStageAttemptTasks.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSessionSparkApplicationExecutorsResponse : gaxgrpc::IPageResponse<ExecutorSummary>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<ExecutorSummary> GetEnumerator() => SparkApplicationExecutors.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSessionSparkApplicationExecutorStageSummaryResponse : gaxgrpc::IPageResponse<ExecutorStageSummary>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<ExecutorStageSummary> GetEnumerator() => SparkApplicationStageExecutors.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSessionSparkApplicationSqlQueriesResponse : gaxgrpc::IPageResponse<SqlExecutionUiData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<SqlExecutionUiData> GetEnumerator() => SparkApplicationSqlQueries.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public partial class SearchSessionSparkApplicationNativeSqlQueriesResponse : gaxgrpc::IPageResponse<NativeSqlExecutionUiData>
    {
        /// <summary>Returns an enumerator that iterates through the resources in this response.</summary>
        public scg::IEnumerator<NativeSqlExecutionUiData> GetEnumerator() =>
            SparkApplicationNativeSqlQueries.GetEnumerator();

        sc::IEnumerator sc::IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public static partial class SessionController
    {
        public partial class SessionControllerClient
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

    public static partial class SessionController
    {
        public partial class SessionControllerClient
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
