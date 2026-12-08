# dotnet-test

Path: `.github/actions/dotnet-test`

Runs a test project on the selected platform and writes TRX results. It fails when no tests are discovered, so an empty suite cannot pass silently.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `project` | no | `''` | Test project. Empty records a notice and is not a pass. |
| `platform` | no | `vstest` | `vstest`, `mtp`, or `mtp-bridge`. |
| `results-directory` | no | `artifacts/tests` | Output directory for TRX and coverage. |
| `collect-coverage` | no | `false` | Collect OpenCover coverage. |

## Outputs

None. Results are written to `results-directory`.

## Usage

```yaml
- uses: ./.catalog/.github/actions/dotnet-test
  with:
    project: tests/MyApp.Tests/MyApp.Tests.csproj
    platform: vstest
    collect-coverage: true
```

## Notes

- Empty `project` is a notice, not a success. Set `require-tests: true` in [dotnet-ci](../workflows/dotnet-ci.md) to make it fail.
- Zero discovered tests fails the job.
- [sonar](sonar.md) imports TRX and OpenCover files from `artifacts/tests`.
