# Version history

## Version 1.6.0, released 2026-12-17

### New features

- Add LoyaltyProgramService and LoyaltyProgram resource to Merchant API Accounts v1
- Add home_page_uri field to Account
- Add WAITING state to Handshake.ApprovalState

### Documentation improvements

- Document UnclaimHomepage inheritance and exemption rules in HomepageService
- Clarify RegisterGcp prerequisites and UnregisterGcp permissions in DeveloperRegistrationService
- Document EnableProgram eligibility errors and add loyalty, ucp-integration, and youtube-affiliate links in ProgramsService
- Document rate_groups requirement on InsertShippingSettings in ShippingSettingsService
- Update AccountService account_aggregation description and service overview documentation
- Add developer guide links and documentation clarifications across Accounts v1 services and resources

## Version 1.5.0, released 2026-03-23

### New features

- Add CreateTestAccount RPC to Accounts service for creating test-only Merchant Center accounts

### Documentation improvements

- Update Account.account_name documentation for naming restrictions
- Clarify CheckoutSettings.eligible_destinations usage
- Refine DeveloperRegistration.developer_email behavior description
- Add product-ratings to Program documentation
- Update Region to support radius_area and clarify area type exclusivity
- Improve TermsOfServiceKind.MERCHANT_CENTER comment
- Update DeleteUser method description

## Version 1.4.0, released 2025-12-03

### New features

- A new field `radius_area` is added to message `.google.shopping.merchant.accounts.v1.Region`

## Version 1.3.0, released 2025-11-17

### New features

- A new field `verification_mail_settings` is added to message `.google.shopping.merchant.accounts.v1.CreateAndConfigureAccountRequest`
- A new field `account_management` is added to message `.google.shopping.merchant.accounts.v1.CreateAndConfigureAccountRequest`
- A new field `comparison_shopping` is added to message `.google.shopping.merchant.accounts.v1.CreateAndConfigureAccountRequest`
- A new field `products_management` is added to message `.google.shopping.merchant.accounts.v1.CreateAndConfigureAccountRequest`
- A new field `campaigns_management` is added to message `.google.shopping.merchant.accounts.v1.CreateAndConfigureAccountRequest`
- A new field `external_account_id` is added to message `.google.shopping.merchant.accounts.v1.CreateAndConfigureAccountRequest`
- A new message `SetAliasForRelationship` is added
- A new field `set_alias` is added to message `.google.shopping.merchant.accounts.v1.CreateAndConfigureAccountRequest`
- A new field `comparison_shopping` is added to message `.google.shopping.merchant.accounts.v1.AccountService`
- A new message `ComparisonShopping` is added
- A new method `GetAccountForGcpRegistration` is added to service `DeveloperRegistrationService`
- A new message `GetAccountForGcpRegistrationResponse` is added
- A new method `VerifySelf` is added to service `UserService`
- A new message `VerifySelfRequest` is added
- A new message `VerificationMailSettings` is added

### Documentation improvements

- A comment for enum `AccessRight` is changed
- A comment for enum value `API_DEVELOPER` in enum `AccessRight` is changed
- A comment for method `DeleteAccount` in service `AccountsService` is changed
- A comment for field `developer_email` in message `.google.shopping.merchant.accounts.v1.RegisterGcpRequest` is changed
- A comment for message `Program` is changed
- A comment for message `User` is changed
- A comment for enum `State` is changed

## Version 1.2.0, released 2025-11-06

### New features

- Update dependencies

## Version 1.1.0, released 2025-09-03

### New features

- Add batch operations for custom regions

### Documentation improvements

- Fix comment for online return policy

## Version 1.0.0, released 2025-08-05

### New features

- Initial generation for Google.Shopping.Merchant.Accounts.V1

