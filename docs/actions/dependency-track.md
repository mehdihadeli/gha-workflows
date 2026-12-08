# dependency-track

Path: `.github/actions/dependency-track`

Optionally uploads a CycloneDX BOM to OWASP Dependency-Track. Upload is report-only: it never fails the pipeline on findings.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `enabled` | no | `false` | Set `true` to upload. When false the step only records a notice. |
| `url` | when enabled | `''` | Dependency-Track API base URL. |
| `api-key` | when enabled | `''` | Scoped BOM-upload API key. |
| `bom` | when enabled | | Path to the CycloneDX BOM, usually from [sbom-generator](sbom-generator.md). |
| `project-name` | when enabled | | Project name in Dependency-Track. |
| `project-version` | when enabled | | Project version, usually the release version. |

## Outputs

None.

## Usage

```yaml
- uses: ./.catalog/.github/actions/dependency-track
  with:
    enabled: true
    url: https://dtrack.example.internal
    api-key: ${{ secrets.DEPENDENCY_TRACK_API_KEY }}
    bom: artifacts/security/sbom.cyclonedx.json
    project-name: simple-api
    project-version: ${{ needs.ci.outputs.version }}
```

## Notes

- Keep the API key scoped to BOM upload only.
- Findings are visible in Dependency-Track, not used as a gate.
