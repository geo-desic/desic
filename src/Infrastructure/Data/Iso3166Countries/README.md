# ISO 3166 countries

[iso-3166-countries.csv](iso-3166-countries.csv) is embedded in the Infrastructure assembly and used to seed the `Iso3166Countries` table.

## Source

[stefangabos/world_countries](https://github.com/stefangabos/world_countries) — `data/countries/en/world.csv` (all 249 ISO 3166 entries; note that `countries.csv` in the same folder contains only UN member states).

- Originally taken from commit [`b5e7098`](https://github.com/stefangabos/world_countries/blob/b5e709843d7a26eda25ece4e4cb8192dcb31b3d3/data/countries/en/world.csv) (2026-02-10)
- Last verified identical to upstream commit [`7edbb1e`](https://github.com/stefangabos/world_countries/blob/7edbb1e30ddc9b616ee07f76a3cad3af2416b618/data/countries/en/world.csv) (2026-12-05)

## Updating

1. Download the latest `data/countries/en/world.csv` from the source repository.
2. Replace `iso-3166-countries.csv` with it, keeping the `id,alpha2,alpha3,name` header and UTF-8 encoding.
3. Update the "Last verified" line above with the upstream commit and date.
4. Run the tests: the integration and functional tests rely on specific seeded countries.
