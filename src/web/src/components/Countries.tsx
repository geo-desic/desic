import { useState } from 'react'
import { getUrl } from '../api'
import { useApi } from '../useApi'
import { ErrorMessage } from './ErrorMessage'

const pageSize = 10

export function Countries() {
  const [startIndex, setStartIndex] = useState(0)
  const { data, error, reload } = useApi(
    getUrl('/v1/iso3166-countries', { query: { Count: pageSize, IncludeTotalCount: true, OrderBy: ['Name'], StartIndex: startIndex } }),
  )

  if (!data && !error) return <p>Loading...</p>

  const totalCount = data?.totalCount ?? 0 // unknown after an error, which disables the next button
  return (
    <>
      {error && <ErrorMessage error={error} onRetry={reload} />}
      {data && (
        <table>
          <thead>
            <tr>
              <th>Name</th>
              <th>Alpha-2</th>
              <th>Alpha-3</th>
              <th>Number</th>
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
