import { useId, type ComponentProps } from 'react'

// an input with its label and error message, linked so that screen readers read them together; the other properties are those of the input
export function TextField({ error, label, ...inputProps }: ComponentProps<'input'> & { error?: string; label: string }) {
  const id = useId()
  const errorId = `${id}-error`
  return (
    <div className="field">
      <label htmlFor={id}>{label}</label>
      <input {...inputProps} id={id} aria-describedby={error && errorId} aria-invalid={!!error} />
      {error && <p id={errorId} role="alert" className="error">{error}</p>}
    </div>
  )
}
