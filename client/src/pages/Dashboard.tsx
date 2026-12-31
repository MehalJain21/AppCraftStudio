import { useEffect, useState } from 'react'
import { Link, Navigate, useParams } from 'react-router'
import { request } from '../api'
import ExplainError from './ExplainError'

type Data = {
  days: { day: string; actions: number }[]
  tables: { tableName: string; actions: number }[]
  recent: { text: string; createdAt: string }[]
  errors: { message: string; createdAt: string }[]
}

export default function Dashboard() {
  const { projectId } = useParams()
  const [data, setData] = useState<Data>()
  const [error, setError] = useState('')
  const token = localStorage.getItem('token')

  useEffect(() => {
    if (!token) return
    request<Data>(`/projects/${projectId}/dashboard`)
      .then(setData)
      .catch((err: Error) => setError(err.message))
  }, [token, projectId])

  if (!token) return <Navigate to="/login" replace />

  const max = Math.max(1, ...(data?.days.map((d) => d.actions) ?? []))

  return (
    <>
      <header className="topbar">
        <div className="logo">AppCraft Studio</div>
        <Link to={`/projects/${projectId}/design`}>← Data designer</Link>
      </header>

      <main className="container">
        <h1>Dashboard</h1>
        {error && <p className="error">{error}</p>}

        {data && (
          <>
            <h2>Last 7 days</h2>
            {data.days.length === 0 && <p>No actions yet.</p>}
            {data.days.map((d) => (
              <div key={d.day}>
                <small>{d.day} · {d.actions}</small>
                <div
                  style={{
                    width: `${(d.actions / max) * 100}%`,
                    height: 16,
                    borderRadius: 8,
                    background: '#c8243c',
                  }}
                />
              </div>
            ))}

            <h2>Forms used</h2>
            <div className="grid">
              {data.tables.map((t) => (
                <article className="project" key={t.tableName}>
                  <h2>{t.tableName}</h2>
                  <span className="badge">{t.actions} actions</span>
                </article>
              ))}
            </div>
            
<h2>Errors</h2>
{data.errors.length === 0 && <p>No errors. 🎉</p>}
{data.errors.map((item, i) => (
  <article className="project" key={i}>
    <small>{new Date(item.createdAt).toLocaleString()}</small>
    <p className="error">{item.message}</p>
    <ExplainError key={item.createdAt} errorText={item.message} />
  </article>
))}

            <h2>Recent activity</h2>
            {data.recent.map((item, i) => (
              <p key={i}>
                {item.text} · {new Date(item.createdAt).toLocaleString()}
              </p>
            ))}
          </>
        )}
      </main>
    </>
  )
}