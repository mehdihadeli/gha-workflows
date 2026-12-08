# iac-scan

Path: `.github/actions/iac-scan`

Scans infrastructure-as-code with Checkov. In `kustomize` mode it renders the overlay first, then scans the rendered Kubernetes manifests, the Dockerfile, and GitHub Actions workflows.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `directory` | no | `deployments/gitops/environments/local` | Overlay or directory to scan. |
| `mode` | no | `kustomize` | `kustomize` renders then scans. `directory` scans files as-is. |
| `frameworks` | no | `terraform,dockerfile,kubernetes` | Checkov frameworks. |
| `config-file` | no | `''` | Checkov configuration file. |
| `soft-fail` | no | `false` | Report findings without failing. |
| `enable-snyk` | no | `false` | Enable the optional Snyk IaC gate. |
| `snyk-token` | no | `''` | Required when `enable-snyk` is true. |
| `upload-sarif` | no | `true` | Upload SARIF to code scanning. |
| `dockerfile` | no | `Dockerfile` | Dockerfile checked in kustomize mode. |
| `require-docker-healthcheck` | no | `true` | Require a Docker healthcheck in the Dockerfile. |

## Outputs

None.

## Usage

```yaml
- uses: ./.catalog/.github/actions/iac-scan
  with:
    directory: deployments/gitops/environments/local
    mode: kustomize
```

## Notes

- Kustomize mode needs `kubectl` on the runner. Install it with `azure/setup-kubectl` in the calling job.
- Set `require-docker-healthcheck: false` only for shell-less images that rely on Kubernetes probes.
