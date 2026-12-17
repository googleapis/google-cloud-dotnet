# Version history

## Version 1.0.0, released 2026-12-17

### New features

- Release stable version

## Version 1.0.0-beta16, released 2026-12-14

### New features

- Added `AdProductService` and `AdProduct`
- Added `teamAssociations` and `User.TeamAssociation` to `User`
- Added `slateHevcTranscodeEnabled` to `LiveStream`
- Added `hevcTranscodeStatus` to `Slate`
- Added `deactivationDetails` field to `Site`
- Deprecated `IMPRESSION_COUNTING_METHOD` and `IMPRESSION_COUNTING_METHOD_NAME` report dimensions
- Add `ProposalMarketplaceInfo.programmatic_buyer` resource reference field.
- Added `ctvApplication` to `AdUnit`
- Deprecated tracked ads metrics in enum `Metric`
- Added `allowOverbook` field to `BatchApproveOrdersRequest`, `BatchSubmitOrdersForApprovalRequest`, `BatchResumeOrdersRequest`, `BatchReserveLineItemsRequest`, and `BatchResumeLineItemsRequest`
- Added `audience_segment_categories` resource reference field to `AudienceSegment`
- Add `google.api.resource_reference` annotations to `BatchActivateUsersRequest.names`, `BatchDeactivateUsersRequest.names`, `BatchDeactivateSitesRequest.names`, `BatchSubmitSitesForApprovalRequest.names`, `BatchActivateForecastAdjustmentsRequest.names`, and `BatchDeactivateForecastAdjustmentsRequest.names`
- Added PricingRuleService
- Added `sourceUrl` to `AudioCreativeDetails` and `VideoCreativeDetails`
- Added `creativeTemplate`, `sslScanResult`, `sslManualOverride`, `nativeEligible`, `safeFrameCompatible`, and `creativeTemplateVariableValues` to `TemplateCreativeDetails`
- Added `CreativeTemplateVariableValue` message
- Added `richMediaAdsCompanies` to `ThirdPartyDataDeclaration` to `Creative`, and deprecated `ThirdPartyDataDeclaration.thirdPartyCompanies`
- Added `ProposalLineItems` on `RunDeliveryForecast` and `RunAvailabilityForecast` in `ForecastService`
- Added the `RESPONSIVE` value to `SmartSizeModeEnum.SmartSizeMode` for ad units that automatically adjust their size to fit the space available
- Added new reporting dimensions to YT Consolidated Reports
- Added `ProposalLineItemService`
- Added several new fields to ReportDefinition for supporting more details on the performance of Ad Pod durations
- Added `BidderService`
- Added `AdCategoryService`
- New required field `creative_template` in `TemplateCreativeDetails`

### Bug fixes

- Removed deprecated `auctionPriorityEnabled` field from `PrivateAuctionDeal` in favor of `dealPriority`
- Remove deprecated `*AndOverbook*` methods from `OrderService` and `LineItemService`
- Removed deprecated `thirdPartyCompanies` field from `ThirdPartyDataDeclaration`
- Removed deprecated resource ID fields `AdUnit.adUnitId`, `Company.companyId`, `CustomField.customFieldId`, `CustomTargetingKey.customTargetingKeyId`, `EntitySignalsMapping.entitySignalsMappingId`, `Order.orderId`, `Placement.placementId`, `PrivateAuction.privateAuctionId`, `PrivateAuctionDeal.privateAuctionDealId`, `Role.roleId`, `TaxonomyCategory.taxonomyCategoryId`, and `User.userId`
- Removed deprecated ID fields `audienceSegmentId`, `contentBundleId`, `customTargetingValueId`, and `taxonomyCategoryIds` from `EntitySignalsMapping` in favor of `audienceSegment`, `contentBundle`, `customTargetingValue`, and `taxonomyCategories`
- Removed deprecated `Order.unlimitedEndTime` field in favor of `Order.endTimeUnlimited`
- Removed deprecated `ReportDefinition` metric `AD_SERVER_UNFILTERED_IMPRESSIONS` and dimensions `ADVERTISER_DOMAIN_NAME`, `TOPICS_STATUS`, and `TOPICS_STATUS_NAME`
- Renamed sponsored product metrics in enum `Metric`
- Renamed `overbookingAllowed` to `allowOverbook` on `BatchRequestBuyerAcceptProposalsRequest`, `BatchReserveProposalsRequest`, and `BatchReserveProposalLineItemsRequest`
- Remove deprecated `AdBreakService` and `LiveStreamEvent`
- Removed unsupported `BatchRejectChildPublishers` method

### Documentation improvements

- Marked `CLOUD_MEDIA` in `CdnSecurityPolicyType` and `keyset` and `signedRequestExpirationTtl` in `CdnSecurityPolicy` as deprecated
- Removed ID fields from filterable fields
- Deprecate `ProposalMarketplaceInfo.buyer_account_id` in favor of `programmatic_buyer`.
- Updated documentation URLs
- Added `ctvApplication` to filterable fields in `ListAdUnitsRequest`
- Fixed resource name format for ChildPublisher request messages
- Clarify `ProposalMarketplaceInfo.draft_proposal` discard-drafts comment
- Deprecated `AudienceSegment.category_ids` (use `audience_segment_categories` instead) and updated filterable field documentation on `ListAudienceSegmentsRequest.filter`
- Document the resource name format for `User`, `Site`, and `ForecastAdjustment` batch action `names` fields
- Replace legacy DFP and DART branding in `Creative` comments
- Documented `displayName` and `status` as filterable fields in `ListPricingRules`
- A comment for field `filter` in message `.google.ads.admanager.v1.ListCreativesRequest` is changed
- A comment for field `third_party_companies` in message `.google.ads.admanager.v1.ThirdPartyDataDeclaration` is changed
- Documented format of report dimension `MONTH_YEAR`

## Version 1.0.0-beta15, released 2026-11-17

### New features

- Added create and update methods for `Creative`
- Added `targetedVerticals` and `excludedVerticals` to `ContextualTargeting`
- Added `AdCategory` resource
- Added `YieldGroupService`
- Added `ProposalService`
- Added the `CURATOR` enum value to `ReportDefinition.TimeZoneSource` to run reports in the time zone from the curator's account settings.
- Added `adSpot` to `VideoPosition`

### Documentation improvements

- Changed `YieldAdSource.ad_source_id` field behavior from `OUTPUT_ONLY` to `OPTIONAL` and `NON_EMPTY_DEFAULT`
- Updated `VideoPosition.podPosition` and `VideoPosition.bumperType` comments to reference `adSpot`

## Version 1.0.0-beta14, released 2026-11-09

### New features

- Added `inventoryUrlTargeting`, `dateTimeRangeTargeting`, `dayPartTargeting`, `contextualTargeting`, `publisherProvidedSignalsTargeting`, and `buyerUserListTargeting` to `Targeting`
- Added `InventoryUrl` resource
- Added `AudienceSegmentCategoryService`
- Added support for `InventorySizeTargeting`
- Added `allocationDeliveryProfile` to `LineItem`
- Added `AllocationDeliveryProfile` resource
- Added LineItems on `RunDeliveryForecast` and `RunAvailabilityForecast` in ForecastService
- Added `YieldPartnerService` with `GetYieldPartner` and `ListYieldPartners`
- Added `ForecastAdjustmentService`
- Added `TrafficForecastSegmentService`
- Added `EUROPEAN_REGULATIONS_NON_BLOCKING_MESSAGES_SHOWN` report metric
- Added `BEGIN_TO_RENDER_IMPRESSIONS` report metrics
- Deprecate EntitySignalsMapping.audience_segment_id
- Deprecate EntitySignalsMapping.content_bundle_id
- Deprecate EntitySignalsMapping.custom_targeting_value_id
- Deprecate EntitySignalsMapping.taxonomy_category_ids
- Deprecate EntitySignalsMapping.rejected_taxonomy_category_ids
- A new dimension `LINE_ITEM_TYPE_EXTENDED` is added to enum `Dimension`
- A new dimension `LINE_ITEM_TYPE_EXTENDED_ALL` is added to enum `Dimension`
- A new dimension `LINE_ITEM_TYPE_EXTENDED_NAME` is added to enum `Dimension`
- Added new PUBLIC metric: EUROPEAN_REGULATIONS_FALLBACK_MESSAGES_SHOWN
- Added `ChangeEventService`
- Added write and preview operations for `LineItemCreativeAssociation`
- Added support for filtering on `thirdPartyAudienceSegment.licenseType` in `ListAudienceSegments`
- Added `key` and `createTime` fields to `DaiAuthenticationKey`
- Added `SPONSORED_PRODUCT` report dimensions and metrics

### Documentation improvements

- Fix broken links and formatting in Ad Manager API documentation
- Add additional documentation to AudienceSegmentService#ListAudienceSegmentsRequest.filter

## Version 1.0.0-beta13, released 2026-10-08

### New features

- Added new PUBLIC metric: ADVERTISER_COST_PER_ATTRIBUTED_ITEM_PURCHASED
- Added new PUBLIC metric: ATTRIBUTED_ITEMS_PURCHASED
- Added new PUBLIC metric: ATTRIBUTED_ITEMS_PURCHASED_ROAS
- Added new PUBLIC metric: REVENUE_ON_ATTRIBUTED_ITEMS_PURCHASED
- Added update methods to `AudienceSegmentService`
- Added `OFF_PROPERTY_VIDEO` report metrics
- Exposes BUDDER_ID dimension
- Added `CreateNativeStyle` and `UpdateNativeStyle` to `NativeStyleService`
- Added LineItemTemplateService
- Make `ad_badging_enabled` optionally mutable
- Add UserService.ListUsers
- Add UserService.CreateUser
- Add UserService.BatchCreateUsers
- Add UserService.UpdateUser
- Add UserService.BatchUpdateUsers
- Add UserService.BatchActivateUsers
- Add UserService.BatchDeactivateUsers
- Added GET and LIST operations for `LineItemCreativeAssociation`
- Added RunAvailabilityForecast to ForecastService
- A new message `TemplateCreativeDetails` is added
- Added new AdReviewCenterAd fields and methods
- Expose `LineItemService` write and batch action methods in v1.
- Added new PUBLIC dimension: NON_GUARANTEED_DEAL_PRIORITY_TIER_NAME
- Added new API dimension: NON_GUARANTEED_DEAL_PRIORITY_TIER
- Added GET and LIST operations for Creative
- Added create and update methods for `LineItems`
- Added ForecastService
- Added `draftReportDefinition` to Reports.
- New REQUIRED field `advertiser` in message `.google.ads.admanager.v1.Creative`
- New REQUIRED field `size` in message `.google.ads.admanager.v1.Creative`

### Documentation improvements

- Make `CreativeAsset.size` optionally mutable
- A comment for field `creative_targetings` in message `.google.ads.admanager.v1.LineItem` is changed
- Clarified manualReviewStatus vs. status filter usage based on Manual Creative Review (MCR) settings in adReviewCenterAds:search.
- Added deprecation notices for deprecated report dimensions
- Updated Ad Review Center docs
- Fixed documentation cross-references
- Updated link in DAI session docs

## Version 1.0.0-beta12, released 2026-09-17

### New features

- Added `DaiSessionService`
- Added `startTime`, `archived`, and `publisherFloorExempt` fields to `PrivateAuctionDeal`

### Documentation improvements

- Fix for some documentation cross-references

## Version 1.0.0-beta11, released 2026-09-11

### New features

- Added `PAYMENT_PROFILE_ID` and `PAYMENT_PROFILE_NAME` report dimensions
- Added `AD_EXCHANGE_RENDER_RATE` report metric
- Added create methods for `AudienceSegmentService`
- Added `BreakTemplateService`

### Documentation improvements

- A comment for field `preview_url` in message `.google.ads.admanager.v1.AdReviewCenterAd` is changed

## Version 1.0.0-beta10, released 2026-08-31

### New features

- Added methods for activation, deactivation, approval, rejection, and population of audience segments
- Added `HIGH_ENGAGEMENT_ADS_ALLOWED` report dimension
- Added `WEB_INTERSTITIAL_TRIGGER_TYPE` report dimension
- Added `WEB_INTERSTITIAL_TRIGGER_TYPE_NAME` report dimension
- Added `UpdateNetwork`, `ProvisionTestNetwork`, and `GetDefaultThirdPartyDataDeclaration` to NetworkService
- Added additional AudienceSegment fields

### Documentation improvements

- Updated documentation for AudienceSegmentService endpoints
- Additional columns are now filterable in `ListAudienceSegmentsRequest`

## Version 1.0.0-beta09, released 2026-08-17

### New features

- Added `PartnerService`
- Added create and update methods for `CompanyService`
- Added `CreativeWrapperService`
- Added `ChildPublisherService`
- Added `dvrWindowDuration` field to `LiveStream` resource
- Added `refreshRateType` to AdUnit
- Added ViewabilityProviderService
- Added REQUESTED_CREATIVE_ORIENTATION dimension to the Report API
- Added `IMPRESSIONS_WITH_COMPANION` report dimension
- Added `CTR_WITH_COMPANION` report dimension
- A new value `LANDING_PAGE_DOMAIN` is added to enum `Dimension`
- Added `daiAuthenticationKeys`, `segmentUrlAuthenticationKeys`, and `daiEncofingProfiles` fields to `LiveStream`
- A new message `ReportVisibilityEnum` is added
- Added pod report dimensions and metrics
- Added `DaiEncodingProfileService`
- Added `DaiAuthenticationKeyService`
- Added `slate` field to `LiveStream`

### Bug fixes

- Fixed batchApproveSuggestedAdUnits HTTP binding
- The type of an existing field `visibility` is changed from `Report.Visibility` to `ReportVisibilityEnum.ReportVisibility` in message `Report`.

### Documentation improvements

- Updated many method descriptions to use a consistent style
- A comment for enum value `ADVERTISER_DOMAIN_NAME` in enum `Dimension` is changed to prefer the new `LANDING_PAGE_DOMAIN` name.
- Minor documentation adjustments

## Version 1.0.0-beta08, released 2026-07-28

### New features

- Added additional LineItem fields
- Added `BatchActivateContentBundles` and `BatchDeactivateContentBundles` methods to `ContentBundleService`
- Added CreativeSetService
- Added `SlateService`
- Added the Creative entity
- Added OrderService write methods and additional stats fields.
- Added TargetingPresetService update methods

### Bug fixes

- Moved Schedule messages from report_messages.proto to report_delivery.proto

### Documentation improvements

- Updated method descriptions to use a consistent style

## Version 1.0.0-beta07, released 2026-07-20

### New features

- Added AdSpotService
- Added CdnConfigService
- Added LiveStreamService
- Added TargetingPresetService
- Added SuggestedAdUnitService
- Added ThirdPartyCompanyService
- Added `status` and `updateTime` fields to ContentBundle
- Added write methods for CustomTargetingValue
- Added `DECLARED_ADVERTISER_DOMAIN` report Dimension

### Documentation improvements

- Normalized documentation on standard methods

## Version 1.0.0-beta06, released 2026-05-11

### New features

- Added new API dimension: CREATIVE_SSL_COMPLIANCE_OVERRIDE
- Added new PUBLIC dimension: CREATIVE_SSL_COMPLIANCE_OVERRIDE_NAME
- Added new API dimension: CREATIVE_SSL_SCAN_RESULT
- Added new PUBLIC dimension: CREATIVE_SSL_SCAN_RESULT_NAME
- Added new PUBLIC metric: AD_SERVER_ACTIVE_VIEW_REVENUE
- Added new PUBLIC dimension: LINE_ITEM_AVERAGE_NUMBER_OF_VIEWERS
- Add readonly OAuth scope
- Add ProposalLineItem service and messages to the API.
- Added new PUBLIC dimension: TARGETS_CUSTOMER_MATCHING_LIST
- Expose both `get` and `list` methods for RichMediaAdsCompanies to external clients.
- A new message `ApplicationStoreEnum` is added
- A new message `ApplicationApprovalStatusEnum` is added
- A new message `ApplicationPlatformEnum` is added
- A new message `WebviewClaimingStatusEnum` is added
- A new field `app_store_id` is added to message `.google.ads.admanager.v1.Application`
- A new field `app_stores` is added to message `.google.ads.admanager.v1.Application`
- A new field `archived` is added to message `.google.ads.admanager.v1.Application`
- A new field `app_store_display_name` is added to message `.google.ads.admanager.v1.Application`
- A new field `application_code` is added to message `.google.ads.admanager.v1.Application`
- A new field `developer` is added to message `.google.ads.admanager.v1.Application`
- A new field `platform` is added to message `.google.ads.admanager.v1.Application`
- A new field `free` is added to message `.google.ads.admanager.v1.Application`
- A new field `download_url` is added to message `.google.ads.admanager.v1.Application`
- A new field `approval_status` is added to message `.google.ads.admanager.v1.Application`
- A new field `webview_claiming_status` is added to message `.google.ads.admanager.v1.Application`
- A new method `CreateApplication` is added to service `ApplicationService`
- A new method `BatchCreateApplications` is added to service `ApplicationService`
- A new method `UpdateApplication` is added to service `ApplicationService`
- A new method `BatchUpdateApplications` is added to service `ApplicationService`
- A new method `BatchArchiveApplications` is added to service `ApplicationService`
- A new method `BatchUnarchiveApplications` is added to service `ApplicationService`
- A new message `CreateApplicationRequest` is added
- A new message `BatchCreateApplicationsRequest` is added
- A new message `BatchCreateApplicationsResponse` is added
- A new message `UpdateApplicationRequest` is added
- A new message `BatchUpdateApplicationsRequest` is added
- A new message `BatchUpdateApplicationsResponse` is added
- A new message `BatchArchiveApplicationsRequest` is added
- A new message `BatchArchiveApplicationsResponse` is added
- A new message `BatchUnarchiveApplicationsRequest` is added
- A new message `BatchUnarchiveApplicationsResponse` is added
- Added child publisher resource.
- Added McmEarnings service
- This is referenced for delegation_type in mcm_earnings
- New REQUIRED field `display_name` in message `.google.ads.admanager.v1.Label`
- New REQUIRED field `types` in message `.google.ads.admanager.v1.Label`

### Bug fixes

- An existing value `DEMAND_SUBCHANNEL_ALL` is removed from enum `Dimension`
- Changed field behavior for an existing field `display_name` in message `.google.ads.admanager.v1.Application`
- Removed UNIFIED_PRICING_RULE_ID dimension
- Removed UNIFIED_PRICING_RULE_NAME dimension
- Remove unused AdManagerError type

### Documentation improvements

- A comment for enum value `DEMAND_SUBCHANNEL` in enum `Dimension` is changed
- A comment for enum value `DEMAND_SUBCHANNEL_NAME` in enum `Dimension` is changed
- A comment for enum value `PRICING_RULE_ID` in enum `Dimension` is changed
- A comment for enum value `PRICING_RULE_NAME` in enum `Dimension` is changed
- A comment for enum value `UNIFIED_PRICING_RULE_ID` in enum `Dimension` is changed
- A comment for enum value `UNIFIED_PRICING_RULE_NAME` in enum `Dimension` is changed
- Replace all curly quotes with regular quotes
- Replace 'via' in all docs
- Remove usage of and/or slashes
- Expand regex to regular expression
- `UNIFIED_PRICING_RULE_ID` in enum `Dimension` is deprecated
- `UNIFIED_PRICING_RULE_NAME` in enum `Dimension` is deprecated
- Clarify the behavior of the date_time_range filter when combined with a PENDING manual_review_status.
- A comment for field `display_name` in message `.google.ads.admanager.v1.Application` is changed
- A comment for field `filter` in message `.google.ads.admanager.v1.ListApplicationsRequest` is changed

## Version 1.0.0-beta05, released 2025-12-12

### New features

- Added LineItem service
- Added additional Report metrics and dimensions
- Added write methods for AdUnits
- Added write methods for CustomTargetingKeys

### Bug fixes

- Added proto3 optional to Network primitive fields
- Added pagination to ListNetworks
- Renamed `USER_MESSAGES_CCPA_MESSAGES_SHOWN` `Metric` to `USER_MESSAGES_US_STATES_MESSAGES_SHOWN`

### Documentation improvements

- Updated documentation for `ad_review_center_ad_id` filter
- Updated documentation for Report metrics and dimensions
- Made `status` optional for SearchAdReviewCenterAds

## Version 1.0.0-beta04, released 2025-11-03

### New features

- Update dependencies

## Version 1.0.0-beta03, released 2025-10-23

### New features

- Added Application resource
- Added AudienceSegment resource
- Added Browser resource
- Added BrowserLanguage resource
- Added CmsMetadataKey resource
- Added CmsMetadataValue resource
- Added methods for reading and writing Contact resources
- Added DeviceCapability resource
- Added DeviceManufacturer resource
- Added MobileCarrier resource
- Added MobileDevice resource
- Added MobileDeviceSubmodel resource
- Added additional Report dimensions and metrics
- Added Content resource
- Added ContentBundle resource
- Added ContentLabel resource
- Added CreativeTemplate resource
- Added Team resource
- Added required field `displayName` to Team
- Added Site resource
- Added AdReviewCenterAd methods
- Added required fields `displayName` and `company` to Contact

### Bug fixes

- Made AdUnitSize fields proto3 optional
- Made Label fields proto3 optional
- Made Contact fields proto3 optional
- Made Company fields proto3 optional
- Moved multiple Report messages and submessages
- Renamed ReportDefinition.Dimensions PROGRAMMATIC_BUYER_ID and PROGRAMMATIC_BUYER_NAME to DEAL_BUYER_ID and DEAL_BUYER_NAME
- Renamed ReportDefinition.Dimension AD_SERVER_UNFILTERED_IMPRESSIONS to AD_SERVER_UNFILTERED_DOWNLOADED_IMPRESSIONS

### Documentation improvements

- Clarified pagination defaults for List methods

## Version 1.0.0-beta02, released 2025-07-07

### New features

- Added support for AdBreak resource
- Added support for PrivateAuction resource
- Added support for GeoTarget resource
- Added support for BandwidthGroup resource
- Added support for ProgrammaticBuyer
- Added support for OperatingSystem resource
- Added support for OperatingSystemVersion resource
- Added support for DeviceCategory resource
- New required field customTargetingKey added to CustomTargetingValue resource

### Bug fixes

- Added proto3 optional modifier to all primitive type fields
- Moved Company enums to a separate file
- Moved Report messages to a separate file
- Changed canonical resource name format for CustomTargetingValue resource

### Documentation improvements

- Updated documentation for multiple Report enums

## Version 1.0.0-beta01, released 2024-10-03

Initial release.
