# calculate-version

Path: `.github/actions/calculate-version`

Validates the root `version.json`, installs Nerdbank.GitVersioning (NBGV), and derives the release version, Docker tag, and target environment for the current ref.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `dotnet-version` | no | `10.0.x` | SDK used to install the NBGV tool. |

## Outputs

| Output | Description |
| --- | --- |
| `version` | Release version. Empty for non-release refs. |
| `assembly_version` | NBGV assembly version. |
| `informational_version` | Version with commit metadata. |
| `environment` | `dev`, `staging`, `production`, or `none`. |
| `docker_tag` | Docker-compatible tag. |
| `commit` | Short commit SHA. |

## Usage

```yaml
- uses: actions/checkout@11d5960a326750d5838078e36cf38b85af677262
  with:
    fetch-depth: 0
- uses: ./.catalog/.github/actions/calculate-version
  id: version
  with:
    dotnet-version: 10.0.x
```

## Notes

- Needs full git history (`fetch-depth: 0`). A shallow clone gives wrong heights.
- The NBGV tool installs the latest stable release on each run. It is not pinned.
- Used by [dotnet-ci](../workflows/dotnet-ci.md), which exposes these values as outputs.
