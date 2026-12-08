# docker-image-push

Path: `.github/actions/docker-image-push`

Pushes the already-built and already-scanned candidate. It does not rebuild, so the pushed bytes are the bytes that passed the gates. It returns the immutable repository digest.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `tag` | yes | | Candidate tag from [docker-image-build](docker-image-build.md) or [image-load](image-load.md). |
| `registry` | no | `ghcr.io` | Registry hostname. |
| `image-name` | no | `''` | Registry-relative name. Empty uses the caller repository. |
| `registry-username` | no | `''` | Registry user. Empty uses the GitHub actor. |
| `registry-token` | yes | | Push credential. GHCR can use `github.token` with `packages: write`. |
| `docker-tag` | no | `''` | Release tag to add. |
| `publish-latest` | no | `false` | Also tag `latest`. |

## Outputs

| Output | Description |
| --- | --- |
| `image` | Immutable `repository@sha256:<digest>` reference. |
| `digest` | Manifest digest. |
| `repository` | Repository name. |
| `tags` | Tags pushed. |

## Usage

```yaml
- uses: ./.catalog/.github/actions/docker-image-push
  id: push
  with:
    tag: ${{ steps.load.outputs.tag }}
    registry-token: ${{ secrets.GITHUB_TOKEN }}
```

## Notes

- Runs only after all security gates succeed in [dotnet-ci](../workflows/dotnet-ci.md).
- Consumers must use `image` (the digest reference), never a mutable tag, when promoting.
