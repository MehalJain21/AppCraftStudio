import { useState } from 'react'
import { Link, Navigate, useParams } from 'react-router'
import { request } from '../api'

type Problem = { table: string; message: string; fix: string; actions: number }
type Report = { total: number; failed: number; problems: Problem[] }

export default function Rehearsal() {
  const { projectId } = useParams()
  const [report, setReport] = useState<Report>()
  const [error, setError] = useState('')

  if (!localStorage.getItem('token')) return <Navigate to="/login" replace />

  async function run() {
    setError('')
    setReport(undefined)

    try {
      setReport(await request<Report>(`/projects/${projectId}/rehearsal`))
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
        <h1>Rebuild Rehearsal</h1>
        <p>See what will break for your users before you publish.</p>

        <button onClick={run}>Start rehearsal</button>

        {error && <p className="error">{error}</p>}

        {report && (
          <>
            <p className={report.failed ? 'error' : 'success'}>
              {report.total === 0
                ? 'No user actions yet. Use your published app first.'
                : `${report.total - report.failed} of ${report.total} actions will work`}
            </p>

            {report.problems.map((p) => (
              <article className="project" key={p.table + p.message}>
                <span className="badge">{p.table} · {p.actions} actions fail</span>
                <p><b>Why:</b> {p.message}</p>
                <p><b>Fix:</b> {p.fix}</p>
              </article>
            ))}
          </>
        )}
      </main>
    </>
  )
}