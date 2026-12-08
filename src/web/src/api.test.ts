import { http, HttpResponse } from 'msw'
import { describe, expect, it } from 'vitest'
import { getApi, postApi } from './api'
import { server } from './test/server'

describe('getApi', () => {
  it('returns the body of the response', async () => {
    server.use(http.get('/api/v1/things', () => HttpResponse.json({ id: '1' })))

    await expect(getApi('/v1/things')).resolves.toEqual({ id: '1' })
  })

  it.each([
    { name: 'validation errors', problem: { errors: { Code: ['Too long.'], Name: ['Required.', 'Too short.'] }, title: 'Invalid' }, message: 'Too long. Required. Too short.' },
    { name: 'the detail', problem: { detail: 'It is in use', title: 'Conflict' }, message: 'It is in use' },
    { name: 'the title', problem: { title: 'Conflict' }, message: 'Conflict' },
    { name: 'the status', problem: {}, message: 'The request failed (409)' },
  ])('uses $name as the error message', async ({ problem, message }) => {
    server.use(http.get('/api/v1/things', () => HttpResponse.json({ ...problem, type: 'urn:test' }, { status: 409 })))

    await expect(getApi('/v1/things')).rejects.toMatchObject({ message, status: 409, type: 'urn:test' })
  })

  it('handles error responses that are not json', async () => {
    server.use(http.get('/api/v1/things', () => HttpResponse.html('<h1>Bad gateway</h1>', { status: 502 })))

    await expect(getApi('/v1/things')).rejects.toMatchObject({ message: 'The request failed (502)', status: 502 })
  })

  it('has status 0 when there is no response', async () => {
    server.use(http.get('/api/v1/things', () => HttpResponse.error()))

    await expect(getApi('/v1/things')).rejects.toMatchObject({ message: 'The server could not be reached', status: 0 })
  })

  it('throws an AbortError when cancelled', async () => {
    server.use(http.get('/api/v1/things', () => HttpResponse.json({})))
    const controller = new AbortController()

    const response = getApi('/v1/things', controller.signal)
    controller.abort()

    await expect(response).rejects.toMatchObject({ name: 'AbortError' })
  })
})

describe('postApi', () => {
  it('sends the body as json', async () => {
    server.use(
      http.post('/api/v1/things', async ({ request }) =>
        HttpResponse.json({ body: await request.json(), contentType: request.headers.get('Content-Type') }, { status: 201 }),
      ),
    )

    await expect(postApi('/v1/things', { name: 'New' })).resolves.toEqual({ body: { name: 'New' }, contentType: 'application/json' })
  })

  it('returns nothing when the response has no content', async () => {
    server.use(http.post('/api/v1/things', () => new HttpResponse(null, { status: 204 })))

    await expect(postApi<void>('/v1/things', {})).resolves.toBeUndefined()
  })
})
