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
using gaav = Google.Ads.AdManager.V1;
using gaxgrpc = Google.Api.Gax.Grpc;
using gpr = Google.Protobuf.Reflection;
using lro = Google.LongRunning;
using proto = Google.Protobuf;
using scg = System.Collections.Generic;
using sys = System;

namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>Static class to provide extension methods to configure API clients.</summary>
    public static partial class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds a singleton <see cref="gaav::AdCategoryServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdCategoryServiceClient(this IServiceCollection services, sys::Action<gaav::AdCategoryServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::AdCategoryServiceClientBuilder builder = new gaav::AdCategoryServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::AdCategoryServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdCategoryServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::AdCategoryServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::AdCategoryServiceClientBuilder builder = new gaav::AdCategoryServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::AdProductServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdProductServiceClient(this IServiceCollection services, sys::Action<gaav::AdProductServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::AdProductServiceClientBuilder builder = new gaav::AdProductServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::AdProductServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdProductServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::AdProductServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::AdProductServiceClientBuilder builder = new gaav::AdProductServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::AdReviewCenterAdServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdReviewCenterAdServiceClient(this IServiceCollection services, sys::Action<gaav::AdReviewCenterAdServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::AdReviewCenterAdServiceClientBuilder builder = new gaav::AdReviewCenterAdServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::AdReviewCenterAdServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdReviewCenterAdServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::AdReviewCenterAdServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::AdReviewCenterAdServiceClientBuilder builder = new gaav::AdReviewCenterAdServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::AdRuleServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdRuleServiceClient(this IServiceCollection services, sys::Action<gaav::AdRuleServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::AdRuleServiceClientBuilder builder = new gaav::AdRuleServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::AdRuleServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdRuleServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::AdRuleServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::AdRuleServiceClientBuilder builder = new gaav::AdRuleServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::AdSpotServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdSpotServiceClient(this IServiceCollection services, sys::Action<gaav::AdSpotServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::AdSpotServiceClientBuilder builder = new gaav::AdSpotServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::AdSpotServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdSpotServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::AdSpotServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::AdSpotServiceClientBuilder builder = new gaav::AdSpotServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::AdUnitServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdUnitServiceClient(this IServiceCollection services, sys::Action<gaav::AdUnitServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::AdUnitServiceClientBuilder builder = new gaav::AdUnitServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::AdUnitServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAdUnitServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::AdUnitServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::AdUnitServiceClientBuilder builder = new gaav::AdUnitServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ApplicationServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddApplicationServiceClient(this IServiceCollection services, sys::Action<gaav::ApplicationServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ApplicationServiceClientBuilder builder = new gaav::ApplicationServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ApplicationServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddApplicationServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ApplicationServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ApplicationServiceClientBuilder builder = new gaav::ApplicationServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::AudienceSegmentCategoryServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAudienceSegmentCategoryServiceClient(this IServiceCollection services, sys::Action<gaav::AudienceSegmentCategoryServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::AudienceSegmentCategoryServiceClientBuilder builder = new gaav::AudienceSegmentCategoryServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::AudienceSegmentCategoryServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAudienceSegmentCategoryServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::AudienceSegmentCategoryServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::AudienceSegmentCategoryServiceClientBuilder builder = new gaav::AudienceSegmentCategoryServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::AudienceSegmentServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAudienceSegmentServiceClient(this IServiceCollection services, sys::Action<gaav::AudienceSegmentServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::AudienceSegmentServiceClientBuilder builder = new gaav::AudienceSegmentServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::AudienceSegmentServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddAudienceSegmentServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::AudienceSegmentServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::AudienceSegmentServiceClientBuilder builder = new gaav::AudienceSegmentServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::BandwidthGroupServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddBandwidthGroupServiceClient(this IServiceCollection services, sys::Action<gaav::BandwidthGroupServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::BandwidthGroupServiceClientBuilder builder = new gaav::BandwidthGroupServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::BandwidthGroupServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddBandwidthGroupServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::BandwidthGroupServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::BandwidthGroupServiceClientBuilder builder = new gaav::BandwidthGroupServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::BidderServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddBidderServiceClient(this IServiceCollection services, sys::Action<gaav::BidderServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::BidderServiceClientBuilder builder = new gaav::BidderServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::BidderServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddBidderServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::BidderServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::BidderServiceClientBuilder builder = new gaav::BidderServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::BreakTemplateServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddBreakTemplateServiceClient(this IServiceCollection services, sys::Action<gaav::BreakTemplateServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::BreakTemplateServiceClientBuilder builder = new gaav::BreakTemplateServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::BreakTemplateServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddBreakTemplateServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::BreakTemplateServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::BreakTemplateServiceClientBuilder builder = new gaav::BreakTemplateServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::BrowserLanguageServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddBrowserLanguageServiceClient(this IServiceCollection services, sys::Action<gaav::BrowserLanguageServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::BrowserLanguageServiceClientBuilder builder = new gaav::BrowserLanguageServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::BrowserLanguageServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddBrowserLanguageServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::BrowserLanguageServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::BrowserLanguageServiceClientBuilder builder = new gaav::BrowserLanguageServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::BrowserServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddBrowserServiceClient(this IServiceCollection services, sys::Action<gaav::BrowserServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::BrowserServiceClientBuilder builder = new gaav::BrowserServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::BrowserServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddBrowserServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::BrowserServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::BrowserServiceClientBuilder builder = new gaav::BrowserServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CdnConfigServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCdnConfigServiceClient(this IServiceCollection services, sys::Action<gaav::CdnConfigServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::CdnConfigServiceClientBuilder builder = new gaav::CdnConfigServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CdnConfigServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCdnConfigServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::CdnConfigServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::CdnConfigServiceClientBuilder builder = new gaav::CdnConfigServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ChangeEventServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddChangeEventServiceClient(this IServiceCollection services, sys::Action<gaav::ChangeEventServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ChangeEventServiceClientBuilder builder = new gaav::ChangeEventServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ChangeEventServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddChangeEventServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ChangeEventServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ChangeEventServiceClientBuilder builder = new gaav::ChangeEventServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ChildPublisherServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddChildPublisherServiceClient(this IServiceCollection services, sys::Action<gaav::ChildPublisherServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ChildPublisherServiceClientBuilder builder = new gaav::ChildPublisherServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ChildPublisherServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddChildPublisherServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ChildPublisherServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ChildPublisherServiceClientBuilder builder = new gaav::ChildPublisherServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CmsMetadataKeyServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCmsMetadataKeyServiceClient(this IServiceCollection services, sys::Action<gaav::CmsMetadataKeyServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::CmsMetadataKeyServiceClientBuilder builder = new gaav::CmsMetadataKeyServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CmsMetadataKeyServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCmsMetadataKeyServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::CmsMetadataKeyServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::CmsMetadataKeyServiceClientBuilder builder = new gaav::CmsMetadataKeyServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CmsMetadataValueServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCmsMetadataValueServiceClient(this IServiceCollection services, sys::Action<gaav::CmsMetadataValueServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::CmsMetadataValueServiceClientBuilder builder = new gaav::CmsMetadataValueServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CmsMetadataValueServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCmsMetadataValueServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::CmsMetadataValueServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::CmsMetadataValueServiceClientBuilder builder = new gaav::CmsMetadataValueServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::CompanyServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCompanyServiceClient(this IServiceCollection services, sys::Action<gaav::CompanyServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::CompanyServiceClientBuilder builder = new gaav::CompanyServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::CompanyServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCompanyServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::CompanyServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::CompanyServiceClientBuilder builder = new gaav::CompanyServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::ContactServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddContactServiceClient(this IServiceCollection services, sys::Action<gaav::ContactServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ContactServiceClientBuilder builder = new gaav::ContactServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::ContactServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddContactServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ContactServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ContactServiceClientBuilder builder = new gaav::ContactServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ContentBundleServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddContentBundleServiceClient(this IServiceCollection services, sys::Action<gaav::ContentBundleServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ContentBundleServiceClientBuilder builder = new gaav::ContentBundleServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ContentBundleServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddContentBundleServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ContentBundleServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ContentBundleServiceClientBuilder builder = new gaav::ContentBundleServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ContentLabelServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddContentLabelServiceClient(this IServiceCollection services, sys::Action<gaav::ContentLabelServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ContentLabelServiceClientBuilder builder = new gaav::ContentLabelServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ContentLabelServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddContentLabelServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ContentLabelServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ContentLabelServiceClientBuilder builder = new gaav::ContentLabelServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::ContentServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddContentServiceClient(this IServiceCollection services, sys::Action<gaav::ContentServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ContentServiceClientBuilder builder = new gaav::ContentServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::ContentServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddContentServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ContentServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ContentServiceClientBuilder builder = new gaav::ContentServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CreativeServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCreativeServiceClient(this IServiceCollection services, sys::Action<gaav::CreativeServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::CreativeServiceClientBuilder builder = new gaav::CreativeServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CreativeServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCreativeServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::CreativeServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::CreativeServiceClientBuilder builder = new gaav::CreativeServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CreativeSetServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCreativeSetServiceClient(this IServiceCollection services, sys::Action<gaav::CreativeSetServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::CreativeSetServiceClientBuilder builder = new gaav::CreativeSetServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CreativeSetServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCreativeSetServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::CreativeSetServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::CreativeSetServiceClientBuilder builder = new gaav::CreativeSetServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CreativeTemplateServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCreativeTemplateServiceClient(this IServiceCollection services, sys::Action<gaav::CreativeTemplateServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::CreativeTemplateServiceClientBuilder builder = new gaav::CreativeTemplateServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CreativeTemplateServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCreativeTemplateServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::CreativeTemplateServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::CreativeTemplateServiceClientBuilder builder = new gaav::CreativeTemplateServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CreativeWrapperServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCreativeWrapperServiceClient(this IServiceCollection services, sys::Action<gaav::CreativeWrapperServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::CreativeWrapperServiceClientBuilder builder = new gaav::CreativeWrapperServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CreativeWrapperServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCreativeWrapperServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::CreativeWrapperServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::CreativeWrapperServiceClientBuilder builder = new gaav::CreativeWrapperServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CustomFieldServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCustomFieldServiceClient(this IServiceCollection services, sys::Action<gaav::CustomFieldServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::CustomFieldServiceClientBuilder builder = new gaav::CustomFieldServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CustomFieldServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCustomFieldServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::CustomFieldServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::CustomFieldServiceClientBuilder builder = new gaav::CustomFieldServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CustomTargetingKeyServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCustomTargetingKeyServiceClient(this IServiceCollection services, sys::Action<gaav::CustomTargetingKeyServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::CustomTargetingKeyServiceClientBuilder builder = new gaav::CustomTargetingKeyServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CustomTargetingKeyServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCustomTargetingKeyServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::CustomTargetingKeyServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::CustomTargetingKeyServiceClientBuilder builder = new gaav::CustomTargetingKeyServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CustomTargetingValueServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCustomTargetingValueServiceClient(this IServiceCollection services, sys::Action<gaav::CustomTargetingValueServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::CustomTargetingValueServiceClientBuilder builder = new gaav::CustomTargetingValueServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::CustomTargetingValueServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddCustomTargetingValueServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::CustomTargetingValueServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::CustomTargetingValueServiceClientBuilder builder = new gaav::CustomTargetingValueServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DaiAuthenticationKeyServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDaiAuthenticationKeyServiceClient(this IServiceCollection services, sys::Action<gaav::DaiAuthenticationKeyServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::DaiAuthenticationKeyServiceClientBuilder builder = new gaav::DaiAuthenticationKeyServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DaiAuthenticationKeyServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDaiAuthenticationKeyServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::DaiAuthenticationKeyServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::DaiAuthenticationKeyServiceClientBuilder builder = new gaav::DaiAuthenticationKeyServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DaiEncodingProfileServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDaiEncodingProfileServiceClient(this IServiceCollection services, sys::Action<gaav::DaiEncodingProfileServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::DaiEncodingProfileServiceClientBuilder builder = new gaav::DaiEncodingProfileServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DaiEncodingProfileServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDaiEncodingProfileServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::DaiEncodingProfileServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::DaiEncodingProfileServiceClientBuilder builder = new gaav::DaiEncodingProfileServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DaiSessionServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDaiSessionServiceClient(this IServiceCollection services, sys::Action<gaav::DaiSessionServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::DaiSessionServiceClientBuilder builder = new gaav::DaiSessionServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DaiSessionServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDaiSessionServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::DaiSessionServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::DaiSessionServiceClientBuilder builder = new gaav::DaiSessionServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DeviceCapabilityServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDeviceCapabilityServiceClient(this IServiceCollection services, sys::Action<gaav::DeviceCapabilityServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::DeviceCapabilityServiceClientBuilder builder = new gaav::DeviceCapabilityServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DeviceCapabilityServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDeviceCapabilityServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::DeviceCapabilityServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::DeviceCapabilityServiceClientBuilder builder = new gaav::DeviceCapabilityServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DeviceCategoryServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDeviceCategoryServiceClient(this IServiceCollection services, sys::Action<gaav::DeviceCategoryServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::DeviceCategoryServiceClientBuilder builder = new gaav::DeviceCategoryServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DeviceCategoryServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDeviceCategoryServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::DeviceCategoryServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::DeviceCategoryServiceClientBuilder builder = new gaav::DeviceCategoryServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DeviceManufacturerServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDeviceManufacturerServiceClient(this IServiceCollection services, sys::Action<gaav::DeviceManufacturerServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::DeviceManufacturerServiceClientBuilder builder = new gaav::DeviceManufacturerServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::DeviceManufacturerServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddDeviceManufacturerServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::DeviceManufacturerServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::DeviceManufacturerServiceClientBuilder builder = new gaav::DeviceManufacturerServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::EntitySignalsMappingServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddEntitySignalsMappingServiceClient(this IServiceCollection services, sys::Action<gaav::EntitySignalsMappingServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::EntitySignalsMappingServiceClientBuilder builder = new gaav::EntitySignalsMappingServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::EntitySignalsMappingServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddEntitySignalsMappingServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::EntitySignalsMappingServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::EntitySignalsMappingServiceClientBuilder builder = new gaav::EntitySignalsMappingServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ExchangeAdvertiserServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddExchangeAdvertiserServiceClient(this IServiceCollection services, sys::Action<gaav::ExchangeAdvertiserServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ExchangeAdvertiserServiceClientBuilder builder = new gaav::ExchangeAdvertiserServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ExchangeAdvertiserServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddExchangeAdvertiserServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ExchangeAdvertiserServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ExchangeAdvertiserServiceClientBuilder builder = new gaav::ExchangeAdvertiserServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ExchangeBrandServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddExchangeBrandServiceClient(this IServiceCollection services, sys::Action<gaav::ExchangeBrandServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ExchangeBrandServiceClientBuilder builder = new gaav::ExchangeBrandServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ExchangeBrandServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddExchangeBrandServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ExchangeBrandServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ExchangeBrandServiceClientBuilder builder = new gaav::ExchangeBrandServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ForecastAdjustmentServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddForecastAdjustmentServiceClient(this IServiceCollection services, sys::Action<gaav::ForecastAdjustmentServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ForecastAdjustmentServiceClientBuilder builder = new gaav::ForecastAdjustmentServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ForecastAdjustmentServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddForecastAdjustmentServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ForecastAdjustmentServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ForecastAdjustmentServiceClientBuilder builder = new gaav::ForecastAdjustmentServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ForecastServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddForecastServiceClient(this IServiceCollection services, sys::Action<gaav::ForecastServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ForecastServiceClientBuilder builder = new gaav::ForecastServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ForecastServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddForecastServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ForecastServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ForecastServiceClientBuilder builder = new gaav::ForecastServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::GeoTargetServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddGeoTargetServiceClient(this IServiceCollection services, sys::Action<gaav::GeoTargetServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::GeoTargetServiceClientBuilder builder = new gaav::GeoTargetServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::GeoTargetServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddGeoTargetServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::GeoTargetServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::GeoTargetServiceClientBuilder builder = new gaav::GeoTargetServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::LabelServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLabelServiceClient(this IServiceCollection services, sys::Action<gaav::LabelServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::LabelServiceClientBuilder builder = new gaav::LabelServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::LabelServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLabelServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::LabelServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::LabelServiceClientBuilder builder = new gaav::LabelServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::LineItemCreativeAssociationServiceClient"/> to <paramref name="services"/>
        /// .
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLineItemCreativeAssociationServiceClient(this IServiceCollection services, sys::Action<gaav::LineItemCreativeAssociationServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::LineItemCreativeAssociationServiceClientBuilder builder = new gaav::LineItemCreativeAssociationServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::LineItemCreativeAssociationServiceClient"/> to <paramref name="services"/>
        /// .
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLineItemCreativeAssociationServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::LineItemCreativeAssociationServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::LineItemCreativeAssociationServiceClientBuilder builder = new gaav::LineItemCreativeAssociationServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::LineItemServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLineItemServiceClient(this IServiceCollection services, sys::Action<gaav::LineItemServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::LineItemServiceClientBuilder builder = new gaav::LineItemServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::LineItemServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLineItemServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::LineItemServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::LineItemServiceClientBuilder builder = new gaav::LineItemServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::LineItemTemplateServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLineItemTemplateServiceClient(this IServiceCollection services, sys::Action<gaav::LineItemTemplateServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::LineItemTemplateServiceClientBuilder builder = new gaav::LineItemTemplateServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::LineItemTemplateServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLineItemTemplateServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::LineItemTemplateServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::LineItemTemplateServiceClientBuilder builder = new gaav::LineItemTemplateServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::LinkedDeviceServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLinkedDeviceServiceClient(this IServiceCollection services, sys::Action<gaav::LinkedDeviceServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::LinkedDeviceServiceClientBuilder builder = new gaav::LinkedDeviceServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::LinkedDeviceServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLinkedDeviceServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::LinkedDeviceServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::LinkedDeviceServiceClientBuilder builder = new gaav::LinkedDeviceServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::LiveStreamServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLiveStreamServiceClient(this IServiceCollection services, sys::Action<gaav::LiveStreamServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::LiveStreamServiceClientBuilder builder = new gaav::LiveStreamServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::LiveStreamServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddLiveStreamServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::LiveStreamServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::LiveStreamServiceClientBuilder builder = new gaav::LiveStreamServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::McmEarningsServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddMcmEarningsServiceClient(this IServiceCollection services, sys::Action<gaav::McmEarningsServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::McmEarningsServiceClientBuilder builder = new gaav::McmEarningsServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::McmEarningsServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddMcmEarningsServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::McmEarningsServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::McmEarningsServiceClientBuilder builder = new gaav::McmEarningsServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::MobileCarrierServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddMobileCarrierServiceClient(this IServiceCollection services, sys::Action<gaav::MobileCarrierServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::MobileCarrierServiceClientBuilder builder = new gaav::MobileCarrierServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::MobileCarrierServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddMobileCarrierServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::MobileCarrierServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::MobileCarrierServiceClientBuilder builder = new gaav::MobileCarrierServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::MobileDeviceServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddMobileDeviceServiceClient(this IServiceCollection services, sys::Action<gaav::MobileDeviceServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::MobileDeviceServiceClientBuilder builder = new gaav::MobileDeviceServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::MobileDeviceServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddMobileDeviceServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::MobileDeviceServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::MobileDeviceServiceClientBuilder builder = new gaav::MobileDeviceServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::MobileDeviceSubmodelServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddMobileDeviceSubmodelServiceClient(this IServiceCollection services, sys::Action<gaav::MobileDeviceSubmodelServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::MobileDeviceSubmodelServiceClientBuilder builder = new gaav::MobileDeviceSubmodelServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::MobileDeviceSubmodelServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddMobileDeviceSubmodelServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::MobileDeviceSubmodelServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::MobileDeviceSubmodelServiceClientBuilder builder = new gaav::MobileDeviceSubmodelServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::NativeStyleServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddNativeStyleServiceClient(this IServiceCollection services, sys::Action<gaav::NativeStyleServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::NativeStyleServiceClientBuilder builder = new gaav::NativeStyleServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::NativeStyleServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddNativeStyleServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::NativeStyleServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::NativeStyleServiceClientBuilder builder = new gaav::NativeStyleServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::NetworkServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddNetworkServiceClient(this IServiceCollection services, sys::Action<gaav::NetworkServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::NetworkServiceClientBuilder builder = new gaav::NetworkServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::NetworkServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddNetworkServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::NetworkServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::NetworkServiceClientBuilder builder = new gaav::NetworkServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::OperatingSystemServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddOperatingSystemServiceClient(this IServiceCollection services, sys::Action<gaav::OperatingSystemServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::OperatingSystemServiceClientBuilder builder = new gaav::OperatingSystemServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::OperatingSystemServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddOperatingSystemServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::OperatingSystemServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::OperatingSystemServiceClientBuilder builder = new gaav::OperatingSystemServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::OperatingSystemVersionServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddOperatingSystemVersionServiceClient(this IServiceCollection services, sys::Action<gaav::OperatingSystemVersionServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::OperatingSystemVersionServiceClientBuilder builder = new gaav::OperatingSystemVersionServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::OperatingSystemVersionServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddOperatingSystemVersionServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::OperatingSystemVersionServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::OperatingSystemVersionServiceClientBuilder builder = new gaav::OperatingSystemVersionServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::OrderServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddOrderServiceClient(this IServiceCollection services, sys::Action<gaav::OrderServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::OrderServiceClientBuilder builder = new gaav::OrderServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::OrderServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddOrderServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::OrderServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::OrderServiceClientBuilder builder = new gaav::OrderServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::PartnerServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddPartnerServiceClient(this IServiceCollection services, sys::Action<gaav::PartnerServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::PartnerServiceClientBuilder builder = new gaav::PartnerServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::PartnerServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddPartnerServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::PartnerServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::PartnerServiceClientBuilder builder = new gaav::PartnerServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::PlacementServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddPlacementServiceClient(this IServiceCollection services, sys::Action<gaav::PlacementServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::PlacementServiceClientBuilder builder = new gaav::PlacementServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::PlacementServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddPlacementServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::PlacementServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::PlacementServiceClientBuilder builder = new gaav::PlacementServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::PricingRuleServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddPricingRuleServiceClient(this IServiceCollection services, sys::Action<gaav::PricingRuleServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::PricingRuleServiceClientBuilder builder = new gaav::PricingRuleServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::PricingRuleServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddPricingRuleServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::PricingRuleServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::PricingRuleServiceClientBuilder builder = new gaav::PricingRuleServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::PrivateAuctionDealServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddPrivateAuctionDealServiceClient(this IServiceCollection services, sys::Action<gaav::PrivateAuctionDealServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::PrivateAuctionDealServiceClientBuilder builder = new gaav::PrivateAuctionDealServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::PrivateAuctionDealServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddPrivateAuctionDealServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::PrivateAuctionDealServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::PrivateAuctionDealServiceClientBuilder builder = new gaav::PrivateAuctionDealServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::PrivateAuctionServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddPrivateAuctionServiceClient(this IServiceCollection services, sys::Action<gaav::PrivateAuctionServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::PrivateAuctionServiceClientBuilder builder = new gaav::PrivateAuctionServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::PrivateAuctionServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddPrivateAuctionServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::PrivateAuctionServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::PrivateAuctionServiceClientBuilder builder = new gaav::PrivateAuctionServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ProgrammaticBuyerServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddProgrammaticBuyerServiceClient(this IServiceCollection services, sys::Action<gaav::ProgrammaticBuyerServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ProgrammaticBuyerServiceClientBuilder builder = new gaav::ProgrammaticBuyerServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ProgrammaticBuyerServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddProgrammaticBuyerServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ProgrammaticBuyerServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ProgrammaticBuyerServiceClientBuilder builder = new gaav::ProgrammaticBuyerServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ProposalLineItemServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddProposalLineItemServiceClient(this IServiceCollection services, sys::Action<gaav::ProposalLineItemServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ProposalLineItemServiceClientBuilder builder = new gaav::ProposalLineItemServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ProposalLineItemServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddProposalLineItemServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ProposalLineItemServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ProposalLineItemServiceClientBuilder builder = new gaav::ProposalLineItemServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ProposalServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddProposalServiceClient(this IServiceCollection services, sys::Action<gaav::ProposalServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ProposalServiceClientBuilder builder = new gaav::ProposalServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ProposalServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddProposalServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ProposalServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ProposalServiceClientBuilder builder = new gaav::ProposalServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::ReportServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddReportServiceClient(this IServiceCollection services, sys::Action<gaav::ReportServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ReportServiceClientBuilder builder = new gaav::ReportServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::ReportServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddReportServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ReportServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ReportServiceClientBuilder builder = new gaav::ReportServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::RichMediaAdsCompanyServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddRichMediaAdsCompanyServiceClient(this IServiceCollection services, sys::Action<gaav::RichMediaAdsCompanyServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::RichMediaAdsCompanyServiceClientBuilder builder = new gaav::RichMediaAdsCompanyServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::RichMediaAdsCompanyServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddRichMediaAdsCompanyServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::RichMediaAdsCompanyServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::RichMediaAdsCompanyServiceClientBuilder builder = new gaav::RichMediaAdsCompanyServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::RoleServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddRoleServiceClient(this IServiceCollection services, sys::Action<gaav::RoleServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::RoleServiceClientBuilder builder = new gaav::RoleServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::RoleServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddRoleServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::RoleServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::RoleServiceClientBuilder builder = new gaav::RoleServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::SiteServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddSiteServiceClient(this IServiceCollection services, sys::Action<gaav::SiteServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::SiteServiceClientBuilder builder = new gaav::SiteServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::SiteServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddSiteServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::SiteServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::SiteServiceClientBuilder builder = new gaav::SiteServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::SlateServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddSlateServiceClient(this IServiceCollection services, sys::Action<gaav::SlateServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::SlateServiceClientBuilder builder = new gaav::SlateServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::SlateServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddSlateServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::SlateServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::SlateServiceClientBuilder builder = new gaav::SlateServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::SuggestedAdUnitServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddSuggestedAdUnitServiceClient(this IServiceCollection services, sys::Action<gaav::SuggestedAdUnitServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::SuggestedAdUnitServiceClientBuilder builder = new gaav::SuggestedAdUnitServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::SuggestedAdUnitServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddSuggestedAdUnitServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::SuggestedAdUnitServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::SuggestedAdUnitServiceClientBuilder builder = new gaav::SuggestedAdUnitServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::TargetingPresetServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddTargetingPresetServiceClient(this IServiceCollection services, sys::Action<gaav::TargetingPresetServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::TargetingPresetServiceClientBuilder builder = new gaav::TargetingPresetServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::TargetingPresetServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddTargetingPresetServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::TargetingPresetServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::TargetingPresetServiceClientBuilder builder = new gaav::TargetingPresetServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::TaxonomyCategoryServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddTaxonomyCategoryServiceClient(this IServiceCollection services, sys::Action<gaav::TaxonomyCategoryServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::TaxonomyCategoryServiceClientBuilder builder = new gaav::TaxonomyCategoryServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::TaxonomyCategoryServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddTaxonomyCategoryServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::TaxonomyCategoryServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::TaxonomyCategoryServiceClientBuilder builder = new gaav::TaxonomyCategoryServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::TeamServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddTeamServiceClient(this IServiceCollection services, sys::Action<gaav::TeamServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::TeamServiceClientBuilder builder = new gaav::TeamServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::TeamServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddTeamServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::TeamServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::TeamServiceClientBuilder builder = new gaav::TeamServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ThirdPartyCompanyServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddThirdPartyCompanyServiceClient(this IServiceCollection services, sys::Action<gaav::ThirdPartyCompanyServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ThirdPartyCompanyServiceClientBuilder builder = new gaav::ThirdPartyCompanyServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ThirdPartyCompanyServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddThirdPartyCompanyServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ThirdPartyCompanyServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ThirdPartyCompanyServiceClientBuilder builder = new gaav::ThirdPartyCompanyServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::TrafficForecastSegmentServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddTrafficForecastSegmentServiceClient(this IServiceCollection services, sys::Action<gaav::TrafficForecastSegmentServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::TrafficForecastSegmentServiceClientBuilder builder = new gaav::TrafficForecastSegmentServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::TrafficForecastSegmentServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddTrafficForecastSegmentServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::TrafficForecastSegmentServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::TrafficForecastSegmentServiceClientBuilder builder = new gaav::TrafficForecastSegmentServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::UserServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddUserServiceClient(this IServiceCollection services, sys::Action<gaav::UserServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::UserServiceClientBuilder builder = new gaav::UserServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>Adds a singleton <see cref="gaav::UserServiceClient"/> to <paramref name="services"/>.</summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddUserServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::UserServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::UserServiceClientBuilder builder = new gaav::UserServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ViewabilityProviderServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddViewabilityProviderServiceClient(this IServiceCollection services, sys::Action<gaav::ViewabilityProviderServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::ViewabilityProviderServiceClientBuilder builder = new gaav::ViewabilityProviderServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::ViewabilityProviderServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddViewabilityProviderServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::ViewabilityProviderServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::ViewabilityProviderServiceClientBuilder builder = new gaav::ViewabilityProviderServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::YieldGroupServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddYieldGroupServiceClient(this IServiceCollection services, sys::Action<gaav::YieldGroupServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::YieldGroupServiceClientBuilder builder = new gaav::YieldGroupServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::YieldGroupServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddYieldGroupServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::YieldGroupServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::YieldGroupServiceClientBuilder builder = new gaav::YieldGroupServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::YieldPartnerServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddYieldPartnerServiceClient(this IServiceCollection services, sys::Action<gaav::YieldPartnerServiceClientBuilder> action = null) =>
            services.AddSingleton(provider =>
            {
                gaav::YieldPartnerServiceClientBuilder builder = new gaav::YieldPartnerServiceClientBuilder();
                action?.Invoke(builder);
                return builder.Build(provider);
            });

        /// <summary>
        /// Adds a singleton <see cref="gaav::YieldPartnerServiceClient"/> to <paramref name="services"/>.
        /// </summary>
        /// <param name="services">
        /// The service collection to add the client to. The services are used to configure the client when requested.
        /// </param>
        /// <param name="action">
        /// An optional action to invoke on the client builder. This is invoked before services from
        /// <paramref name="services"/> are used.
        /// </param>
        public static IServiceCollection AddYieldPartnerServiceClient(this IServiceCollection services, sys::Action<sys::IServiceProvider, gaav::YieldPartnerServiceClientBuilder> action) =>
            services.AddSingleton(provider =>
            {
                gaav::YieldPartnerServiceClientBuilder builder = new gaav::YieldPartnerServiceClientBuilder();
                action?.Invoke(provider, builder);
                return builder.Build(provider);
            });
    }
}
