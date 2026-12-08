# dotnet-setup

Path: `.github/actions/dotnet-setup`

Installs the .NET SDK and restores NuGet packages using locked dependency resolution.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `project` | yes | | Solution or project to restore. |
| `dotnet-version` | no | `10.0.x` | SDK version to install. |

## Outputs

None.

## Command

`actions/setup-dotnet`, then:

```
dotnet restore --locked-mode
```

## Usage

```yaml
- uses: ./.catalog/.github/actions/dotnet-setup
  with:
    project: src/MyApp.sln
    dotnet-version: 10.0.x
```

## Notes

- `--locked-mode` fails if `packages.lock.json` is missing or out of date. Commit lock files.
- Run this before every build, test, and quality action in the job.
