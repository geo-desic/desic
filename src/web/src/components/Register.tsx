import { useState, type SubmitEvent } from 'react'
import { ApiError, postApi } from '../api'
import { ErrorMessage } from './ErrorMessage'

// shown to someone who signed in for the first time
export function Register({ onRegistered }: { onRegistered: () => void }) {
  const [username, setUsername] = useState('')
  const [error, setError] = useState<ApiError>()
  const [saving, setSaving] = useState(false)

  async function register(event: SubmitEvent) {
    event.preventDefault()
    setSaving(true)
    setError(undefined)
    try {
      await postApi('/v1/me', { username })
      onRegistered()
    } catch (error) {
      if (!(error instanceof ApiError)) throw error
      setError(error)
      setSaving(false)
    }
  }

  return (
    <section>
      <h1>Register</h1>
      <p>Choose a username to finish creating your account.</p>
      <form onSubmit={register}>
        <label>
          Username <input value={username} onChange={(event) => setUsername(event.target.value)} autoComplete="username" autoFocus required />
        </label>
        <button disabled={saving}>Register</button>
      </form>
      {error && <ErrorMessage error={error} />}
    </section>
  )
}
