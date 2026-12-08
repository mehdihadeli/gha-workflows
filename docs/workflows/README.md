# Reusable workflows

| Workflow | Purpose |
| --- | --- |
| [dotnet-ci](dotnet-ci.md) | Quality, security gates, image build, scan, signing, and release publishing |
| [dotnet-cd](dotnet-cd.md) | GitOps or AKS deployment of a verified image, with optional validation and rollback |

Both are called with `uses: mehdihadeli/gha-workflows/.github/workflows/<name>.yml@<catalog-commit>`. Pin the same commit in `catalog-ref`. Repository-level setup is in the [pipelines guide](../pipelines.md).
