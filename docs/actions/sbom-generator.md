# sbom-generator

Path: `.github/actions/sbom-generator`

Generates software bill of materials (SBOM) inventories in CycloneDX and SPDX formats, plus a human-readable table. It is an inventory step, not a vulnerability gate.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `generator` | no | `trivy` | `trivy` or `syft`. SCA inventories still use Trivy. |
| `type` | yes | | `fs` or `image`. |
| `target` | yes | | Directory or image reference to inventory. |
| `scope` | yes | | `app` or `image`. |
| `output-directory` | no | `artifacts/security` | Where files are written. |

## Outputs

| Output | Description |
| --- | --- |
| `cyclonedx` | Path to the CycloneDX JSON file. |
| `spdx` | Path to the SPDX JSON file. |
| `table` | Path to the text table. |

## Usage

```yaml
- uses: ./.catalog/.github/actions/sbom-generator
  id: sbom
  with:
    type: fs
    target: artifacts/publish
    scope: app
```

## Notes

- Use `scope: app` for the published application and `scope: image` for the built image.
- The CycloneDX output feeds [dependency-track](dependency-track.md) and [image-signer](image-signer.md) attestations.
