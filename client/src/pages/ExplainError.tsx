import { useState } from 'react'
import { request } from '../api'

export default function ExplainError({ errorText }: { errorText: string }) {
  const [answer, setAnswer] = useState('')
  const [busy, setBusy] = useState(false)

  async function explain() {
    setBusy(true)

    try {
      const data = await request<{ explanation: string }>('/ai/explain', 'POST', { errorText })
      setAnswer(data.explanation)
    } catch (err) {
      setAnswer((err as Error).message)
    } finally {
      setBusy(false)
    }
  }

  return (
    <>
      <button type="button" className="soft" onClick={explain} disabled={busy}>
        {busy ? 'Thinking...' : 'Explain with AI'}
      </button>
      {answer && <p>{answer}</p>}
    </>
  )
}