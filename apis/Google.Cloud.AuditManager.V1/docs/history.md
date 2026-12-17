# Version history

## Version 1.6.0, released 2026-12-17

### New features

- Add DownloadCertifications RPC to download compliance certification packages
- Add DownloadCertificationsRequest and DownloadCertificationsResponse messages

## Version 1.5.0, released 2026-12-03

### New features

- API regeneration: 20261125T170101Z (#16133)
- Add AgentAnomalyDetectionService API for v1
- Add the ApiHubAddon service to list, get and configure API hub addons
- Add the RetrieveApiViews, FetchAdditionalSpecContent and ConfigureAndDeployServer methods to ApiHub
- Add the ManagePluginInstanceSourceData method to ApiHubPlugin
- Add the UpdateApiHubInstance method to Provisioning
- Add the apihub.readonly and apihub.readwrite OAuth scopes to the default scopes
- Add new fields and enum values to existing messages
- Add report_export_formats field to GenerateAuditReportRequest, AuditReport, and AuditSchedule
- Add ReportExportFormat enum
- Add DONE_WITH_ERRORS value to AuditReport.ReportGenerationState

### Documentation improvements

- Update field and method descriptions
- Clarify that audit schedules support organizations, folders, and projects

## Version 1.4.0, released 2026-11-09

### New features

- Add parameter_overrides field to GenerateAuditReportRequest, GenerateAuditScopeReportRequest, and AuditSchedule
- Add cloud_control_parameter_states output field to AuditReport
- Add Parameter, ParamValue, StringList, ParameterOverrides, ParameterState, and CloudControlParameterStates messages

## Version 1.3.0, released 2026-09-11

### New features

- Add support for managing audit schedules in Audit Manager
- Add `validate_only` field to GenerateAuditScopeReportRequest and EnrollResourceRequest

## Version 1.2.0, released 2026-08-17

### New features

- Add organizations level support for GenerateAuditScopeReport, GenerateAuditReport and GetAuditReport
- Add `validate_only` field to GenerateAuditReportRequest
- Deprecated the old `compliance_standard` field in favour of `compliance_framework` for GenerateAuditScopeReport and GenerateAuditReport
- Add `https://www.googleapis.com/auth/cloud-auditmanager` OAuth scope

### Documentation improvements

- Update documentation for validate_only
- Clarify documentation for several RPCs, resource messages, and enumerations

## Version 1.1.0, released 2026-08-10

### New features

- Release stable versions of lagging releases

## Version 1.0.0, released 2026-08-10

### New features

- Release stable version

## Version 1.0.0-beta03, released 2026-03-02

### Bug fixes

- Update existing packaging option `cloud.google.com/go/auditmanager/apiv1/auditmanagerpb;auditmanagerpb` for `go_package`

## Version 1.0.0-beta02, released 2026-02-16

### Bug fixes

- A new packaging option `cloud.google.com/go/auditmanager/apiv1main/auditmanagerpb;auditmanagerpb` for `go_package` is added
- An existing packaging option `google.golang.org/genproto/googleapis/cloud/auditmanager/v1;auditmanager` for `go_package` is removed

## Version 1.0.0-beta01, released 2026-01-29

### New features

- Initial generation for Google.Cloud.AuditManager.V1

