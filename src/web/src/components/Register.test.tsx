import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { http, HttpResponse } from 'msw'
import { describe, expect, it, vi } from 'vitest'
import { server } from '../test/server'
import { Register } from './Register'

describe('Register', () => {
  it('shows why the username was rejected, and allows another try', async () => {
    const user = userEvent.setup()
    const onRegistered = vi.fn()
    server.use(
      http.post('/api/v1/me', () => HttpResponse.json({ detail: 'The username is taken' }, { status: 409 }), { once: true }),
      http.post('/api/v1/me', () => HttpResponse.json({}, { status: 201 })),
    )
    render(<Register onRegistered={onRegistered} />)

    await user.type(screen.getByLabelText('Username'), 'taken')
    await user.click(screen.getByRole('button', { name: 'Register' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('The username is taken')
    expect(screen.getByLabelText('Username')).toHaveValue('taken')
    expect(onRegistered).not.toHaveBeenCalled()

    await user.click(screen.getByRole('button', { name: 'Register' }))

    await vi.waitFor(() => expect(onRegistered).toHaveBeenCalledOnce())
    expect(screen.queryByRole('alert')).not.toBeInTheDocument()
  })

  it('can only be submitted once at a time', async () => {
    const user = userEvent.setup()
    let sendResponse = () => {}
    const waiting = new Promise<void>((resolve) => (sendResponse = resolve))
    const onRegistered = vi.fn()
    server.use(
      http.post('/api/v1/me', async () => {
        await waiting
        return HttpResponse.json({}, { status: 201 })
      }),
    )
    render(<Register onRegistered={onRegistered} />)

    await user.type(screen.getByLabelText('Username'), 'grace.hopper')
    await user.click(screen.getByRole('button', { name: 'Register' }))

    expect(screen.getByRole('button', { name: 'Register' })).toBeDisabled()
    sendResponse()
    await vi.waitFor(() => expect(onRegistered).toHaveBeenCalledOnce())
  })
})
