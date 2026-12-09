# Reusable .NET CI

Path: `.github/workflows/dotnet-ci.yml`

Builds, scans, and packages a .NET application into one candidate image. It runs quality, secret, SAST, and source SCA gates, builds and scans the image, and signs and publishes only eligible `main` or release-tag pushes. Pull requests and non-release refs produce evidence but no published image.

## Usage

```yaml
jobs:
  ci:
    uses: mehdihadeli/gha-workflows/.github/workflows/dotnet-ci.yml@<catalog-commit>
    with:
      project: src/MyApp.sln
      publish-project: src/MyApp.Api/MyApp.Api.csproj
      test-project: tests/MyApp.Tests/MyApp.Tests.csproj
      catalog-ref: <catalog-commit>
      signing-identity: https://github.com/mehdihadeli/gha-workflows/.github/workflows/dotnet-ci.yml@<catalog-commit>
    secrets: inherit
```

Use the same commit for the workflow reference and `catalog-ref`. Set `signing-identity` to the exact identity of the CI workflow, because CD and image verification check it. The default is the catalog `main` identity, which is a bootstrap value only.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `project` | yes | | Project or solution to restore, format, and build. |
| `publish-project` | no | `''` | Application csproj when `project` is a solution. |
| `test-project` | no | `''` | Unit test project. Empty reports that no suite is configured. |
| `test-platform` | no | `vstest` | `vstest`, `mtp`, or `mtp-bridge`. |
| `e2e-test-project` | no | `''` | End-to-end test project. |
| `e2e-test-platform` | no | `vstest` | Platform for the e2e project. |
| `require-tests` | no | `false` | Require a configured test suite. |
| `collect-coverage` | no | `false` | Collect coverage in the test step. |
| `dotnet-version` | no | `10.0.x` | SDK version. |
| `sbom-generator` | no | `trivy` | Image SBOM generator: `trivy` or `syft`. |
| `dockerfile` | no | `Dockerfile` | Dockerfile path. |
| `build-context` | no | `.` | Docker build context. |
| `platforms` | no | `linux/amd64` | Single platform for the scanned candidate. |
| `registry` | no | `ghcr.io` | Registry hostname. |
| `image-name` | no | `''` | Registry-relative image name. Empty uses the caller repository. |
| `registry-username` | no | `''` | Registry login user. Empty uses the GitHub actor. |
| `iac-directory` | no | `samples/argo-gitops/charts/simple-api` | Helm chart scanned by IaC checks. |
| `iac-values` | no | `samples/argo-gitops/environments/local/simple-api.yaml` | Helm values file used to render `iac-directory`. |
| `require-docker-healthcheck` | no | `true` | Require a Docker healthcheck. Disable only for shell-less images with Kubernetes probes. |
| `runner` | no | `ubuntu-latest` | Runner for release-eligible pushes to `main`. |
| `catalog-ref` | no | `main` | Catalog commit checked out at `.catalog`. |
| `enable-snyk` | no | `false` | Enable the Snyk gate. Requires `snyk-token`. |
| `enable-sonar` | no | `false` | Enable the SonarCloud or SonarQube gate. |
| `sonar-project-key` | no | `''` | Sonar project key. |
| `sonar-organization` | no | `''` | SonarCloud organization. |
| `sonar-host-url` | no | `https://sonarcloud.io` | Sonar server URL. |
| `enable-dependency-track` | no | `false` | Upload the SBOM to Dependency-Track. |
| `dependency-track-url` | no | `''` | Dependency-Track base URL. |
| `signing-identity` | no | catalog `main` identity | Exact identity of this signing workflow. |

## Secrets

| Secret | Required | Description |
| --- | --- | --- |
| `registry-token` | no | Push credentials for a non-GHCR registry. GHCR uses `github.token`. |
| `gitleaks-license` | no | Gitleaks license for organization-owned repositories. |
| `snyk-token` | no | Token for enabled Snyk scans. |
| `sonar-token` | no | Token for enabled Sonar analysis. |
| `dependency-track-api-key` | no | Scoped BOM-upload key for Dependency-Track. |

## Outputs

| Output | Description |
| --- | --- |
| `image` | Signed and verified immutable image. Empty outside eligible releases. |
| `version` | Calculated release version. Empty for non-release refs. |
| `assembly_version` | NBGV assembly version. |
| `informational_version` | Version with source commit metadata. |
| `docker_tag` | Docker-compatible release tag. |
| `environment` | `dev`, `staging`, `production`, or `none`. Empty for non-release refs. |
| `commit` | Short source commit SHA. |

Pass `image` to [dotnet-cd](dotnet-cd.md) from a dependent job in the same run.

## Notes

- Permissions default to `contents: read`. Jobs that upload SARIF or sign images add their own scopes.
- Gates are chained through `needs`. Skipped or failed gates block dependent release jobs.
- Composite actions in this workflow load from the `.catalog` checkout. Do not copy single actions out of the catalog.
- Action guides: [actions index](../actions/README.md).
