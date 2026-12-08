// requests go to the bff (same address as this page), which forwards them to the api with the user's access token

export interface CurrentUser {
  id: string
  permissions: string[]
  username: string
}

export interface Country {
  alpha2: string
  alpha3: string
  id: string
  isoId: number
  name: string
}

export interface ListResult<T> {
  items: T[]
  startIndex: number
  totalCount?: number // only when requested with includeTotalCount
}

// the api's error responses (problem details)
interface Problem {
  detail?: string
  errors?: Record<string, string[]>
  title?: string
  type?: string
}

export class ApiError extends Error {
  readonly status: number // 0 when there was no response
  readonly type?: string

  constructor(status: number, problem: Problem) {
    const validationErrors = Object.values(problem.errors ?? {}).flat().join(' ')
    super(validationErrors || problem.detail || problem.title || `The request failed (${status})`)
    this.status = status
    this.type = problem.type
  }
}

export const problemTypes = {
  userNotRegistered: 'urn:problem-type:user-not-registered',
}

export function getApi<T>(path: string, signal?: AbortSignal): Promise<T> {
  return send<T>(path, { signal })
}

export function postApi<T>(path: string, body: unknown): Promise<T> {
  return send<T>(path, { body: JSON.stringify(body), headers: { 'Content-Type': 'application/json' }, method: 'POST' })
}

// the result is undefined when the response has no content (204), so use void as the type then, e.g. postApi<void>
// throws an ApiError, or an AbortError when cancelled with the signal
async function send<T>(path: string, init: RequestInit): Promise<T> {
  let response: Response
  try {
    response = await fetch(`/api${path}`, init)
  } catch (error) {
    if (init.signal?.aborted) throw error
    throw new ApiError(0, { title: 'The server could not be reached' })
  }
  if (!response.ok) throw new ApiError(response.status, await response.json().catch(() => ({})))
  if (response.status === 204) return undefined as T
  return response.json()
}
