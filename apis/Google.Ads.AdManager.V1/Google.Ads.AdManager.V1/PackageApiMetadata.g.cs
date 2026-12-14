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
using gaxgrpc = Google.Api.Gax.Grpc;
using gpr = Google.Protobuf.Reflection;
using lro = Google.LongRunning;
using proto = Google.Protobuf;
using scg = System.Collections.Generic;

namespace Google.Ads.AdManager.V1
{
    /// <summary>Static class to provide common access to package-wide API metadata.</summary>
    internal static class PackageApiMetadata
    {
        /// <summary>The <see cref="gaxgrpc::ApiMetadata"/> for services in this package.</summary>
        internal static gaxgrpc::ApiMetadata ApiMetadata { get; } = new gaxgrpc::ApiMetadata("Google.Ads.AdManager.V1", GetFileDescriptors)
            .WithRequestNumericEnumJsonEncoding(true)
            .WithHttpRuleOverrides(new scg::Dictionary<string, proto::ByteString>
            {
                {
                    "google.longrunning.Operations.CancelOperation",
                    // { "post": "/v1/{name=networks/*/operations/reports/runs/*}:cancel" }
                    proto::ByteString.FromBase64("IjYvdjEve25hbWU9bmV0d29ya3MvKi9vcGVyYXRpb25zL3JlcG9ydHMvcnVucy8qfTpjYW5jZWw=")
                },
                {
                    "google.longrunning.Operations.GetOperation",
                    // { "get": "/v1/{name=networks/*/operations/reports/runs/*}" }
                    proto::ByteString.FromBase64("Ei8vdjEve25hbWU9bmV0d29ya3MvKi9vcGVyYXRpb25zL3JlcG9ydHMvcnVucy8qfQ==")
                },
            });

        private static scg::IEnumerable<gpr::FileDescriptor> GetFileDescriptors()
        {
            yield return AdBreakOptimizationTypeEnumReflection.Descriptor;
            yield return AdCategoryEnumsReflection.Descriptor;
            yield return AdCategoryMessagesReflection.Descriptor;
            yield return AdCategoryServiceReflection.Descriptor;
            yield return AdProductEnumsReflection.Descriptor;
            yield return AdProductMessagesReflection.Descriptor;
            yield return AdProductServiceReflection.Descriptor;
            yield return AdReviewCenterAdEnumsReflection.Descriptor;
            yield return AdReviewCenterAdMessagesReflection.Descriptor;
            yield return AdReviewCenterAdServiceReflection.Descriptor;
            yield return AdRuleEnumsReflection.Descriptor;
            yield return AdRuleFillOrderDirectionEnumReflection.Descriptor;
            yield return AdRuleMessagesReflection.Descriptor;
            yield return AdRuleServiceReflection.Descriptor;
            yield return AdRuleSlotBehaviorEnumReflection.Descriptor;
            yield return AdRuleSlotBumperEnumReflection.Descriptor;
            yield return AdRuleSlotMidrollFrequencyTypeEnumReflection.Descriptor;
            yield return AdSpotFillTypeEnumReflection.Descriptor;
            yield return AdSpotMessagesReflection.Descriptor;
            yield return AdSpotServiceReflection.Descriptor;
            yield return AdSpotTargetingTypeEnumReflection.Descriptor;
            yield return AdUnitEnumsReflection.Descriptor;
            yield return AdUnitMessagesReflection.Descriptor;
            yield return AdUnitServiceReflection.Descriptor;
            yield return AdvertiserBrandSelectorReflection.Descriptor;
            yield return AllocationDeliveryProfileMessagesReflection.Descriptor;
            yield return ApplicationEnumsReflection.Descriptor;
            yield return ApplicationMessagesReflection.Descriptor;
            yield return ApplicationServiceReflection.Descriptor;
            yield return AppliedLabelReflection.Descriptor;
            yield return AssetEnumsReflection.Descriptor;
            yield return AssetMessagesReflection.Descriptor;
            yield return AudienceSegmentCategoryMessagesReflection.Descriptor;
            yield return AudienceSegmentCategoryServiceReflection.Descriptor;
            yield return AudienceSegmentEnumsReflection.Descriptor;
            yield return AudienceSegmentMessagesReflection.Descriptor;
            yield return AudienceSegmentServiceReflection.Descriptor;
            yield return BandwidthGroupMessagesReflection.Descriptor;
            yield return BandwidthGroupServiceReflection.Descriptor;
            yield return BidderMessagesReflection.Descriptor;
            yield return BidderServiceReflection.Descriptor;
            yield return BrandLiftPartnerEnumReflection.Descriptor;
            yield return BreakTemplateMessagesReflection.Descriptor;
            yield return BreakTemplateServiceReflection.Descriptor;
            yield return BrowserLanguageMessagesReflection.Descriptor;
            yield return BrowserLanguageServiceReflection.Descriptor;
            yield return BrowserMessagesReflection.Descriptor;
            yield return BrowserServiceReflection.Descriptor;
            yield return BuyerTypeEnumReflection.Descriptor;
            yield return CdnConfigMessagesReflection.Descriptor;
            yield return CdnConfigServiceReflection.Descriptor;
            yield return CdnConfigStatusEnumReflection.Descriptor;
            yield return CdnConfigTypeEnumReflection.Descriptor;
            yield return CdnSecurityPolicyEnumReflection.Descriptor;
            yield return CdnSecurityPolicyOriginForwardingEnumReflection.Descriptor;
            yield return ChangeEventEnumsReflection.Descriptor;
            yield return ChangeEventMessagesReflection.Descriptor;
            yield return ChangeEventServiceReflection.Descriptor;
            yield return ChildContentEligibilityEnumReflection.Descriptor;
            yield return ChildPublisherMessagesReflection.Descriptor;
            yield return ChildPublisherServiceReflection.Descriptor;
            yield return CmsMetadataKeyEnumsReflection.Descriptor;
            yield return CmsMetadataKeyMessagesReflection.Descriptor;
            yield return CmsMetadataKeyServiceReflection.Descriptor;
            yield return CmsMetadataValueEnumsReflection.Descriptor;
            yield return CmsMetadataValueMessagesReflection.Descriptor;
            yield return CmsMetadataValueServiceReflection.Descriptor;
            yield return CompanyEnumsReflection.Descriptor;
            yield return CompanyMessagesReflection.Descriptor;
            yield return CompanyServiceReflection.Descriptor;
            yield return ContactEnumsReflection.Descriptor;
            yield return ContactMessagesReflection.Descriptor;
            yield return ContactServiceReflection.Descriptor;
            yield return ContentBundleEnumsReflection.Descriptor;
            yield return ContentBundleMessagesReflection.Descriptor;
            yield return ContentBundleServiceReflection.Descriptor;
            yield return ContentEnumsReflection.Descriptor;
            yield return ContentLabelMessagesReflection.Descriptor;
            yield return ContentLabelServiceReflection.Descriptor;
            yield return ContentMessagesReflection.Descriptor;
            yield return ContentServiceReflection.Descriptor;
            yield return ConversionEventEnumReflection.Descriptor;
            yield return CreativeAssetReflection.Descriptor;
            yield return CreativeEnumsReflection.Descriptor;
            yield return CreativeMessagesReflection.Descriptor;
            yield return CreativePlaceholderReflection.Descriptor;
            yield return CreativeServiceReflection.Descriptor;
            yield return CreativeSetMessagesReflection.Descriptor;
            yield return CreativeSetServiceReflection.Descriptor;
            yield return CreativeTargetingReflection.Descriptor;
            yield return CreativeTemplateEnumsReflection.Descriptor;
            yield return CreativeTemplateMessagesReflection.Descriptor;
            yield return CreativeTemplateServiceReflection.Descriptor;
            yield return CreativeTemplateVariableUrlTypeEnumReflection.Descriptor;
            yield return CreativeThirdPartyDataDeclarationStatusEnumReflection.Descriptor;
            yield return CreativeWrapperEnumsReflection.Descriptor;
            yield return CreativeWrapperMessagesReflection.Descriptor;
            yield return CreativeWrapperServiceReflection.Descriptor;
            yield return CustomCreativeAssetReflection.Descriptor;
            yield return CustomFieldEnumsReflection.Descriptor;
            yield return CustomFieldMessagesReflection.Descriptor;
            yield return CustomFieldServiceReflection.Descriptor;
            yield return CustomFieldValueReflection.Descriptor;
            yield return CustomPacingCurveReflection.Descriptor;
            yield return CustomPacingGoalUnitEnumReflection.Descriptor;
            yield return CustomTargetingKeyEnumsReflection.Descriptor;
            yield return CustomTargetingKeyMessagesReflection.Descriptor;
            yield return CustomTargetingKeyServiceReflection.Descriptor;
            yield return CustomTargetingValueEnumsReflection.Descriptor;
            yield return CustomTargetingValueMessagesReflection.Descriptor;
            yield return CustomTargetingValueServiceReflection.Descriptor;
            yield return DaiAuthenticationKeyEnumsReflection.Descriptor;
            yield return DaiAuthenticationKeyMessagesReflection.Descriptor;
            yield return DaiAuthenticationKeyServiceReflection.Descriptor;
            yield return DaiEncodingProfileEnumsReflection.Descriptor;
            yield return DaiEncodingProfileMessagesReflection.Descriptor;
            yield return DaiEncodingProfileServiceReflection.Descriptor;
            yield return DaiSessionEnumsReflection.Descriptor;
            yield return DaiSessionMessagesReflection.Descriptor;
            yield return DaiSessionServiceReflection.Descriptor;
            yield return DateRangeReflection.Descriptor;
            yield return DaypartingTimeZoneEnumReflection.Descriptor;
            yield return DealBuyerPermissionTypeEnumReflection.Descriptor;
            yield return DealPriorityTierEnumReflection.Descriptor;
            yield return DeliveryEnumsReflection.Descriptor;
            yield return DeliveryIndicatorReflection.Descriptor;
            yield return DeviceCapabilityMessagesReflection.Descriptor;
            yield return DeviceCapabilityServiceReflection.Descriptor;
            yield return DeviceCategoryMessagesReflection.Descriptor;
            yield return DeviceCategoryServiceReflection.Descriptor;
            yield return DeviceManufacturerMessagesReflection.Descriptor;
            yield return DeviceManufacturerServiceReflection.Descriptor;
            yield return DiscountTypeEnumReflection.Descriptor;
            yield return EntitySignalsMappingMessagesReflection.Descriptor;
            yield return EntitySignalsMappingServiceReflection.Descriptor;
            yield return EnvironmentTypeEnumReflection.Descriptor;
            yield return ExchangeAdvertiserEnumsReflection.Descriptor;
            yield return ExchangeAdvertiserMessagesReflection.Descriptor;
            yield return ExchangeAdvertiserServiceReflection.Descriptor;
            yield return ExchangeBrandEnumsReflection.Descriptor;
            yield return ExchangeBrandMessagesReflection.Descriptor;
            yield return ExchangeBrandServiceReflection.Descriptor;
            yield return ExchangeSyndicationProductEnumReflection.Descriptor;
            yield return ExclusionScopeEnumReflection.Descriptor;
            yield return ForecastAdjustmentEnumsReflection.Descriptor;
            yield return ForecastAdjustmentMessagesReflection.Descriptor;
            yield return ForecastAdjustmentServiceReflection.Descriptor;
            yield return ForecastMessagesReflection.Descriptor;
            yield return ForecastServiceReflection.Descriptor;
            yield return ForecastingEnumsReflection.Descriptor;
            yield return FrequencyCapReflection.Descriptor;
            yield return GeoTargetMessagesReflection.Descriptor;
            yield return GeoTargetServiceReflection.Descriptor;
            yield return GoalReflection.Descriptor;
            yield return GoalEnumsReflection.Descriptor;
            yield return GrpProviderEnumReflection.Descriptor;
            yield return GrpSettingsReflection.Descriptor;
            yield return GrpTargetGenderEnumReflection.Descriptor;
            yield return InventoryUrlMessagesReflection.Descriptor;
            yield return LabelEnumsReflection.Descriptor;
            yield return LabelMessagesReflection.Descriptor;
            yield return LabelServiceReflection.Descriptor;
            yield return LineItemAllowedFormatEnumReflection.Descriptor;
            yield return LineItemCreativeAssociationEnumsReflection.Descriptor;
            yield return LineItemCreativeAssociationMessagesReflection.Descriptor;
            yield return LineItemCreativeAssociationServiceReflection.Descriptor;
            yield return LineItemDealInfoReflection.Descriptor;
            yield return LineItemDeliveryForecastSourceEnumReflection.Descriptor;
            yield return LineItemDiscountReflection.Descriptor;
            yield return LineItemEnumsReflection.Descriptor;
            yield return LineItemMessagesReflection.Descriptor;
            yield return LineItemServiceReflection.Descriptor;
            yield return LineItemStatsReflection.Descriptor;
            yield return LineItemTemplateMessagesReflection.Descriptor;
            yield return LineItemTemplateServiceReflection.Descriptor;
            yield return LinkedDeviceEnumsReflection.Descriptor;
            yield return LinkedDeviceMessagesReflection.Descriptor;
            yield return LinkedDeviceServiceReflection.Descriptor;
            yield return LiveStreamEventEnumsReflection.Descriptor;
            yield return LiveStreamMessagesReflection.Descriptor;
            yield return LiveStreamServiceReflection.Descriptor;
            yield return McmEarningsMessagesReflection.Descriptor;
            yield return McmEarningsServiceReflection.Descriptor;
            yield return McmEnumsReflection.Descriptor;
            yield return MobileCarrierMessagesReflection.Descriptor;
            yield return MobileCarrierServiceReflection.Descriptor;
            yield return MobileDeviceMessagesReflection.Descriptor;
            yield return MobileDeviceServiceReflection.Descriptor;
            yield return MobileDeviceSubmodelMessagesReflection.Descriptor;
            yield return MobileDeviceSubmodelServiceReflection.Descriptor;
            yield return NativeStyleEnumsReflection.Descriptor;
            yield return NativeStyleMessagesReflection.Descriptor;
            yield return NativeStyleServiceReflection.Descriptor;
            yield return NetworkMessagesReflection.Descriptor;
            yield return NetworkServiceReflection.Descriptor;
            yield return NielsenCtvPacingEnumReflection.Descriptor;
            yield return NonGuaranteedDealPriorityReflection.Descriptor;
            yield return OperatingSystemMessagesReflection.Descriptor;
            yield return OperatingSystemServiceReflection.Descriptor;
            yield return OperatingSystemVersionMessagesReflection.Descriptor;
            yield return OperatingSystemVersionServiceReflection.Descriptor;
            yield return OrderEnumsReflection.Descriptor;
            yield return OrderMessagesReflection.Descriptor;
            yield return OrderServiceReflection.Descriptor;
            yield return PacingDeviceCategorizationEnumReflection.Descriptor;
            yield return PartnerMessagesReflection.Descriptor;
            yield return PartnerServiceReflection.Descriptor;
            yield return PlacementEnumsReflection.Descriptor;
            yield return PlacementMessagesReflection.Descriptor;
            yield return PlacementServiceReflection.Descriptor;
            yield return PricingRuleCpmThresholdTypeEnumReflection.Descriptor;
            yield return PricingRuleEnumsReflection.Descriptor;
            yield return PricingRuleMessagesReflection.Descriptor;
            yield return PricingRuleServiceReflection.Descriptor;
            yield return PrivateAuctionDealMessagesReflection.Descriptor;
            yield return PrivateAuctionDealServiceReflection.Descriptor;
            yield return PrivateAuctionMessagesReflection.Descriptor;
            yield return PrivateAuctionServiceReflection.Descriptor;
            yield return PrivateMarketplaceEnumsReflection.Descriptor;
            yield return ProgrammaticBuyerMessagesReflection.Descriptor;
            yield return ProgrammaticBuyerServiceReflection.Descriptor;
            yield return ProgrammaticCreativeSourceEnumReflection.Descriptor;
            yield return ProposalEnumsReflection.Descriptor;
            yield return ProposalEnvironmentTypeEnumReflection.Descriptor;
            yield return ProposalLineItemEnumsReflection.Descriptor;
            yield return ProposalLineItemMessagesReflection.Descriptor;
            yield return ProposalLineItemServiceReflection.Descriptor;
            yield return ProposalMessagesReflection.Descriptor;
            yield return ProposalNegotiationRoleEnumReflection.Descriptor;
            yield return ProposalNegotiationStatusEnumReflection.Descriptor;
            yield return ProposalServiceReflection.Descriptor;
            yield return ReachPartnerEnumReflection.Descriptor;
            yield return ReportDefinitionReflection.Descriptor;
            yield return ReportDeliveryReflection.Descriptor;
            yield return ReportMessagesReflection.Descriptor;
            yield return ReportServiceReflection.Descriptor;
            yield return ReportValueReflection.Descriptor;
            yield return ReportVisibilityEnumReflection.Descriptor;
            yield return RequestPlatformEnumReflection.Descriptor;
            yield return RichMediaAdsCompanyEnumsReflection.Descriptor;
            yield return RichMediaAdsCompanyMessagesReflection.Descriptor;
            yield return RichMediaAdsCompanyServiceReflection.Descriptor;
            yield return RichMediaStudioChildAssetTypeEnumReflection.Descriptor;
            yield return RichMediaStudioCreativeBillingAttributeEnumReflection.Descriptor;
            yield return RichMediaStudioCreativeFormatEnumReflection.Descriptor;
            yield return RichMediaStudioMessagesReflection.Descriptor;
            yield return RoleEnumsReflection.Descriptor;
            yield return RoleMessagesReflection.Descriptor;
            yield return RoleServiceReflection.Descriptor;
            yield return RuleStatusEnumReflection.Descriptor;
            yield return SiteEnumsReflection.Descriptor;
            yield return SiteMessagesReflection.Descriptor;
            yield return SiteServiceReflection.Descriptor;
            yield return SizeReflection.Descriptor;
            yield return SizeTypeEnumReflection.Descriptor;
            yield return SkippableAdTypeEnumReflection.Descriptor;
            yield return SlateMessagesReflection.Descriptor;
            yield return SlateServiceReflection.Descriptor;
            yield return SuggestedAdUnitMessagesReflection.Descriptor;
            yield return SuggestedAdUnitServiceReflection.Descriptor;
            yield return SupplyPathTypeEnumReflection.Descriptor;
            yield return TargetPlatformEnumReflection.Descriptor;
            yield return TargetedVideoBumperTypeEnumReflection.Descriptor;
            yield return TargetingReflection.Descriptor;
            yield return TargetingPresetEnumsReflection.Descriptor;
            yield return TargetingPresetMessagesReflection.Descriptor;
            yield return TargetingPresetServiceReflection.Descriptor;
            yield return TaxonomyCategoryMessagesReflection.Descriptor;
            yield return TaxonomyCategoryServiceReflection.Descriptor;
            yield return TaxonomyTypeEnumReflection.Descriptor;
            yield return TeamEnumsReflection.Descriptor;
            yield return TeamMessagesReflection.Descriptor;
            yield return TeamServiceReflection.Descriptor;
            yield return ThirdPartyCompanyEnumsReflection.Descriptor;
            yield return ThirdPartyCompanyMessagesReflection.Descriptor;
            yield return ThirdPartyCompanyServiceReflection.Descriptor;
            yield return ThirdPartyDataDeclarationReflection.Descriptor;
            yield return ThirdPartyDataDeclarationTypeEnumReflection.Descriptor;
            yield return ThirdPartyMeasurementSettingsReflection.Descriptor;
            yield return TimeUnitEnumReflection.Descriptor;
            yield return TrafficForecastSegmentMessagesReflection.Descriptor;
            yield return TrafficForecastSegmentServiceReflection.Descriptor;
            yield return UserMessagesReflection.Descriptor;
            yield return UserServiceReflection.Descriptor;
            yield return VastRedirectTypeEnumReflection.Descriptor;
            yield return VideoPositionEnumReflection.Descriptor;
            yield return VideoTrackingUrlReflection.Descriptor;
            yield return VideoTranscodeStatusEnumReflection.Descriptor;
            yield return ViewabilityPartnerEnumReflection.Descriptor;
            yield return ViewabilityProviderMessagesReflection.Descriptor;
            yield return ViewabilityProviderServiceReflection.Descriptor;
            yield return WebPropertyReflection.Descriptor;
            yield return YieldEnumsReflection.Descriptor;
            yield return YieldEnvironmentTypeEnumReflection.Descriptor;
            yield return YieldFormatEnumReflection.Descriptor;
            yield return YieldGroupMessagesReflection.Descriptor;
            yield return YieldGroupServiceReflection.Descriptor;
            yield return YieldPartnerMessagesReflection.Descriptor;
            yield return YieldPartnerServiceReflection.Descriptor;
            yield return lro::OperationsReflection.Descriptor;
        }
    }
}
