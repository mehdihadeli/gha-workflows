# http-smoke

Path: `.github/actions/http-smoke`

Checks that a deployed service is alive and serves a JSON API response.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `url` | yes | | Application base URL. |
| `health-path` | no | `/health` | Must return HTTP 200. |
| `api-path` | no | `/weatherforecast` | Must return HTTP 200 with a JSON body. |
| `json-kind` | no | `array` | Expected top-level JSON type: `array` or `object`. |

## Outputs

None.

## Pass criteria

- Health path returns 200.
- API path returns 200 with `application/json`.
- Body is non-empty and matches `json-kind`.

## Usage

```yaml
- uses: ./.catalog/.github/actions/http-smoke
  with:
    url: https://simple-api.example.internal
    json-kind: array
```

## Notes

- Use the health path that matches the service's probe.
- Used by [dotnet-cd](../workflows/dotnet-cd.md) when `validate-deployment` is true.
