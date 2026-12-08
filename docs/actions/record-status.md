# record-status

Path: `.github/actions/record-status`

Writes a standard status table to the job summary. Other actions call it to report pass, fail, cancelled, not-run, or report-only results from their steps in one consistent format.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `title` | yes | | Summary heading. |
| `tool` | no | `''` | Tool name shown in the table. |
| `details` | no | `''` | Free-text detail line. Step outputs and secrets are never rendered. |
| `step-results` | yes | | `toJSON(steps)` of the step outcomes to evaluate. |
| `operation-steps` | yes | | Steps that perform the operation. |
| `completion-mode` | no | `all` | `all` or `any` steps must complete. |
| `success-label` | no | `COMPLETED` | Label shown on success. |
| `job-status` | no | `success` | Job status, usually `${{ job.status }}`. |
| `enabled` | no | `true` | When false, records `NOT_RUN`. |
| `report-only` | no | `false` | When true, records `REPORT_ONLY` instead of a failure. |

## Outputs

| Output | Description |
| --- | --- |
| `status` | `PASS`, `VERIFIED`, `FAIL`, `CANCELLED`, `UNKNOWN`, `NOT_RUN`, `REPORT_ONLY`, or the `success-label`. |

## Usage

```yaml
- uses: ./.catalog/.github/actions/record-status
  if: always()
  with:
    title: Secret scan
    tool: Gitleaks
    step-results: ${{ toJSON(steps) }}
    operation-steps: scan
    job-status: ${{ job.status }}
```

## Notes

- Requires the catalog checkout at `.catalog`.
- Run with `if: always()` so cancelled and failed runs are still recorded.
