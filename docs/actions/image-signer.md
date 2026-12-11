# image-signer

Path: `.github/actions/image-signer`

Signs an image with Cosign using keyless (OIDC) signing, optionally attests an SBOM, verifies the signature against the exact signing identity and GitHub claims, and uploads the evidence.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `image-ref` | yes | | Immutable `repo@sha256:...` reference to sign. |
| `registry` | no | `ghcr.io` | Registry hostname. |
| `image-name` | no | `''` | Registry-relative name. Empty uses the caller repository. |
| `signing-identity` | yes | | Exact identity expected in the certificate. |
| `source-revision` | no | `github.sha` | Commit expected in the certificate. |
| `source-ref` | no | `refs/heads/main` | Ref expected in the certificate. |
| `enable-attestation` | no | `true` | Attach an SBOM attestation. |
| `sbom-path` | no | `''` | SBOM file to attest. |
| `attestation-type` | no | `cyclonedx` | `cyclonedx` or `spdxjson`. |

## Outputs

None. Evidence is uploaded as `image-signing-evidence`.

## Usage

```yaml
- uses: ./.catalog/.github/actions/image-signer
  with:
    image-ref: ${{ steps.push.outputs.image }}
    signing-identity: https://github.com/mehdihadeli/gha-workflows/.github/workflows/dotnet-ci.yml@<catalog-commit>
    sbom-path: artifacts/security/sbom.cyclonedx.json
```

## Notes

- Needs `id-token: write` on the job for keyless signing.
- Cosign is installed by cosign-installer v4.1.4 (bundled cosign v3.1.5).
- Sign only the digest reference, never a tag.
