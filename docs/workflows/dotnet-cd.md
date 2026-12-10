# Reusable .NET CD

Path: `.github/workflows/dotnet-cd.yml`

Deploys one verified image produced by [dotnet-ci](dotnet-ci.md). It promotes the image through GitOps (default) or applies the image directly to one AKS deployment. Optional checks run after deployment: exact Argo CD reconciliation, HTTP smoke, k6 load, ZAP baseline, and runtime validation. Rollback restores the previous verified digest when enabled.

Only one deploy target runs per invocation: `gitops` or `aks`.

## Usage

```yaml
jobs:
  cd:
    needs: ci
    if: needs.ci.outputs.image != ''
    uses: mehdihadeli/gha-workflows/.github/workflows/dotnet-cd.yml@<catalog-commit>
    with:
      image: ${{ needs.ci.outputs.image }}
      version: ${{ needs.ci.outputs.version }}
      source-revision: ${{ github.sha }}
      source-ref: ${{ github.ref }}
      repo-url: https://gitea.example.internal/platform/gitops.git
      username: gitops-bot
      signing-identity: https://github.com/mehdihadeli/gha-workflows/.github/workflows/dotnet-ci.yml@<catalog-commit>
      catalog-ref: <catalog-commit>
      environment: dev
    secrets: inherit
```

The `image` value must be the immutable digest reference from CI. Do not pass a mutable tag.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `image` | yes | | Verified immutable image from dotnet-ci. |
| `source-revision` | yes | | Application commit that produced the image. |
| `repo-url` | yes | | HTTP(S) GitOps repository clone URL reachable from the runner. |
| `username` | yes | | GitOps bot username. |
| `version` | no | `''` | CI version for metadata. Never used to rebuild the image reference. |
| `registry` | no | `ghcr.io` | Registry hostname. |
| `image-name` | no | `''` | Registry-relative image name. Empty uses the caller repository. |
| `registry-username` | no | `''` | Registry pull user. |
| `source-ref` | no | `refs/heads/main` | Exact signed source ref: `main` or a stable or RC release tag. |
| `branch` | no | `main` | GitOps branch tracked by Argo CD. |
| `manifest-path` | no | `samples/argo-gitops/environments/dev/simple-api.yaml` | Helm values file to update. |
| `environment` | no | `dev` | GitHub environment, used as the approval boundary and concurrency key. Created on first use if missing; add protection rules in GitHub settings. |
| `deploy-target` | no | `gitops` | `gitops` or `aks`. |
| `runner` | no | `ubuntu-latest` | Runner for jobs. |
| `catalog-ref` | no | `main` | Catalog commit checked out at `.catalog`. |
| `signing-identity` | no | catalog `main` identity | Exact CI workflow identity used for verification. |
| `validate-deployment` | no | `false` | Enable exact-revision reconciliation and runtime validation. |
| `argocd-server` | no | `''` | Argo CD HTTPS API base URL. |
| `argocd-application` | no | `simple-api-dev` | Argo CD Application name. |
| `argocd-ca-file` | no | `''` | Trusted CA PEM path for a private Argo CD certificate. |
| `argocd-allow-http` | no | `false` | Isolated local lab only. |
| `application-url` | no | `''` | Application base URL for smoke, load, DAST, and AKS validation. |
| `health-path` | no | `/health` | Health endpoint returning HTTP 200. |
| `api-path` | no | `/weatherforecast` | JSON API endpoint. |
| `json-kind` | no | `array` | `array` or `object`. |
| `enable-k6` | no | `false` | Run the k6 gate. |
| `k6-script` | no | `deployments/validation/smoke-load.js` | Repository-relative k6 script. |
| `enable-zap` | no | `false` | Run the passive ZAP baseline against an authorized target only. |
| `enable-rollback` | no | `false` | Restore the previous verified digest after failed checks. |

## Secrets

| Secret | Required | Description |
| --- | --- | --- |
| `gitops-token` | yes | Bot token with write access only to the GitOps repository. |
| `registry-token` | no | Pull credentials for a non-GHCR registry. GHCR uses `github.token`. |
| `argocd-token` | no | Project-scoped `applications,get` token. No sync or cluster permission. |
| `azure-client-id` | when `deploy-target: aks` | Entra app client ID for OIDC login. |
| `slack-webhook-url` | no | Incoming webhook for failure notifications. |

## Outputs

| Output | Description |
| --- | --- |
| `gitops-revision` | Exact desired-state commit. Empty for stale source builds. |
| `promotion-status` | Promotion result from the deploy job. |
| `validated` | `true` only after every enabled deployment check succeeds. |
| `rollback-status` | `rolled-back` only after restore, reconciliation, and smoke pass. Otherwise `not-run`. |
| `rollback-revision` | Recovery GitOps commit, when one was pushed. |

## Deploy targets

- `gitops`: promotes the digest in the GitOps repository. Argo CD reconciles it. See [GitOps](../gitops.md).
- `aks`: logs in with OIDC, sets the AKS context with kubelogin, and runs `kubectl set image` followed by `rollout status`. It needs the `AKS_*` variables and `azure-client-id`.

## Notes

- The workflow uses `permissions: {}` at the top level. Each job declares its own permissions.
- Concurrency is keyed by repository and `environment`, with `cancel-in-progress: false`, so GitOps writes are serialized.
- Composite actions load from the `.catalog` checkout.
- Action guides: [actions index](../actions/README.md).
