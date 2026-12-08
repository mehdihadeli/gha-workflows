# dotnet-publish

Path: `.github/actions/dotnet-publish`

Publishes the application project into `artifacts/publish`. The output is used as the input for application-scope SCA and SBOM generation.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `project` | yes | | Application csproj, not the solution. |

## Outputs

None. Output is written to `artifacts/publish`.

## Command

```
dotnet publish --configuration Release --no-restore --output artifacts/publish /p:UseAppHost=false
```

## Usage

```yaml
- uses: ./.catalog/.github/actions/dotnet-publish
  with:
    project: src/MyApp.Api/MyApp.Api.csproj
```

## Notes

- Apphost is disabled, so the output is framework-dependent and runs on the container base image.
- Run [dotnet-setup](dotnet-setup.md) first.
