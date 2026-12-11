# verify-image

Path: `.github/actions/verify-image`

Verifies an image signature with Cosign. It checks the exact signing identity, GitHub OIDC claims (repository, commit, ref, and push trigger), and the CycloneDX SBOM attestation. Used before any promotion.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `image` | yes | | Immutable `repo@sha256:...` reference. |
| `registry` | no | `ghcr.io` | Registry hostname. |
| `image-name` | no | `''` | Registry-relative name. Empty uses the caller repository. |
| `source-revision` | yes | | Commit expected in the certificate. |
| `source-ref` | no | `refs/heads/main` | Ref expected in the certificate. |
| `signing-identity` | yes | | Exact signing workflow identity. |

## Outputs

None.

## Usage

```yaml
- uses: ./.catalog/.github/actions/verify-image
  with:
    image: ${{ needs.ci.outputs.image }}
    source-revision: ${{ github.sha }}
    signing-identity: https://github.com/mehdihadeli/gha-workflows/.github/workflows/dotnet-ci.yml@<catalog-commit>
```

## Notes

- Cosign is installed by cosign-installer v4.1.4 (bundled cosign v3.1.5).
- A wrong identity, commit, or ref fails the job. Do not relax these values to make a run pass.
- Called by [promote-gitops](promote-gitops.md) before promotion.
