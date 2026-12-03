# Version history

## Version 1.0.0-beta18, released 2026-12-03

### New features

- Expose `CompilationResultAction.PropertyGraph` (`property_graph`) and `InvocationConfig.LineageEmissionMode` (`lineage_emission_mode`, `effective_lineage_emission_mode`) in the public API

## Version 1.0.0-beta17, released 2026-11-17

### New features

- API regeneration: 20261112T170133Z (#16101)
- Added method `CreateWorkspaceLongRunning` and message `CreateWorkspaceMetadata` to service `Dataform` to create workspaces asynchronously

## Version 1.0.0-beta16, released 2026-11-09

### New features

- Added method `FetchWorkspaceHistory` and messages `FetchWorkspaceHistoryRequest`, `FetchWorkspaceHistoryResponse` to service `Dataform`
- Added method `CreateCompilationResultLongRunning` and message `CreateCompilationResultMetadata` to service `Dataform`
- Added support for Developer Connect `AccountConnector` in `Repository.GitRemoteSettings`
- Added support for BigQuery unit tests with `BigQueryUnitTest` in `CompilationResultAction` and `BigQueryUnitTestAction` in `WorkflowInvocationAction`
- Added fields `concurrent_actions_limit` and `execution_mode` to message `.google.cloud.dataform.v1beta1.InvocationConfig`
- Added state `QUEUED` to enum `.google.cloud.dataform.v1beta1.WorkflowInvocationAction.State`

### Documentation improvements

- Updated documentation and field descriptions in `FileSearchResult` and `InvocationConfig`

## Version 1.0.0-beta15, released 2026-09-28

### New features

- Add EndUserAuthConfig to support repository end user authentication
- Add EndUserAuthenticationConfig to support workflow invocation end user authentication
- Add OAuthConfig to support additional OAuth scopes

## Version 1.0.0-beta14, released 2026-08-17

### New features

- Add fields `original_branch`, `enable_branch_management`, `depth`, and `shallow` to message `.google.cloud.dataform.v1beta1.Workspace`
- Add message `CheckoutWorkspaceBranchRequest` for Git branch checkout in Dataform Workspaces
- Add messages `SyncWorkspaceRefsRequest` and `SyncWorkspaceRefsResponse` for syncing remote branch references
- Add messages `DeleteBranchRequest` and `DeleteBranchResponse` for workspace branch deletion
- Add messages `FetchWorkspaceBranchesRequest`, `BranchMetadata`, and `FetchWorkspaceBranchesResponse` for branch discovery and pagination
- Add messages `FetchCurrentWorkspaceBranchRequest` and `FetchCurrentWorkspaceBranchResponse` for querying active workspace branch
- Add field `lineage_enabled` to message `.google.cloud.dataform.v1beta1.WorkflowInvocation` for OpenLineage status

## Version 1.0.0-beta13, released 2026-08-07

### New features

- Add workflow trigger configuration support
- Add PipelineConfig to support different pipeline types and paths
- Add GCS repository snapshot support for notebook runtimes
- Add file_path tracking to notebook workflow actions

### Documentation improvements

- A comment for field `time_zone` in message `.google.cloud.dataform.v1beta1.ReleaseConfig` is changed
- A comment for field `time_zone` in message `.google.cloud.dataform.v1beta1.WorkflowConfig` is changed

## Version 1.0.0-beta12, released 2026-06-22

### New features

- Add support for recursive folder and team folder deletions
- Add long-running operations for asynchronous repository deletion
- Add Developer Connect integration for Git repository authentication
- Add effective default branch field and granular access token error status for repositories
- Add directory metadata views to retrieve file sizes and modification timestamps

### Documentation improvements

- Clarify field usage guidelines and default values in API reference documentation

## Version 1.0.0-beta11, released 2026-02-16

### New features

- Update GCP Client Libraries in v1beta1 to support Folders, TeamFolders, and other relevant APIs

### Documentation improvements

- A comment for field `force` in message `.google.cloud.dataform.v1beta1.DeleteRepositoryRequest` is changed

## Version 1.0.0-beta10, released 2025-11-05

### New features

- Update dependencies

## Version 1.0.0-beta09, released 2025-05-19

### New features

- Support adding a workflow action to execute a Data Preparation node

### Documentation improvements

- Updated the formatting in some comments in multiple services

## Version 1.0.0-beta08, released 2025-03-03

### Bug fixes

- **BREAKING CHANGE** Response type of method `CommitRepositoryChanges` is changed from `.google.protobuf.Empty` to `.google.cloud.dataform.v1beta1.CommitRepositoryChangesResponse` in service `Dataform` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- **BREAKING CHANGE** Response type of method `PullGitCommits` is changed from `.google.protobuf.Empty` to `.google.cloud.dataform.v1beta1.PullGitCommitsResponse` in service `Dataform` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- **BREAKING CHANGE** Response type of method `PushGitCommits` is changed from `.google.protobuf.Empty` to `.google.cloud.dataform.v1beta1.PushGitCommitsResponse` in service `Dataform` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- **BREAKING CHANGE** Response type of method `CommitWorkspaceChanges` is changed from `.google.protobuf.Empty` to `.google.cloud.dataform.v1beta1.CommitWorkspaceChangesResponse` in service `Dataform` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- **BREAKING CHANGE** Response type of method `ResetWorkspaceChanges` is changed from `.google.protobuf.Empty` to `.google.cloud.dataform.v1beta1.ResetWorkspaceChangesResponse` in service `Dataform` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- **BREAKING CHANGE** Response type of method `RemoveDirectory` is changed from `.google.protobuf.Empty` to `.google.cloud.dataform.v1beta1.RemoveDirectoryResponse` in service `Dataform` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- **BREAKING CHANGE** Response type of method `RemoveFileRequest` is changed from `.google.protobuf.Empty` to `.google.cloud.dataform.v1beta1.RemoveFileResponse` in service `Dataform` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- **BREAKING CHANGE** Response type of method `CancelWorkflowInvocation` is changed from `.google.protobuf.Empty` to `.google.cloud.dataform.v1beta1.CancelWorkflowInvocationResponse` in service `Dataform` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- **BREAKING CHANGE** An existing field `bigquery_action` is moved in to oneof in message `.google.cloud.dataform.v1beta1.WorkflowInvocationAction` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))

### New features

- Added new field `internal_metadata` to all resources to export all the metadata information that is used internally to serve the resource ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- Returning `commit_sha` in the response of method `CommitRepositoryChanges` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- Moving existing field `bigquery_action` to oneof in message `.google.cloud.dataform.v1beta1.WorkflowInvocationAction` to allow adding more actions types such as `notebook_action` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))

### Documentation improvements

- Explained the effect of field `page_token` on the pagination in several messages ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- Adds known limitations on several methods such as `UpdateRepository`, `UpdateReleaseConfig` and `UpdateWorkflowConfig` ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))
- Several comments reformatted ([commit 4985789](https://github.com/googleapis/google-cloud-dotnet/commit/4985789a9865a50a2f07e24360b42ea9438a9ca5))

## Version 1.0.0-beta07, released 2024-06-04

### New features

- Add properties for nested resource name references ([commit 15eec4d](https://github.com/googleapis/google-cloud-dotnet/commit/15eec4dabb9fd3cf3b8f4b978d64b7ba435ca995))

## Version 1.0.0-beta06, released 2024-05-08

### New features

- Add IServiceCollection extension methods for client registration where an IServiceProvider is required. ([commit 022fab2](https://github.com/googleapis/google-cloud-dotnet/commit/022fab203f28fb9c608972af7f8b83f571ae5694))

## Version 1.0.0-beta05, released 2024-03-26

### New features

- Change netstandard2.1 target to netstandard2.0 ([commit 82bea85](https://github.com/googleapis/google-cloud-dotnet/commit/82bea850661975b9750ac30753528cc9d2e05240))

## Version 1.0.0-beta04, released 2024-02-28

No API surface changes; just dependency updates.

## Version 1.0.0-beta03, released 2023-10-30

### Bug fixes

- Rearrange several messages, thus changing field types ([commit 9d2b3d8](https://github.com/googleapis/google-cloud-dotnet/commit/9d2b3d87af20c88bce3d585098a33420aa33085d))

### New features

- Support for ReleaseConfigs ([commit 9d2b3d8](https://github.com/googleapis/google-cloud-dotnet/commit/9d2b3d87af20c88bce3d585098a33420aa33085d))
- Support for WorkflowConfigs ([commit 9d2b3d8](https://github.com/googleapis/google-cloud-dotnet/commit/9d2b3d87af20c88bce3d585098a33420aa33085d))
- Support new first-party repository methods for committing, listing/reading files, and fetching history ([commit 9d2b3d8](https://github.com/googleapis/google-cloud-dotnet/commit/9d2b3d87af20c88bce3d585098a33420aa33085d))
- Support new ComputeRepositoryAccessTokenStatus repository method ([commit 9d2b3d8](https://github.com/googleapis/google-cloud-dotnet/commit/9d2b3d87af20c88bce3d585098a33420aa33085d))
- Support SSH based git authentication configuration ([commit 9d2b3d8](https://github.com/googleapis/google-cloud-dotnet/commit/9d2b3d87af20c88bce3d585098a33420aa33085d))
- Support workspace compilation override fields ([commit 9d2b3d8](https://github.com/googleapis/google-cloud-dotnet/commit/9d2b3d87af20c88bce3d585098a33420aa33085d))
- Support NPMRC environment variables ([commit 9d2b3d8](https://github.com/googleapis/google-cloud-dotnet/commit/9d2b3d87af20c88bce3d585098a33420aa33085d))
- Support labels on repositories ([commit 9d2b3d8](https://github.com/googleapis/google-cloud-dotnet/commit/9d2b3d87af20c88bce3d585098a33420aa33085d))
- Support custom service account repository configuration ([commit 9d2b3d8](https://github.com/googleapis/google-cloud-dotnet/commit/9d2b3d87af20c88bce3d585098a33420aa33085d))

### Documentation improvements

- Several comments reformatted ([commit 9d2b3d8](https://github.com/googleapis/google-cloud-dotnet/commit/9d2b3d87af20c88bce3d585098a33420aa33085d))

## Version 1.0.0-beta02, released 2023-01-19

### New features

- Enable REST transport in C# ([commit 31e55cd](https://github.com/googleapis/google-cloud-dotnet/commit/31e55cdbafe12bfae68e28a75a1b75ceb445684f))

## Version 1.0.0-beta01, released 2022-10-17

Initial release.
