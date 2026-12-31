import { useState } from 'react'
import { Link, Navigate, useParams } from 'react-router'
import { request } from '../api'
import ExplainError from './ExplainError'

type TestCase = { name: string; passed: boolean; error: string | null }
type Report = { passed: boolean; results: TestCase[]; log: string }

export default function Tests() {
  const { projectId } = useParams()
  const [report, setReport] = useState<Report>()
  const [running, setRunning] = useState(false)
  const [error, setError] = useState('')

  if (!localStorage.getItem('token')) return <Navigate to="/login" replace />

  async function run() {
    setRunning(true)
    setError('')
    setReport(undefined)

    try {
      setReport(await request<Report>(`/projects/${projectId}/tests`, 'POST'))
    } catch (err) {
      setError((err as Error).message)
    } finally {
      setRunning(false)
    }
  }

  const passed = report?.results.filter((r) => r.passed).length ?? 0

  return (
    <>
      <header className="topbar">
        <div className="logo">AppCraft Studio</div>
        <Link to={`/projects/${projectId}/design`}>← Data designer</Link>
      </header>

      <main className="container">
        <h1>Test your app</h1>

        <button onClick={run} disabled={running}>
          {running ? 'Running tests, please wait…' : 'Run tests'}
        </button>

        {error && (
          <>
            <p className="error">{error}</p>
            <ExplainError key={error} errorText={error} />
          </>
        )}

        {report && (
          <>
            <p className={report.passed ? 'success' : 'error'}>
              {report.results.length === 0
                ? 'The app did not build.'
                : `${passed} of ${report.results.length} tests passed`}
            </p>

            {report.results.map((r) => (
              <article className="project" key={r.name}>
                <span className="badge">{r.passed ? '✓ Passed' : '✗ Failed'}</span>
                <p>{r.name}</p>
                {r.error && (
                  <>
                    <p className="error">{r.error}</p>
                    <ExplainError errorText={`${r.name}: ${r.error}`} />
                  </>
                )}
              </article>
            ))}

            {!report.passed && (
              <>
                <ExplainError errorText={report.log} />
                <pre className="code-block">{report.log}</pre>
              </>
            )}
          </>
        )}
      </main>
    </>
  )
}