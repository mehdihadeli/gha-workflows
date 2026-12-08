# sca-scan

Path: `.github/actions/sca-scan`

Public software composition analysis (SCA) entry point. Scans source, application, or image dependencies and secrets. It delegates to [security-scan](security-scan.md) and forwards its inputs unchanged.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `type` | no | `fs` | `fs`, `repo`, or `image`. |
| `target` | no | `.` | Path, repository, or image to scan. |
| `scope` | no | `app` | `source`, `app`, or `image`. |
| `severity` | no | `HIGH,CRITICAL` | Severities that fail the gate. |
| `exit-code` | no | `1` | Exit code on threshold breach. |
| `scanners` | no | `vuln,secret` | Trivy scanners to run. |
| `skip-dirs` | no | `.git,.catalog` | Directories to exclude. |
| `trivyignores` | no | `''` | Path to a `.trivyignore` file. |
| `enable-grype` | no | `true` | Run Grype as a second scanner. |
| `enable-snyk` | no | `false` | Run Snyk. |
| `snyk-target` | no | `''` | Snyk target. |
| `snyk-token` | no | `''` | Required when `enable-snyk` is true. |
| `dockerfile` | no | `Dockerfile` | Dockerfile for context. |
| `upload-sarif` | no | `true` | Upload SARIF to code scanning. |

## Outputs

None.

## Usage

```yaml
- uses: ./.catalog/.github/actions/sca-scan
  with:
    type: fs
    target: .
    scope: app
```

## Notes

- Requires the catalog checkout at `.catalog`.
- Skips `.git` and `.catalog` by default so the catalog is not scanned as application code.
