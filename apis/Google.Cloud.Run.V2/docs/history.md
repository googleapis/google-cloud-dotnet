# Version history

## Version 2.22.0, released 2026-12-17

### New features

- Expose container_statuses in Revision
- Add CpuScaling and automatic scaling fields to WorkerPoolScaling

### Documentation improvements

- Mark Condition status fields as output only

## Version 2.21.0, released 2026-11-17

### New features

- Add ambient_networking to Service
- Add workload_identity_config to Service and Jobs to support Agent Identity
- Add sandbox_launcher and sandboxes fields to support launching sandboxes from a container
- Add functional_type to Service and Job
- Add ssh_enabled to Service and Instance
- Add inlined_source to SourceCode
- Add SourceUpload service with UploadSource RPC
- Add UpdateInstance and IAM policy RPCs, restart_policy and default_uri_disabled to Instance
- Add instance_reason to Condition
- Add delay_execution to ExecutionTemplate and RunJobRequest overrides
- Add force_new_revision to UpdateServiceRequest
- Add cpu_utilization and concurrency_utilization to RevisionScaling
- Add client and client_version to RevisionTemplate, ExecutionTemplate and WorkerPoolRevisionTemplate
- Make service_id, job_id, worker_pool_id and instance_id optional in create requests

### Documentation improvements

- Update comments for Instances, Instance, Container, VolumeMount, CloudSqlInstance, GCSVolumeSource, launch_stage, worker_pool, and the resource ID fields in create requests

## Version 2.20.0, released 2026-11-09

### New features

- Add DISK medium to EmptyDirVolumeSource

### Documentation improvements

- Update EmptyDirVolumeSource comment to describe disk-backed storage
- Clarify accepted values for EmptyDirVolumeSource.medium
- An existing repeated string field custom_audiences is marked deprecated for WorkerPools API

## Version 2.19.0, released 2026-01-19

### New features

- Add instances client library

### Documentation improvements

- Add instances description

## Version 2.18.0, released 2025-12-09

### New features

- Add SourceCode proto to Run container config

### Documentation improvements

- A comment for field `etag` in message `.google.cloud.run.v2.Job` is changed
- A comment for field `limits` in message `.google.cloud.run.v2.ResourceRequirements` is changed
- A comment for field `items` in message `.google.cloud.run.v2.SecretVolumeSource` is changed
- A comment for field `name` in message `.google.cloud.run.v2.Service` is changed
- A comment for field `invoker_iam_disabled` in message `.google.cloud.run.v2.Service` is changed
- A comment for field `etag` in message `.google.cloud.run.v2.Service` is changed
- A comment for field `observed_generation` in message `.google.cloud.run.v2.WorkerPool` is changed
- A comment for field `latest_ready_revision` in message `.google.cloud.run.v2.WorkerPool` is changed
- A comment for field `custom_audiences` in message `.google.cloud.run.v2.WorkerPool` is changed
- A comment for field `reconciling` in message `.google.cloud.run.v2.WorkerPool` is changed
- A comment for field `etag` in message `.google.cloud.run.v2.WorkerPool` is changed

## Version 2.17.0, released 2025-11-06

### New features

- Update dependencies

## Version 2.16.0, released 2025-08-08

### New features

- Adding new resource tpye run.googleapis.com/WorkerPool.

### Bug fixes

- An existing resource_definition `cloudbuild.googleapis.com/WorkerPool` is removed
- A type of an existing resource_reference option of the field `worker_pool` in message `.google.cloud.run.v2.SubmitBuildRequest` is changed from `cloudbuild.googleapis.com/WorkerPool` to `cloudbuild.googleapis.com/BuildWorkerPool`
- A type of an existing resource_reference option of the field `worker_pool` in message `.google.cloud.run.v2.BuildConfig` is changed from `cloudbuild.googleapis.com/WorkerPool` to `cloudbuild.googleapis.com/BuildWorkerPool`

## Version 2.15.0, released 2025-07-22

### New features

- Support GPU zonal redundancy setting for Cloud Run jobs
- Add new field `term_signal` to `.google.cloud.run.v2.TaskAttemptResult`

## Version 2.14.0, released 2025-05-15

### New features

- Support node selector in Cloud Run jobs for GPU setting
- Support GPU zonal redundancy setting in Cloud Run services

## Version 2.13.0, released 2025-02-10

### New features

- Add BuildConfig to Services for configuring Run functions ([commit a73130d](https://github.com/googleapis/google-cloud-dotnet/commit/a73130d3ce4213d802eefe51edc748fe07287f9e))
- Add BuildInfo to Revision for displaying BuildConfig used for a specific revision deployment ([commit a73130d](https://github.com/googleapis/google-cloud-dotnet/commit/a73130d3ce4213d802eefe51edc748fe07287f9e))
- Add Base Image URI to Container ([commit a73130d](https://github.com/googleapis/google-cloud-dotnet/commit/a73130d3ce4213d802eefe51edc748fe07287f9e))
- Add creator field to Execution ([commit a73130d](https://github.com/googleapis/google-cloud-dotnet/commit/a73130d3ce4213d802eefe51edc748fe07287f9e))
- Add project_descriptor to BuildspackBuild ([commit a73130d](https://github.com/googleapis/google-cloud-dotnet/commit/a73130d3ce4213d802eefe51edc748fe07287f9e))

### Documentation improvements

- Some typos were fixed and formatting changed ([commit a73130d](https://github.com/googleapis/google-cloud-dotnet/commit/a73130d3ce4213d802eefe51edc748fe07287f9e))

## Version 2.12.0, released 2024-12-06

### New features

- Support manual instance count in Cloud Run for manual scaling feature ([commit aa9150c](https://github.com/googleapis/google-cloud-dotnet/commit/aa9150cacc8005f1c2923220561c9c0c9b9c58f9))

## Version 2.11.0, released 2024-11-18

### New features

- Add EncryptionKeyRevocationAction and shutdown duration configuration to Services ([commit 6963dfd](https://github.com/googleapis/google-cloud-dotnet/commit/6963dfdb09d8947ff414d6cb15b33c5edc049a50))
- Support advanced configurations options for cloud storage volumes by setting mount_options in the GCSVolumeSource configuration ([commit f8a46b8](https://github.com/googleapis/google-cloud-dotnet/commit/f8a46b8760b14817434b7da6734a3208c2751a0b))

### Documentation improvements

- Fixed formatting of some documentation ([commit 6963dfd](https://github.com/googleapis/google-cloud-dotnet/commit/6963dfdb09d8947ff414d6cb15b33c5edc049a50))
- Update docs for field `value` in message `.google.cloud.run.v2.EnvVar` to reflect Cloud Run product capabilities ([commit f8a46b8](https://github.com/googleapis/google-cloud-dotnet/commit/f8a46b8760b14817434b7da6734a3208c2751a0b))
- A comment for field `max_instance_request_concurrency` in message `.google.cloud.run.v2.RevisionTemplate` is changed ([commit f8a46b8](https://github.com/googleapis/google-cloud-dotnet/commit/f8a46b8760b14817434b7da6734a3208c2751a0b))
- For field `invoker_iam_disabled` in message `.google.cloud.run.v2.Service`, clarify that feature is available by invitation only ([commit f8a46b8](https://github.com/googleapis/google-cloud-dotnet/commit/f8a46b8760b14817434b7da6734a3208c2751a0b))

## Version 2.10.0, released 2024-10-07

### New features

- Add Builds API ([commit b72b1d8](https://github.com/googleapis/google-cloud-dotnet/commit/b72b1d8eae1298344189c98f441989119a1cd0e4))
- Add Service Mesh configuration to Services ([commit b72b1d8](https://github.com/googleapis/google-cloud-dotnet/commit/b72b1d8eae1298344189c98f441989119a1cd0e4))
- Add GPU configuration to Services ([commit b72b1d8](https://github.com/googleapis/google-cloud-dotnet/commit/b72b1d8eae1298344189c98f441989119a1cd0e4))
- Add INGRESS_TRAFFIC_NONE to Services ([commit b72b1d8](https://github.com/googleapis/google-cloud-dotnet/commit/b72b1d8eae1298344189c98f441989119a1cd0e4))
- Add ServiceScaling to Services ([commit b72b1d8](https://github.com/googleapis/google-cloud-dotnet/commit/b72b1d8eae1298344189c98f441989119a1cd0e4))

### Documentation improvements

- Fixed formatting of some documentation ([commit b72b1d8](https://github.com/googleapis/google-cloud-dotnet/commit/b72b1d8eae1298344189c98f441989119a1cd0e4))

## Version 2.9.0, released 2024-07-22

### New features

- Support update_mask in Cloud Run UpdateService ([commit bb34cc0](https://github.com/googleapis/google-cloud-dotnet/commit/bb34cc0531c91e8f2468ad6833da92fcff735936))
- Add Job start_execution_token and run_execution_token to execute jobs immediately on creation ([commit bb34cc0](https://github.com/googleapis/google-cloud-dotnet/commit/bb34cc0531c91e8f2468ad6833da92fcff735936))
- Add Job ExecutionReference.completion_status to show status of the most recent execution ([commit bb34cc0](https://github.com/googleapis/google-cloud-dotnet/commit/bb34cc0531c91e8f2468ad6833da92fcff735936))

### Documentation improvements

- Clarify optional fields in Cloud Run requests ([commit bb34cc0](https://github.com/googleapis/google-cloud-dotnet/commit/bb34cc0531c91e8f2468ad6833da92fcff735936))

## Version 2.8.0, released 2024-05-14

### New features

- Add IServiceCollection extension methods for client registration where an IServiceProvider is required. ([commit 022fab2](https://github.com/googleapis/google-cloud-dotnet/commit/022fab203f28fb9c608972af7f8b83f571ae5694))

## Version 2.7.0, released 2024-03-26

### New features

- Change netstandard2.1 target to netstandard2.0 ([commit 82bea85](https://github.com/googleapis/google-cloud-dotnet/commit/82bea850661975b9750ac30753528cc9d2e05240))

## Version 2.6.0, released 2024-03-05

### New features

- Support mounting NFS and GCS volumes in Cloud Run Jobs and Services ([commit e85fcd7](https://github.com/googleapis/google-cloud-dotnet/commit/e85fcd750c48d20b360e2cb8a4cd9bbc2eb821b8))
- Support specifying a per-Service min-instance-count ([commit e85fcd7](https://github.com/googleapis/google-cloud-dotnet/commit/e85fcd750c48d20b360e2cb8a4cd9bbc2eb821b8))
- Support disabling waiting for health checks during Service deployment. ([commit e85fcd7](https://github.com/googleapis/google-cloud-dotnet/commit/e85fcd750c48d20b360e2cb8a4cd9bbc2eb821b8))
- Allow disabling the default URL (run.app) for Cloud Run Services ([commit e85fcd7](https://github.com/googleapis/google-cloud-dotnet/commit/e85fcd750c48d20b360e2cb8a4cd9bbc2eb821b8))

### Documentation improvements

- Clarify some defaults and required or optional values ([commit e85fcd7](https://github.com/googleapis/google-cloud-dotnet/commit/e85fcd750c48d20b360e2cb8a4cd9bbc2eb821b8))

## Version 2.5.0, released 2024-02-29

No API surface changes; just dependency updates.

## Version 2.4.0, released 2023-09-28

BREAKING CHANGE: The removal of the TrafficTagsCleanupThreshold
(introduced in 2.3.0 accidentally) is clearly a breaking change, but
we hope we've released this update quickly enough to avoid any
customers actually being affected. We believe that using a minor
version is less disruptive to customers than using a major version
bump in this particular case. We apologize for any inconvenience.

### Bug fixes

- Removes accidentally exposed field service.traffic_tags_cleanup_threshold in Cloud Run Service ([commit 6b18d1f](https://github.com/googleapis/google-cloud-dotnet/commit/6b18d1fdef57b8e2087a8a5e013e3a59bd4a7c94))

### Documentation improvements

- Minor comment fixes ([commit 6b18d1f](https://github.com/googleapis/google-cloud-dotnet/commit/6b18d1fdef57b8e2087a8a5e013e3a59bd4a7c94))

## Version 2.3.0, released 2023-09-26

### New features

- Adds support for cancel Execution ([commit 887dc16](https://github.com/googleapis/google-cloud-dotnet/commit/887dc168d55116c4969e7e7b66c5df9063b8a19a))
- Adds support for Execution overrides ([commit 887dc16](https://github.com/googleapis/google-cloud-dotnet/commit/887dc168d55116c4969e7e7b66c5df9063b8a19a))
- Adds support for Direct VPC egress setting ([commit 887dc16](https://github.com/googleapis/google-cloud-dotnet/commit/887dc168d55116c4969e7e7b66c5df9063b8a19a))
- New fields for multi-container ([commit 887dc16](https://github.com/googleapis/google-cloud-dotnet/commit/887dc168d55116c4969e7e7b66c5df9063b8a19a))
- New field for Task's scheduled timestamp ([commit 887dc16](https://github.com/googleapis/google-cloud-dotnet/commit/887dc168d55116c4969e7e7b66c5df9063b8a19a))

### Documentation improvements

- General documentation fixes. ([commit 887dc16](https://github.com/googleapis/google-cloud-dotnet/commit/887dc168d55116c4969e7e7b66c5df9063b8a19a))

## Version 2.2.0, released 2023-07-13

### New features

- Adds support for custom audiences ([commit 5233add](https://github.com/googleapis/google-cloud-dotnet/commit/5233add1e8fb5a8ab6bb5324ac830e4926373357))

## Version 2.1.0, released 2023-05-03

### New features

- Adds support for Startup CPU Boost (GA) ([commit 32b5017](https://github.com/googleapis/google-cloud-dotnet/commit/32b5017e4f86393961797f15d84b0d5206e58daf))
- Adds support for Session affinity in Service (GA) ([commit 32b5017](https://github.com/googleapis/google-cloud-dotnet/commit/32b5017e4f86393961797f15d84b0d5206e58daf))
- New 'port' field for HttpGetAction probe type ([commit 32b5017](https://github.com/googleapis/google-cloud-dotnet/commit/32b5017e4f86393961797f15d84b0d5206e58daf))
- New fields/enum values ([commit 32b5017](https://github.com/googleapis/google-cloud-dotnet/commit/32b5017e4f86393961797f15d84b0d5206e58daf))

### Documentation improvements

- General documentation fixes. ([commit 32b5017](https://github.com/googleapis/google-cloud-dotnet/commit/32b5017e4f86393961797f15d84b0d5206e58daf))

## Version 2.0.0, released 2023-03-27

No API surface changes; just dependency updates and initial GA release.

## Version 2.0.0-beta05, released 2023-01-20

### New features

- Adding support for encryption_key_revocation_action and encryption_key_shutdown_duration for RevisionTemplate and ExecutionTemplate ([commit 1ba9bc3](https://github.com/googleapis/google-cloud-dotnet/commit/1ba9bc37c06b483268f38acedd0e71f1f9d494f4))

### Documentation improvements

- Documentation improvements, including clarification that v1 labels/annotations are rejected in v2 API ([commit 1ba9bc3](https://github.com/googleapis/google-cloud-dotnet/commit/1ba9bc37c06b483268f38acedd0e71f1f9d494f4))

## Version 2.0.0-beta04, released 2023-01-18

### New features

- Enable REST transport in C# ([commit f9ccce7](https://github.com/googleapis/google-cloud-dotnet/commit/f9ccce7aa4e16a8049445724cf57e8e390c66bfc))

## Version 2.0.0-beta03, released 2022-11-10

### New features

- Adds gRPC probe support to Cloud Run v2 API client libraries ([commit e832ba9](https://github.com/googleapis/google-cloud-dotnet/commit/e832ba9d89b130ebc9be9f0344c272000b5060d0))
- Adds Cloud Run Jobs v2 API client libraries ([commit 85bc403](https://github.com/googleapis/google-cloud-dotnet/commit/85bc403b5b3336fc5aff49ab08b43d06626dfeef))

## Version 2.0.0-beta02, released 2022-10-17

### New features

- Adds Startup and Liveness probes to Cloud Run v2 API client libraries ([commit 79832b5](https://github.com/googleapis/google-cloud-dotnet/commit/79832b51d30d70ae16f1108a145141be7fd06816))

## Version 2.0.0-beta01, released 2022-06-09

This is the first version of this package to depend on GAX v4.

There are some breaking changes, both in GAX v4 and in the generated
code. The changes that aren't specific to any given API are [described in the Google Cloud
documentation](https://cloud.google.com/dotnet/docs/reference/help/breaking-gax4).
We don't anticipate any changes to most customer code, but please [file a
GitHub issue](https://github.com/googleapis/google-cloud-dotnet/issues/new/choose)
if you run into problems.

The most important change in this release is the use of the Grpc.Net.Client package
for gRPC communication, instead of Grpc.Core. When using .NET Core 3.1 or .NET 5.0+
this should lead to a smaller installation footprint and greater compatibility (e.g.
with Apple M1 chips). Any significant change in a core component comes with the risk
of incompatibility, however - so again, please let us know if you encounter any
issues.

## Version 1.0.0-beta02, released 2022-05-11

### Bug fixes

- **BREAKING CHANGE** Updates pre-release Cloud Run v2 Preview client libraries to work with the latest API revision ([commit f438701](https://github.com/googleapis/google-cloud-dotnet/commit/f438701b1c7d1ebd9611522c597084daa1f85a7e))

## Version 1.0.0-beta01, released 2022-04-22

Initial release.
