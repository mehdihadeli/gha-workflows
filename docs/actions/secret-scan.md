# secret-scan

Path: `.github/actions/secret-scan`

Detects committed secrets with Gitleaks. It uses the Gitleaks action for git history scans that enforce failure, and the pinned Gitleaks CLI in Docker otherwise.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `config-path` | no | `''` | Gitleaks configuration file. |
| `fail-on-leak` | no | `true` | Fail the job when secrets are found. |
| `scan-mode` | no | `git` | `git` scans history, `dir` scans files. |
| `gitleaks-license` | no | `''` | License for organization-owned repositories. |
| `upload-sarif` | no | `true` | Upload SARIF to code scanning. |

## Outputs

None. The `secret-scan` artifact is retained 30 days.

## Usage

```yaml
- uses: ./.catalog/.github/actions/secret-scan
  with:
    scan-mode: git
    fail-on-leak: true
  secrets:
    gitleaks-license: ${{ secrets.GITLEAKS_LICENSE }}
```

## Notes

- Organization-owned repositories need `gitleaks-license`.
- Use `fetch-depth: 0` on checkout for history scans.
- Gitleaks is pinned to 8.30.1.
