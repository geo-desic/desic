import { useState } from 'react'
import { getUrl, type CountryOrderingProperty } from '../api'
import { useApi } from '../useApi'
import { ErrorMessage } from './ErrorMessage'

const pageSize = 10

const columns: { label: string; property: CountryOrderingProperty }[] = [
  { label: 'Name', property: 'Name' },
  { label: 'Alpha-2', property: 'Alpha2' },
  { label: 'Alpha-3', property: 'Alpha3' },
  { label: 'Number', property: 'IsoId' },
]

export function Countries() {
  const [order, setOrder] = useState({ ascending: true, property: columns[0].property })
  const [startIndex, setStartIndex] = useState(0)
  const { data, error, reload } = useApi(
    getUrl('/v1/iso3166-countries', {
      query: { Asc: [order.ascending], Count: pageSize, IncludeTotalCount: true, OrderBy: [order.property], StartIndex: startIndex },
    }),
  )

  // the api sorts all countries, not only the ones on this page, so start again at the first page
  function sortBy(property: CountryOrderingProperty) {
    setOrder({ ascending: property !== order.property || !order.ascending, property })
    setStartIndex(0)
  }

  if (!data && !error) return <p>Loading...</p>

  const totalCount = data?.totalCount ?? 0 // unknown after an error, which disables the next button
  return (
    <>
      {error && <ErrorMessage error={error} onRetry={reload} />}
      {data && (
        <table>
          <thead>
            <tr>
              {columns.map(({ label, property }) => {
                const direction = order.ascending ? 'ascending' : 'descending'
                return (
                  <th key={property} aria-sort={property === order.property ? direction : undefined}>
                    <button className="sort" onClick={() => sortBy(property)}>{label}</button>
                  </th>
                )
              })}
            </tr>
          </thead>
          <tbody>
            {data.items.map((country) => (
              <tr key={country.id}>
                <td>{country.name}</td>
                <td>{country.alpha2.toUpperCase()}</td>
                <td>{country.alpha3.toUpperCase()}</td>
                <td>{String(country.isoId).padStart(3, '0')}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
      <nav aria-label="Pages">
        <button disabled={startIndex === 0} onClick={() => setStartIndex(startIndex - pageSize)}>Previous</button>
        {data && <span>{data.startIndex + 1}-{data.startIndex + data.items.length} of {totalCount}</span>}
        <button disabled={startIndex + pageSize >= totalCount} onClick={() => setStartIndex(startIndex + pageSize)}>Next</button>
      </nav>
    </>
  )
}
