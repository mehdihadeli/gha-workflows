# zap-baseline

Path: `.github/actions/zap-baseline`

Runs an OWASP ZAP passive baseline scan (`zap-baseline.py -m 1 -T 5`, ZAP 2.17.0) against a deployed URL. Passive only: it does not send attack payloads.

## Inputs

| Input | Required | Default | Description |
| --- | --- | --- | --- |
| `url` | yes | | Target URL. Use only systems you are authorized to test. |

## Outputs

None. Reports are written to `artifacts/runtime/zap` as `report.json` and `report.html`.

## Usage

```yaml
- uses: ./.catalog/.github/actions/zap-baseline
  with:
    url: https://simple-api.example.internal
```

## Notes

- The passive scan sends no attack payloads, but still run it only against authorized targets.
- Enable in [dotnet-cd](../workflows/dotnet-cd.md) with `enable-zap: true`.
- Requires Docker on the runner.
