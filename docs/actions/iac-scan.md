# iac-scan

Path: `.github/actions/iac-scan`

Scans infrastructure-as-code with Checkov. In `helm` mode it runs `helm dependency build`, then `helm template` with `values`, and scans the rendered Kubernetes manifests, the Dockerfile, and GitHub Actions workflows.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `directory` | no | `samples/argo-gitops/charts/simple-api` | Helm chart directory to render and scan. |
| `values` | no | `samples/argo-gitops/environments/local/simple-api.yaml` | Helm values file used to render `directory` in `helm` mode. |
| `mode` | no | `helm` | `helm` renders then scans. `directory` scans files as-is. |
| `frameworks` | no | `terraform,dockerfile,kubernetes` | Checkov frameworks. |
| `config-file` | no | `''` | Checkov configuration file. |
| `soft-fail` | no | `false` | Report findings without failing. |
| `enable-snyk` | no | `false` | Enable the optional Snyk IaC gate. |
| `snyk-token` | no | `''` | Required when `enable-snyk` is true. |
| `upload-sarif` | no | `true` | Upload SARIF to code scanning. |
| `dockerfile` | no | `Dockerfile` | Dockerfile checked in helm mode. |
| `require-docker-healthcheck` | no | `true` | Require a Docker healthcheck in the Dockerfile. |

## Outputs

None.

## Usage

```yaml
- uses: ./.catalog/.github/actions/iac-scan
  with:
    directory: samples/argo-gitops/charts/simple-api
    mode: helm
    values: samples/argo-gitops/environments/local/simple-api.yaml
```

## Notes

- Helm mode installs Helm v3.18.4 through `azure/setup-helm`, pinned to a full commit SHA. The chart must have its dependencies resolvable, since `helm dependency build` runs before rendering.
- Set `require-docker-healthcheck: false` only for shell-less images that rely on Kubernetes probes.
