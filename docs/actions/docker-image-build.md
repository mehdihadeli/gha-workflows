# docker-image-build

Path: `.github/actions/docker-image-build`

Builds a candidate image locally and never pushes it. The image is saved as a compressed archive and uploaded as the `container-candidate` artifact, so the same bytes can be scanned, then loaded and pushed later.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `context` | no | `.` | Docker build context. |
| `dockerfile` | no | `Dockerfile` | Dockerfile path. |
| `registry` | no | `ghcr.io` | Registry hostname, used for tag naming. |
| `image-name` | no | `''` | Registry-relative name. Empty uses the caller repository. |
| `registry-username` | no | `''` | Registry user. Unused for local builds. |
| `registry-token` | no | `''` | Registry token. Unused for local builds. |
| `docker-tag` | no | `''` | Release Docker tag. |
| `publish-latest` | no | `false` | Also tag `latest`. |
| `platforms` | no | `linux/amd64` | Single platform. |

## Outputs

| Output | Description |
| --- | --- |
| `tag` | Candidate tag. |
| `tags` | All tags applied to the candidate. |
| `labels` | OCI labels. |
| `image-id` | Local image ID, verified by [image-load](image-load.md). |
| `archive-sha256` | SHA-256 of the archive, verified on load. |

## Usage

```yaml
- uses: ./.catalog/.github/actions/docker-image-build
  id: build
  with:
    context: .
    dockerfile: Dockerfile
    docker-tag: ${{ needs.ci.outputs.docker_tag }}
```

## Notes

- Uploads `artifacts/image/candidate.tar.gz` as `container-candidate`, retained 7 days.
- Only one platform is supported, because the archive must match a single image ID.
- Does not push. Use [docker-image-push](docker-image-push.md) after scans pass.
