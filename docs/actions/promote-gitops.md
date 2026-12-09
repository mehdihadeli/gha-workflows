# promote-gitops

Path: `.github/actions/promote-gitops`

Promotes or rolls back an image digest in a GitOps repository. For `promote`, it first verifies the image signature with [verify-image](verify-image.md). It then sets `image.repository` and `image.digest` in the Helm values file, removes `image.tag`, and commits the change. Argo CD reconciles the new desired state.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `operation` | no | `promote` | `promote` or `rollback`. |
| `promotion-revision` | no | `''` | Revision to restore for `rollback`. |
| `image` | yes | | Immutable image digest reference. |
| `registry` | no | `ghcr.io` | Registry hostname for verification. |
| `image-name` | no | `''` | Registry-relative name. |
| `registry-username` | no | `''` | Registry user. |
| `registry-token` | no | `''` | Registry token. |
| `source-revision` | yes | | Application commit expected in the signature. |
| `source-ref` | no | `refs/heads/main` | Source ref expected in the signature. |
| `signing-identity` | yes | | Exact signing identity to verify. |
| `repo-url` | yes | | GitOps repository URL. |
| `branch` | no | `main` | Branch to update. |
| `manifest-path` | no | `environments/local/simple-api.yaml` | Helm values file to edit. Must contain `image.repository`. |
| `username` | yes | | Commit author and Git username. |
| `token` | yes | | Git token with write access to the GitOps repository only. |

## Outputs

| Output | Description |
| --- | --- |
| `revision` | GitOps commit SHA. |
| `status` | `promoted`, `unchanged`, `stale`, `reverted`, or `superseded`. |
| `image` | Image digest reference that was written. |

## Usage

Called by [dotnet-cd](../workflows/dotnet-cd.md). Direct use:

```yaml
- uses: ./.catalog/.github/actions/promote-gitops
  id: promote
  with:
    image: ${{ needs.ci.outputs.image }}
    source-revision: ${{ github.sha }}
    signing-identity: ${{ vars.SIGNING_IDENTITY }}
    repo-url: https://gitea.example.internal/platform/gitops.git
    username: gitops-bot
    token: ${{ secrets.GITOPS_TOKEN }}
```

## Notes

- Check `status` before treating the promotion as applied. `unchanged`, `stale`, and `superseded` do not change the desired state for this run.
- The GitOps token must not have cluster access.
- See [GitOps](../gitops.md) for the promotion model.
