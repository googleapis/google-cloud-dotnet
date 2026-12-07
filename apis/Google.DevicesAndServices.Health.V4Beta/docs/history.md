# Version history

## Version 1.0.0-beta04, released 2026-12-07

### New features

- Add `mindfulness-session`, `speed`, `step-cadence`, `stride-length`, `running-vertical-oscillation`, and `heart-rate-notification` data types to the beta channel

### Documentation improvements

- Clarify that `{data_point}` IDs are system-generated
- Document that `*_UNSPECIFIED` enum values are not supported in `UpdateSettings`

## Version 1.0.0-beta03, released 2026-12-03

### New features

- Add OvulationTest.test_type (TestType enum) and OvulationTestResult.OWN_METHOD
- Add LIMBS_SWELLING, FACE_SWELLING, and NASAL_CONGESTION to SymptomValue
- Add location.readonly and *.writeonly OAuth scopes

### Documentation improvements

- Update DailyRollUpDataPointsRequest.page_size limits

## Version 1.0.0-beta02, released 2026-10-19

### New features

- Add `next_page_token` to `DailyRollUpDataPointsResponse`

### Bug fixes

- Remove the Skin Temperature data type from the beta channel

### Documentation improvements

- Clarify that `{user}` in resource names can be the `me` alias or the

## Version 1.0.0-beta01, released 2026-10-09

### New features

- Initial generation for Google.DevicesAndServices.Health.V4Beta

