# sast-scan

Path: `.github/actions/sast-scan`

Runs Semgrep static analysis in the pinned `semgrep/semgrep:1.184.0` container, using the default security rulesets, and uploads SARIF results.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `rules` | no | `p/security-audit p/ci p/owasp-top-ten` | Space-separated Semgrep rulesets. |
| `upload-sarif` | no | `true` | Upload SARIF to code scanning. |

## Outputs

None. SARIF is uploaded with category `semgrep`, and the `sast-scan` artifact is retained 30 days.

## Usage

```yaml
- uses: ./.catalog/.github/actions/sast-scan
  with:
    rules: p/security-audit p/ci p/owasp-top-ten
```

## Notes

- Requires `security-events: write` on the job to upload SARIF.
- Requires Docker on the runner.
