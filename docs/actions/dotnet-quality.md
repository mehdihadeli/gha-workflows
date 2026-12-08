# dotnet-quality

Path: `.github/actions/dotnet-quality`

Runs non-mutating code quality checks: style verification, CSharpier check, analyzer warnings, and a warnings-as-errors build. It does not edit source files.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `project` | yes | | Solution or project to check. |
| `configuration` | no | `Release` | Build configuration. |
| `csharpier-directory` | no | `''` | Directory passed to the CSharpier check. |

## Outputs

None.

## Checks

1. `dotnet format style --verify-no-changes`
2. CSharpier check
3. `dotnet format analyzers --severity warn`
4. Warnings-as-errors build

## Usage

```yaml
- uses: ./.catalog/.github/actions/dotnet-quality
  with:
    project: src/MyApp.sln
```

## Notes

- Any formatting drift fails the job. Fix locally with the formatter, then commit.
- Run [dotnet-setup](dotnet-setup.md) first.
- The CSharpier tool installs the latest stable release and is not pinned.
