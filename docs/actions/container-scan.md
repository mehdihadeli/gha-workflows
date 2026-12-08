# container-scan

Path: `.github/actions/container-scan`

Scans a built container image for vulnerabilities. It is a thin wrapper that calls [security-scan](security-scan.md) with `type: image`.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `image-ref` | yes | | Image reference to scan. |
| `severity` | no | `HIGH,CRITICAL` | Trivy severities that fail the gate. |
| `exit-code` | no | `1` | Exit code when findings meet the threshold. |
| `trivyignores` | no | `''` | Path to a `.trivyignore` file. |
| `enable-grype` | no | `true` | Run Grype as a second scanner. |
| `enable-snyk` | no | `false` | Run Snyk image scan. |
| `snyk-token` | no | `''` | Required when `enable-snyk` is true. |
| `dockerfile` | no | `Dockerfile` | Dockerfile for policy context. |
| `artifact-name` | no | `''` | Artifact name for reports. |
| `upload-sarif` | no | `true` | Upload SARIF to code scanning. |

## Outputs

None. Reports are written to artifacts and the job summary.

## Usage

```yaml
- uses: ./.catalog/.github/actions/container-scan
  with:
    image-ref: ${{ steps.load.outputs.image }}
    severity: HIGH,CRITICAL
```

## Notes

- Requires the catalog checkout at `.catalog`.
- Use the immutable image produced by [image-load](image-load.md), not a mutable tag.
