# hadolint

Path: `.github/actions/hadolint`

Lints a Dockerfile for best-practice and policy problems using Hadolint in Docker.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `dockerfile` | no | `Dockerfile` | Dockerfile to lint. |

## Outputs

None.

## Command

Runs `hadolint/hadolint:v2.15.1` with `--failure-threshold warning`.

## Usage

```yaml
- uses: ./.catalog/.github/actions/hadolint
  with:
    dockerfile: Dockerfile
```

## Notes

- Any warning or higher fails the job.
- Requires Docker on the runner.
