# image-load

Path: `.github/actions/image-load`

Downloads the `container-candidate` artifact from the CI run, verifies its SHA-256, loads it into Docker, and confirms the loaded image ID. It ensures the image scanned in CI is the image that gets pushed.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `tag` | yes | | Candidate tag from [docker-image-build](docker-image-build.md). |
| `image-id` | yes | | Expected local image ID. |
| `archive-sha256` | yes | | Expected archive SHA-256. |

## Outputs

Loaded image tag and reference are available to later steps. Check the action's `action.yml` for the exact output names.

## Usage

```yaml
- uses: ./.catalog/.github/actions/image-load
  id: load
  with:
    tag: ${{ needs.build.outputs.tag }}
    image-id: ${{ needs.build.outputs.image-id }}
    archive-sha256: ${{ needs.build.outputs.archive-sha256 }}
```

## Notes

- Fails on any checksum or image-ID mismatch.
- Must run in the same workflow run that produced the artifact.
