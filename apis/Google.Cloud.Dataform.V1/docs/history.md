# Version history

## Version 1.5.0, released 2026-12-14

### New features

- Expose `CompilationResultAction.PropertyGraph` (`property_graph`) and `InvocationConfig.LineageEmissionMode` (`lineage_emission_mode`, `effective_lineage_emission_mode`) in the public API

## Version 1.4.0, released 2026-11-17

### New features

- API regeneration: 20261112T170133Z (#16101)
- Added method `CreateWorkspaceLongRunning` and message `CreateWorkspaceMetadata` to service `Dataform` to create workspaces asynchronously

## Version 1.3.0, released 2026-11-09

### New features

- Added method `CreateCompilationResultLongRunning` and message `CreateCompilationResultMetadata` to service `Dataform`
- Added support for BigQuery unit tests with `BigQueryUnitTest` in `CompilationResultAction` and `BigQueryUnitTestAction` in `WorkflowInvocationAction`
- Added fields `concurrent_actions_limit` and `execution_mode` to message `.google.cloud.dataform.v1.InvocationConfig`
- Added state `QUEUED` to enum `.google.cloud.dataform.v1.WorkflowInvocationAction.State`

### Documentation improvements

- Updated documentation and field descriptions in `FileSearchResult` and `InvocationConfig`

## Version 1.2.0, released 2026-09-28

### New features

- Add EndUserAuthConfig to support repository end user authentication
- Add EndUserAuthenticationConfig to support workflow invocation end user authentication
- Add OAuthConfig to support additional OAuth scopes

## Version 1.1.0, released 2026-08-17

### New features

- Add output-only field `lineage_enabled` to message `.google.cloud.dataform.v1.WorkflowInvocation`

## Version 1.0.0, released 2026-08-10

### New features

- Release stable versions of lagging releases

## Version 1.0.0-beta05, released 2026-08-07

### New features

- Add PipelineConfig to support different pipeline types and paths
- Add GCS repository snapshot support for notebook runtimes
- Add file_path tracking to notebook workflow actions

### Documentation improvements

- A comment for field `time_zone` in message `.google.cloud.dataform.v1beta1.ReleaseConfig` is changed
- A comment for field `time_zone` in message `.google.cloud.dataform.v1beta1.WorkflowConfig` is changed

## Version 1.0.0-beta04, released 2026-06-29

### New features

- Add Developer Connect integration for Git repository authentication
- Add effective default branch field for repositories

### Documentation improvements

- Clarify field usage guidelines and default values in API reference documentation

## Version 1.0.0-beta03, released 2026-03-30

### New features

- Add folders and teamFolders related changes to v1

### Documentation improvements

- A comment for field `force` in message `.google.cloud.dataform.v1.DeleteRepositoryRequest` is changed

## Version 1.0.0-beta02, released 2025-11-05

### New features

- Update dependencies

## Version 1.0.0-beta01, released 2025-05-22

### New features

- Initial generation for Google.Cloud.Dataform.V1

