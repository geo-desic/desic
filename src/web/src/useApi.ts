import { useEffect, useState } from 'react'
import { ApiError, getApi, type ApiUrl } from './api'

interface Result<T> {
  data?: T
  error?: ApiError
}

// loads the data when the component is shown and whenever the url changes; the previous data is kept until the new data arrives
export function useApi<T>(url: ApiUrl<T>): Result<T> & { reload: () => void } {
  const [result, setResult] = useState<Result<T>>({})
  const [loadCount, setLoadCount] = useState(0)

  useEffect(() => {
    const controller = new AbortController() // ignores the response if something else was requested in the meantime
    getApi(url, controller.signal).then(
      (data) => setResult({ data }),
      (error) => {
        if (!controller.signal.aborted) setResult({ error: error instanceof ApiError ? error : new ApiError(0, { title: String(error) }) })
      },
    )
    return () => controller.abort()
  }, [url, loadCount])

  return { ...result, reload: () => setLoadCount((count) => count + 1) }
}
