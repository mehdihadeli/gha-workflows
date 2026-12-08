# sonar

Path: `.github/actions/sonar`

Runs SonarCloud analysis for a .NET project with `dotnet-sonarscanner` 12.1.0. It imports TRX and OpenCover reports from `artifacts/tests`, then waits for the quality gate.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `project` | yes | | Solution or project to analyze. |
| `project-key` | yes | | Sonar project key. |
| `organization` | no | `''` | Required for SonarCloud. |
| `host-url` | no | `https://sonarcloud.io` | Sonar server URL. |
| `token` | yes | | Sonar analysis token. |

## Outputs

None.

## Usage

```yaml
- uses: ./.catalog/.github/actions/sonar
  with:
    project: src/MyApp.sln
    project-key: my-org_simple-api
    organization: my-org
    token: ${{ secrets.SONAR_TOKEN }}
```

## Notes

- Run [dotnet-test](dotnet-test.md) with coverage first so reports exist in `artifacts/tests`.
- The quality gate wait is 600 seconds.
- Enable in [dotnet-ci](../workflows/dotnet-ci.md) with `enable-sonar: true`.
