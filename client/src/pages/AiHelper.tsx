import { useState } from 'react'
import type { SyntheticEvent } from 'react'
import { request } from '../api'

type SuggestedField = { name: string; type: string; required: boolean }
type SuggestedTable = { name: string; fields: SuggestedField[] }
type Suggestion = { tables: SuggestedTable[]; pages: string[] }

type Props = {
  projectId: string
  tables: { name: string }[]
  onAdded: () => void
}

export default function AiHelper({ projectId, tables, onAdded }: Props) {
  const [idea, setIdea] = useState('')
  const [suggestion, setSuggestion] = useState<Suggestion | null>(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')

  async function ask(event: SyntheticEvent) {
    event.preventDefault()
    setError('')
    setBusy(true)

    try {
      setSuggestion(await request<Suggestion>('/ai/suggest', 'POST', { idea }))
    } catch (err) {
      setError((err as Error).message)
    } finally {
      setBusy(false)
    }
  }

  async function add(table: SuggestedTable) {
    setError('')
    setBusy(true)

    try {
      const created = await request<{ id: string }>(
        `/projects/${projectId}/tables`,
        'POST',
        { name: table.name },
      )

      for (const field of table.fields) {
        await request(`/tables/${created.id}/fields`, 'POST', {
          name: field.name,
          type: field.type,
          isRequired: field.required,
          isUnique: false,
          maxLength: null,
        })
      }
    } catch (err) {
      setError(`${table.name}: ${(err as Error).message}`)
    } finally {
      setBusy(false)
      onAdded()
    }
  }

  const exists = (name: string) =>
    tables.some((t) => t.name.toLowerCase() === name.toLowerCase())

  return (
    <>
      <form className="new-project" onSubmit={ask}>
        <h1>AI helper</h1>
        <input
          placeholder="Your idea, like: a library app for books and members"
          aria-label="App idea"
          value={idea}
          onChange={(e) => setIdea(e.target.value)}
          minLength={5}
          maxLength={500}
          required
        />
        <button disabled={busy}>{busy ? 'Please wait...' : 'Suggest tables'}</button>
      </form>

      {error && <p className="error">{error}</p>}

      {suggestion && (
        <>
          <div className="grid">
            {suggestion.tables.map((table) => (
              <article className="project" key={table.name}>
                <h2>{table.name}</h2>
                {table.fields.map((field) => (
                  <small key={field.name}>
                    {field.name} · {field.type}
                    {field.required && ' · Required'}
                  </small>
                ))}
                <button
                  className="soft"
                  disabled={busy || exists(table.name)}
                  onClick={() => add(table)}
                >
                  {exists(table.name) ? 'In your design' : 'Add to my design'}
                </button>
              </article>
            ))}
          </div>

          <p>Suggested pages: {suggestion.pages.join(', ')}</p>
        </>
      )}
    </>
  )
}