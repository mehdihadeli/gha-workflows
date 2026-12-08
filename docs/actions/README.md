# Composite actions

Each action has its own guide. Actions are in `.github/actions/<name>`.

Consumers must check out the complete catalog at `.catalog`. Nested actions and sibling scripts reference `./.catalog/.github/actions/...`, so copying one action directory is not enough. Every action records its outcome with [record-status](record-status.md) unless noted.

## Build and test

| Action | Purpose |
| --- | --- |
| [dotnet-setup](dotnet-setup.md) | Install the SDK and restore with locked dependencies |
| [dotnet-build](dotnet-build.md) | Release build with warnings and code-style diagnostics as errors |
| [dotnet-quality](dotnet-quality.md) | Style, CSharpier, analyzer, and diagnostic checks without editing source |
| [dotnet-test](dotnet-test.md) | Run a selected test platform and fail on zero tests |
| [dotnet-publish](dotnet-publish.md) | Publish the application for SCA and SBOM |
| [sonar](sonar.md) | SonarCloud or SonarQube analysis and quality gate |

## Container

| Action | Purpose |
| --- | --- |
| [hadolint](hadolint.md) | Dockerfile policy lint |
| [docker-image-build](docker-image-build.md) | Build, archive, and retain a candidate image without pushing |
| [image-load](image-load.md) | Verify and load the retained candidate archive |
| [docker-image-push](docker-image-push.md) | Push the scanned candidate and return its digest |
| [image-signer](image-signer.md) | Sign, attest, and verify an image with Cosign |
| [verify-image](verify-image.md) | Verify signer identity, source claims, and SBOM attestation |

## Security and supply chain

| Action | Purpose |
| --- | --- |
| [security-scan](security-scan.md) | Shared Trivy, Grype, and optional Snyk policy engine |
| [sca-scan](sca-scan.md) | Dependency and secret SCA entry point over security-scan |
| [container-scan](container-scan.md) | Container vulnerability scan over security-scan |
| [secret-scan](secret-scan.md) | Gitleaks secret detection |
| [sast-scan](sast-scan.md) | Semgrep static analysis |
| [sbom-generator](sbom-generator.md) | CycloneDX and SPDX inventories |
| [iac-scan](iac-scan.md) | Checkov scans for rendered Kubernetes and IaC |
| [dependency-track](dependency-track.md) | Optional BOM upload |
| [pipeline-evidence](pipeline-evidence.md) | Required-job gate and evidence artifacts |

## Deployment and runtime

| Action | Purpose |
| --- | --- |
| [promote-gitops](promote-gitops.md) | Promote or roll back an image digest in a GitOps repository |
| [argocd-wait](argocd-wait.md) | Wait for an exact Argo CD revision, Synced, and Healthy |
| [http-smoke](http-smoke.md) | Health and JSON API smoke test |
| [k6](k6.md) | Load test with enforced thresholds |
| [zap-baseline](zap-baseline.md) | Passive OWASP ZAP baseline |

## Utility

| Action | Purpose |
| --- | --- |
| [calculate-version](calculate-version.md) | NBGV release version, Docker tag, and environment |
| [record-status](record-status.md) | Write a status table to the job summary |
