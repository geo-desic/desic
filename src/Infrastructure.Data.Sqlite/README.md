# Sqlite Infrastructure Project

## Text comparison

Sqlite compares text differently than SQL Server does with its default settings, which also affects the filters and ordering of the api:

- Filters are case-sensitive: `NameContains=united` finds no countries, `NameContains=United` does.
- Letters with accents are sorted after Z: `Åland Islands` is the last country instead of one of the first.

## dotnet format validation

An .editorconfig file in the Migrations folder containing the following should prevent the auto-generated code from being flagged by `dotnet format` as needing formatting changes.

```ini
[*]
generated_code = true
```
