# argocd-wait

Path: `.github/actions/argocd-wait`

Waits until an Argo CD Application reports the exact GitOps revision, `Synced`, and `Healthy`, and that the expected image is present. It reads the Argo CD API only. It does not sync or change the cluster.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `server` | yes | | Argo CD HTTPS API base URL. |
| `application` | yes | | Argo CD Application name. |
| `revision` | yes | | Exact GitOps commit expected on the Application. |
| `image` | yes | | Immutable image that must appear in the Application. |
| `token` | yes | | Token with `applications,get` only. |
| `timeout-seconds` | no | `900` | Wait limit, 1 to 1800 seconds. |
| `ca-file` | no | `''` | Trusted CA PEM for a private Argo CD certificate. |
| `allow-http` | no | `false` | Permits plain HTTP. Isolated local lab only. |

## Outputs

None. The result is written with [record-status](record-status.md) in the job summary.

## Usage

```yaml
- uses: ./.catalog/.github/actions/argocd-wait
  with:
    server: https://argocd.example.internal
    application: simple-api-local
    revision: ${{ needs.deploy.outputs.revision }}
    image: ${{ needs.deploy.outputs.image }}
    token: ${{ secrets.ARGOCD_TOKEN }}
```

## Notes

- Requires the catalog checkout at `.catalog` because it runs `wait.py`.
- Give the token the narrowest project-scoped read permission. Do not reuse an admin token.
- A timeout fails the job. It does not roll back.
