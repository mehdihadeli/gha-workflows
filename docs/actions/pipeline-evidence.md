# pipeline-evidence

Path: `.github/actions/pipeline-evidence`

Collects the job results of a pipeline, checks that every required job succeeded, writes an evidence report, and outputs a gate status. Used as the final gate before release.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `stage-results` | yes | | `toJSON(needs)` of the jobs being evaluated. |
| `required-jobs` | no | `''` | Comma-separated job names that must succeed. |
| `name` | no | `ci-evidence` | Name of the uploaded evidence artifact. |
| `image` | no | `''` | Image reference recorded in the evidence. |
| `source-revision` | no | `github.sha` | Commit recorded in the evidence. |
| `configuration` | no | `{}` | Configuration JSON recorded in the evidence. |
| `gitops-revision` | no | `''` | GitOps commit recorded in the evidence. |

## Outputs

| Output | Description |
| --- | --- |
| `gate-status` | `PASS`, `FAIL`, or `REPORT_ONLY`. |

## Usage

```yaml
- uses: ./.catalog/.github/actions/pipeline-evidence
  id: evidence
  with:
    stage-results: ${{ toJSON(needs) }}
    required-jobs: quality,secret-scan,sast-scan,sca-scan,build
    image: ${{ steps.push.outputs.image }}
```

## Notes

- Uploads the evidence artifact, retained 30 days.
- Put only release-gating jobs in `required-jobs`. Gate status is `FAIL` when a listed job does not succeed.
