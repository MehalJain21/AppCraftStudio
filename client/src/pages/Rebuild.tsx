import { useEffect, useState } from 'react'
import { Link, Navigate, useParams } from 'react-router'
import { request } from '../api'

type Version = { number: number; createdAt: string; changes: string[] }
type History = { unpublished: string[]; versions: Version[] }

export default function Rebuild() {
  const { projectId } = useParams()
  const token = localStorage.getItem('token')
  const [history, setHistory] = useState<History>()
  const [reload, setReload] = useState(0)
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')

  useEffect(() => {
    if (!token) return
    request<History>(`/projects/${projectId}/versions`)
      .then(setHistory)
      .catch((err: Error) => setError(err.message))
  }, [token, projectId, reload])

  if (!token) return <Navigate to="/login" replace />

  async function restore(number: number) {
    if (!window.confirm(`Make version ${number} live again?`)) return
    setError('')

    try {
      const data = await request<{ number: number }>(
        `/projects/${projectId}/versions/${number}/restore`,
        'POST',
      )
      setMessage(`Version ${number} is live again as version ${data.number}.`)
      setReload((r) => r + 1)
    } catch (err) {
      setError((err as Error).message)
    }
  }

  return (
    <>
      <header className="topbar">
        <div className="logo">AppCraft Studio</div>
        <Link to={`/projects/${projectId}/design`}>← Data designer</Link>
      </header>

      <main className="container">
        <h1>Rebuild your app</h1>

        {error && <p className="error">{error}</p>}
        {message && <p className="success">{message}</p>}

        <section className="project">
          <h2>Changes not published yet</h2>
          {history?.versions.length === 0 && <p>Publish your app once first.</p>}
          {history && history.versions.length > 0 && history.unpublished.length === 0 && (
            <p>No changes.</p>
          )}
          {history?.unpublished.map((c) => <p key={c}>• {c}</p>)}

          <div className="actions">
            <Link to={`/projects/${projectId}/rehearsal`}>1. Rehearse →</Link>
            <Link to={`/projects/${projectId}/publish`}>2. Publish →</Link>
          </div>
        </section>

        <h1>Version history</h1>

        {history?.versions.map((v, i) => (
          <article className="project" key={v.number}>
            <span className="badge">
              Version {v.number}{i === 0 && ' · Live'}
            </span>
            <small>{new Date(v.createdAt).toLocaleString()}</small>
            {v.changes.length === 0 && <p>No changes.</p>}
            {v.changes.map((c) => <p key={c}>• {c}</p>)}
            {i > 0 && (
              <button className="soft" onClick={() => restore(v.number)}>
                Go back to this version
              </button>
            )}
          </article>
        ))}
      </main>
    </>
  )
}