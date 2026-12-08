import type { Country, CurrentUser, ListResult } from '../api'

export const userWithPermission: CurrentUser = { id: '1', permissions: ['countries.read'], username: 'ada.lovelace' }

// the part of a list of countries (named Country 1, Country 2, ...) that the request asks for
export function getCountries(request: Request, totalCount: number): ListResult<Country> {
  const query = new URL(request.url).searchParams
  const startIndex = Number(query.get('startIndex'))
  const count = Math.min(Number(query.get('count')), totalCount - startIndex)
  const items = Array.from({ length: count }, (_, index) => {
    const number = startIndex + index + 1
    return { alpha2: 'aa', alpha3: 'aaa', id: String(number), isoId: number, name: `Country ${number}` }
  })
  return { items, startIndex, totalCount }
}
