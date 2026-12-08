import type { ApiError } from '../api'

export function ErrorMessage({ error, onRetry }: { error: ApiError; onRetry?: () => void }) {
  if (error.status === 401) {
    return (
      <p role="alert">
        Your session has ended. <a href="/bff/login">Sign in again</a>
      </p>
    )
  }
  return (
    <p role="alert" className="error">
      {error.message} {onRetry && <button onClick={onRetry}>Try again</button>}
    </p>
  )
}
