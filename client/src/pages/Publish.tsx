import { useState } from 'react'
import { Link, Navigate, useParams } from 'react-router'
import { HttpTransportType, HubConnectionBuilder } from '@microsoft/signalr'
import ExplainError from './ExplainError'

export default function Publish() {
  const { projectId } = useParams()
  const [log, setLog] = useState<string[]>([])
  const [running, setRunning] = useState(false)
  const [error, setError] = useState('')

  if (!localStorage.getItem('token')) return <Navigate to="/login" replace />

  function addLine(line: string) {
    setLog((all) => [...all, line])
  }

  async function publish(force: boolean) {
    setRunning(true)
    setLog(['Connecting...'])
    setError('')

    const connection = new HubConnectionBuilder()
      .withUrl('/api/hubs/publish', {
        accessTokenFactory: () => localStorage.getItem('token') ?? '',
        transport: HttpTransportType.ServerSentEvents | HttpTransportType.LongPolling,
      })
      .build()

    connection.on('log', addLine)

    try {
      await connection.start()
      addLine('Connected.')
      await connection.invoke('Publish', projectId, force)
    } catch (err) {
      setError((err as Error).message)
    } finally {
      await connection.stop()
      setRunning(false)
    }
  }

  function publishAnyway() {
    if (window.confirm('Some old user actions will fail. Publish anyway?')) publish(true)
  }

  const published = log.some((line) => line.startsWith('Published version'))
  const failed = !running && log.length > 0 && !published
  const blocked = !running && log.includes('Publish blocked because Rebuild Rehearsal found problems.')

  return (
    <>
      <header className="topbar">
        <div className="logo">AppCraft Studio</div>
        <Link to={`/projects/${projectId}/design`}>← Data designer</Link>
      </header>

      <main className="container">
        <h1>Publish your app</h1>

        <button onClick={() => publish(false)} disabled={running}>
          {running ? 'Publishing…' : 'Publish'}
        </button>

        {error && <p className="error">{error}</p>}
        {log.length > 0 && <pre className="code-block">{log.join('\n')}</pre>}

        {blocked && <button onClick={publishAnyway}>Publish anyway</button>}

        {failed && <ExplainError errorText={[...log, error].join('\n')} />}

        {published && (
          <a href={`/app/${projectId}`} target="_blank" rel="noreferrer">
            Open your app →
          </a>
        )}
      </main>
    </>
  )
}