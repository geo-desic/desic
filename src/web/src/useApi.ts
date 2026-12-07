import { useEffect, useState } from 'react'
import { ApiError, getApi } from './api'

interface Result<T> {
  data?: T
  error?: ApiError
}

// loads the data when the component is shown and whenever the path changes; the previous data is kept until the new data arrives
export function useApi<T>(path: string): Result<T> & { reload: () => void } {
  const [result, setResult] = useState<Result<T>>({})
  const [loadCount, setLoadCount] = useState(0)

  useEffect(() => {
    const controller = new AbortController() // ignores the response if something else was requested in the meantime
    getApi<T>(path, controller.signal).then(
      (data) => setResult({ data }),
      (error) => {
        if (!controller.signal.aborted) setResult({ error: error instanceof ApiError ? error : new ApiError(0, { title: String(error) }) })
      },
    )
    return () => controller.abort()
  }, [path, loadCount])

  return { ...result, reload: () => setLoadCount((count) => count + 1) }
}
