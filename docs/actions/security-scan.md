# security-scan

Path: `.github/actions/security-scan`

Shared scanning engine for Trivy, Grype, and optional Snyk. It enforces severity policy, produces inventories and SARIF, and writes summaries. The public wrappers [sca-scan](sca-scan.md), [container-scan](container-scan.md), and the IaC path delegate here.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `type` | no | `fs` | `fs`, `repo`, `image`, or `iac`. |
| `target` | no | `.` | Scan target. |
| `scope` | no | `app` | `source`, `app`, `image`, or `iac`. |
| `severity` | no | `HIGH,CRITICAL` | Trivy severities that fail. |
| `exit-code` | no | `1` | Exit code on breach. |
| `scanners` | no | `vuln,secret` | Trivy scanners. |
| `skip-dirs` | no | `.git,.catalog` | Directories to exclude. |
| `trivyignores` | no | `''` | `.trivyignore` path. |
| `enable-trivy` | no | `true` | Run Trivy. |
| `enable-grype` | no | `true` | Run Grype. |
| `enable-snyk` | no | `false` | Run Snyk. |
| `snyk-target` | no | `''` | Snyk target. |
| `snyk-token` | no | `''` | Required when `enable-snyk` is true. |
| `dockerfile` | no | `Dockerfile` | Dockerfile for context. |
| `artifact-name` | no | `''` | Name for uploaded reports. |
| `upload-sarif` | no | `true` | Upload SARIF to code scanning. |

## Outputs

| Output | Description |
| --- | --- |
| `grype-threshold` | Severity threshold applied to Grype. |

## Usage

```yaml
- uses: ./.catalog/.github/actions/security-scan
  with:
    type: image
    target: ${{ steps.load.outputs.image }}
    scope: image
```

## Notes

- `snyk-token` is required when `enable-snyk` is true.
- Scanner results are evidence. The `exit-code` and `severity` settings decide what blocks.
- Prefer the wrapper actions unless you need the full option set.
