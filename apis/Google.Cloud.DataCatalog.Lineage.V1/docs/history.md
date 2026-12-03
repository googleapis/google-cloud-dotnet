# Version history

## Version 1.7.0, released 2026-12-03

### New features

- Add `bq_export_lineage` log to Data Lineage service config

## Version 1.6.0, released 2026-05-11

### New features

- A new method SearchLineageStreaming is added
- SearchLinks can now accept multiple source and target entity references as search criteria
- Added support for column level lineage information to be passed and returned from the Lineage service

### Documentation improvements

- Documentation for SearchLineageStreaming API was added

## Version 1.5.0, released 2025-11-05

### New features

- Update dependencies

## Version 1.4.0, released 2024-05-13

### New features

- Add IServiceCollection extension methods for client registration where an IServiceProvider is required. ([commit 022fab2](https://github.com/googleapis/google-cloud-dotnet/commit/022fab203f28fb9c608972af7f8b83f571ae5694))

## Version 1.3.0, released 2024-03-26

### New features

- Change netstandard2.1 target to netstandard2.0 ([commit 82bea85](https://github.com/googleapis/google-cloud-dotnet/commit/82bea850661975b9750ac30753528cc9d2e05240))

## Version 1.2.0, released 2024-02-28

No API surface changes; just dependency updates.

## Version 1.1.0, released 2023-11-07

### Bug fixes

- Change `start_time` in message `.google.cloud.datacatalog.lineage.v1.LineageEvent` to `required` as intended by api ([commit 05e8e92](https://github.com/googleapis/google-cloud-dotnet/commit/05e8e92352afedb7dc08a3b6a5ae60001b2462df))

### New features

- Add open lineage support ([commit 05e8e92](https://github.com/googleapis/google-cloud-dotnet/commit/05e8e92352afedb7dc08a3b6a5ae60001b2462df))

## Version 1.0.0, released 2023-03-27

Initial GA release.

### Documentation improvements

- Fixed formatting for several literal expressions ([commit 3b8cbd7](https://github.com/googleapis/google-cloud-dotnet/commit/3b8cbd7b18f4b092d4b2e3103fba245c8966d5c5))
- Update proto comments for better explanation of parent parameter ([commit 60870a1](https://github.com/googleapis/google-cloud-dotnet/commit/60870a18c75835a5fe482c0c16abcb7ba81060f7))

## Version 1.0.0-beta02, released 2023-01-19

### New features

- Enable REST transport in C# ([commit 31e55cd](https://github.com/googleapis/google-cloud-dotnet/commit/31e55cdbafe12bfae68e28a75a1b75ceb445684f))

## Version 1.0.0-beta01, released 2023-01-13

Initial release.
