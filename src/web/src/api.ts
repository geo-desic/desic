// requests go to the bff (same address as this page), which forwards them to the api with the user's access token
import type { components, paths } from './api-types' // generated, see the readme

export type CountryList = components['schemas']['ListIso3166CountriesResult']
export type CountryOrderingProperty = components['schemas']['Iso3166CountriesOrderingProperty']
export type CurrentUser = components['schemas']['CurrentUser']
export type UserOrderingProperty = components['schemas']['UsersOrderingProperty']
type Problem = components['schemas']['ValidationProblemDetails'] // the other errors have the same properties, except for errors

type PathsWith<Method extends string> = { [P in keyof paths]: paths[P] extends Record<Method, object> ? P : never }[keyof paths]
type GetParameters<P extends keyof paths> = paths[P] extends { get: { parameters: infer T } } ? Pick<T, Extract<keyof T, 'path' | 'query'>> : never
type GetResult<P extends keyof paths> = paths[P] extends { get: { responses: { 200: { content: { 'application/json': infer T } } } } } ? T : never
type PostBody<P extends keyof paths> = paths[P] extends { post: { requestBody: { content: { 'application/json': infer T } } } } ? T : never
type PostResult<P extends keyof paths> = paths[P] extends { post: { responses: { 201: { content: { 'application/json': infer T } } } } } ? T : never

type QueryValue = boolean | number | string | undefined

// created by getUrl, remembers the type of the response; the property only exists for the compiler
export type ApiUrl<T> = string & { readonly result: T }

export class ApiError extends Error {
  readonly errors: Record<string, string[]> // validation errors by property of the body, e.g. Username
  readonly status: number // 0 when there was no response
  readonly type?: string

  constructor(status: number, problem: Problem) {
    const errors = problem.errors ?? {}
    super(Object.values(errors).flat().join(' ') || problem.detail || problem.title || `The request failed (${status})`)
    this.errors = errors
    this.status = status
    this.type = problem.type ?? undefined
  }
}

export const problemTypes = {
  userNotRegistered: 'urn:problem-type:user-not-registered',
}

// e.g. getUrl('/v1/users/{id}', { path: { id } }); the parameters can only be omitted if none are required
export function getUrl<P extends PathsWith<'get'>>(
  path: P,
  ...[parameters]: Partial<GetParameters<P>> extends GetParameters<P> ? [GetParameters<P>?] : [GetParameters<P>]
): ApiUrl<GetResult<P>> {
  const values = (parameters ?? {}) as { path?: Record<string, string>; query?: Record<string, QueryValue | QueryValue[]> }
  const query = new URLSearchParams()
  for (const [name, value] of Object.entries(values.query ?? {})) {
    for (const item of [value].flat()) {
      if (item !== undefined) query.append(name, String(item))
    }
  }
  const url = path.replace(/\{(\w+)\}/g, (_, name: string) => encodeURIComponent(values.path![name]))
  return (query.size > 0 ? `${url}?${query}` : url) as ApiUrl<GetResult<P>>
}

export function getApi<T>(url: ApiUrl<T>, signal?: AbortSignal): Promise<T> {
  return send<T>(url, { signal })
}

export function postApi<P extends PathsWith<'post'>>(path: P, body: PostBody<P>): Promise<PostResult<P>> {
  return send(path, {
    body: JSON.stringify(body),
    headers: { 'Content-Type': 'application/json', Prefer: 'return=representation' }, // some responses are empty without prefer
    method: 'POST',
  })
}

// the result is undefined when the response has no content (204)
// throws an ApiError, or an AbortError when cancelled with the signal
async function send<T>(url: string, init: RequestInit): Promise<T> {
  let response: Response
  try {
    response = await fetch(`/api${url}`, init)
  } catch (error) {
    if (init.signal?.aborted) throw error
    throw new ApiError(0, { title: 'The server could not be reached' })
  }
  if (!response.ok) throw new ApiError(response.status, (await response.json().catch(() => ({}))) as Problem)
  if (response.status === 204) return undefined as T
  return (await response.json()) as T
}
