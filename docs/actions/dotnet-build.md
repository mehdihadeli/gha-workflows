# dotnet-build

Path: `.github/actions/dotnet-build`

Builds the project in Release configuration with warnings treated as errors and code-style enforcement during build.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `project` | yes | | Solution or project to build. |

## Outputs

None.

## Command

```
dotnet build --configuration Release --no-restore -warnaserror -p:EnforceCodeStyleInBuild=true
```

## Usage

```yaml
- uses: ./.catalog/.github/actions/dotnet-build
  with:
    project: src/MyApp.sln
```

## Notes

- Run [dotnet-setup](dotnet-setup.md) first. The build uses `--no-restore`.
- Warnings fail the build by design.
