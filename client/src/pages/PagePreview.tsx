import { useEffect, useState } from 'react'
import type { SyntheticEvent } from 'react'
import { Link, Navigate, useParams } from 'react-router'
import { request } from '../api'

type Page = { id: string; name: string }
type Widget = { id: string; type: string; title: string; tableId: string }
type Field = {
  id: string
  name: string
  type: string
  isRequired: boolean
  maxLength: number | null
}
type Row = Record<string, string>
type Loaded = { id: string; widgets: Widget[]; fields: Record<string, Field[]> }
type Snapshot = {
  pages: (Page & { layout: Widget[] })[]
  tables: { id: string; name: string }[]
  design: { name: string; fields: Omit<Field, 'id'>[] }[]
}

// turn a published version into the same shape the preview uses
function fromSnapshot(snapshot: Snapshot, pageId?: string): Loaded | undefined {
  const page = snapshot.pages.find((p) => p.id === pageId)
  if (!page) return undefined

  const fields = Object.fromEntries(
    snapshot.tables.map((table) => {
      const design = snapshot.design.find(
        (d) => d.name.toLowerCase() === table.name.toLowerCase(),
      )
      return [table.id, (design?.fields ?? []).map((f) => ({ ...f, id: f.name }))]
    }),
  )

  return { id: page.id, widgets: page.layout, fields }
}

function PreviewForm({ fields, onAdd }: { fields: Field[]; onAdd: (row: Row) => Promise<boolean> }) {
  async function submit(event: SyntheticEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = event.currentTarget
    const data = new FormData(form)
    const row: Row = {}

    fields.forEach((f) => {
      row[f.name] =
        f.type === 'YesNo' ? (data.has(f.name) ? 'Yes' : 'No') : String(data.get(f.name) ?? '')
    })

    // clear the form only if saving worked
    if (await onAdd(row)) form.reset()
  }

  return (
    <form className="stack" onSubmit={submit}>
      {fields.map((f) => (
        <label key={f.id} className={f.type === 'YesNo' ? 'check' : ''}>
          {f.name}
          <input
            name={f.name}
            type={
              f.type === 'YesNo' ? 'checkbox'
              : f.type === 'Date' ? 'date'
              : f.type === 'Text' ? 'text'
              : 'number'
            }
            step={f.type === 'Decimal' ? 'any' : undefined}
            maxLength={f.maxLength ?? undefined}
            required={f.isRequired && f.type !== 'YesNo'}
          />
        </label>
      ))}
      <button>Save</button>
    </form>
  )
}
  

function sampleValue(field: Field, n: number) {
  if (field.type === 'Number') return String(n * 10)
  if (field.type === 'Decimal') return (n * 10.5).toFixed(2)
  if (field.type === 'YesNo') return n % 2 ? 'Yes' : 'No'
  if (field.type === 'Date') return `2026-12-0${n}`
  return `${field.name} ${n}`.slice(-(field.maxLength ?? 100))
}

function sampleRows(fields: Field[]): Row[] {
  return [1, 2, 3, 4, 5].map((n) =>
    Object.fromEntries(fields.map((f) => [f.name, sampleValue(f, n)])),
  )
}

export default function PagePreview({ published = false }: { published?: boolean }) {
  const { projectId } = useParams()
  const token = localStorage.getItem('token')

  const [draftPages, setDraftPages] = useState<Page[]>([])
  const [snapshot, setSnapshot] = useState<Snapshot>()
  const [selectedId, setSelectedId] = useState('')
  const [draft, setDraft] = useState<Loaded>()
  const [rows, setRows] = useState<Record<string, Row[]>>({})
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')

  const pages: Page[] = published ? (snapshot?.pages ?? []) : draftPages
  const pageId = selectedId || pages[0]?.id
  const loaded = published ? snapshot && fromSnapshot(snapshot, pageId) : draft

  useEffect(() => {
    if (published) {
      request<{ snapshot: Snapshot }>(`/published/${projectId}`)
        .then((data) => setSnapshot(data.snapshot))
        .catch((err: Error) => setError(err.message))
    } else if (token) {
      request<Page[]>(`/projects/${projectId}/pages`)
        .then(setDraftPages)
        .catch((err: Error) => setError(err.message))
    }
  }, [published, token, projectId])

  // preview only: load the page and the fields of its tables
  useEffect(() => {
    if (published || !pageId) return
    let ignore = false

    async function load() {
      const page = await request<{ layout: Widget[] }>(`/projects/${projectId}/pages/${pageId}`)
      const ids = [...new Set(page.layout.map((w) => w.tableId).filter(Boolean))]

      const entries = await Promise.all(
        ids.map(async (id) => {
          const list = await request<Field[]>(`/tables/${id}/fields`).catch(() => [])
          return [id, list] as const
        }),
      )

      if (!ignore) {
        setDraft({ id: pageId, widgets: page.layout, fields: Object.fromEntries(entries) })
      }
    }

    load().catch((err: Error) => setError(err.message))

    return () => {
      ignore = true
    }
  }, [published, projectId, pageId])

    // published app only: load the saved rows
  useEffect(() => {
    if (!published || !snapshot) return

    snapshot.tables.forEach((table) => {
      request<Row[]>(`/published/${projectId}/rows?tableName=${encodeURIComponent(table.name)}`)
        .then((list) => setRows((all) => ({ ...all, [table.id]: list })))
        .catch((err: Error) => setError(err.message))
    })
  }, [published, snapshot, projectId])

  if (!published && !token) return <Navigate to="/login" replace />

  function openPage(id: string) {
    setSelectedId(id)
    setMessage('')
  }

  function addSampleData() {
    const entries = Object.entries(loaded?.fields ?? {}).map(
      ([id, fields]) => [id, sampleRows(fields)] as const,
    )
    setRows((all) => ({ ...all, ...Object.fromEntries(entries) }))
    setMessage('Sample data added.')
  }

    function recordAction(tableId: string, row: Row) {
    const tableName = snapshot?.tables.find((t) => t.id === tableId)?.name
    const fields = Object.keys(row).filter((key) => row[key] !== '')

    request(`/published/${projectId}/actions`, 'POST', { tableName, fields }).catch(() => {})
  }
  
  function content(widget: Widget) {
    if (widget.type === 'button') {
      return <button onClick={() => setMessage(`You clicked "${widget.title}"`)}>{widget.title}</button>
    }

    if (widget.type === 'menu') {
      return (
        <div className="fake-menu">
          {pages.map((p) => (
            <button key={p.id} className="soft" onClick={() => openPage(p.id)}>
              {p.name}
            </button>
          ))}
        </div>
      )
    }

    const fields = loaded?.fields[widget.tableId] ?? []
    const data = rows[widget.tableId] ?? []

    if (fields.length === 0) return <p>Pick a table with fields in the page builder.</p>

     
          if (widget.type === 'form') {
      return (
        <PreviewForm
          fields={fields}
          onAdd={async (row) => {
            setError('')
            setMessage('')

            if (published) {
              const tableName = snapshot?.tables.find((t) => t.id === widget.tableId)?.name

              try {
                await request(`/published/${projectId}/rows`, 'POST', { tableName, values: row })
              } catch (err) {
                setError((err as Error).message)
                return false
              }

              recordAction(widget.tableId, row)
            }

            setRows((all) => ({ ...all, [widget.tableId]: [...(all[widget.tableId] ?? []), row] }))
            setMessage(published ? 'Saved.' : 'Added. It is cleared when you refresh.')
            return true
          }}
        />
      )
    }
    if (widget.type === 'table') {
      return (
        <div className="scroll">
          <table className="data">
            <thead>
              <tr>{fields.map((f) => <th key={f.id}>{f.name}</th>)}</tr>
            </thead>
            <tbody>
              {data.map((row, i) => (
                <tr key={i}>{fields.map((f) => <td key={f.id}>{row[f.name]}</td>)}</tr>
              ))}
            </tbody>
          </table>
          {data.length === 0 && <p>No data yet.</p>}
        </div>
      )
    }

    const number = fields.find((f) => f.type === 'Number' || f.type === 'Decimal')

    if (!number) return <p>A chart needs a number field.</p>
    if (data.length === 0) return <p>Add data to see the chart.</p>

    const max = Math.max(1, ...data.map((row) => Number(row[number.name])))

    return (
      <>
        <div className="fake-chart">
          {data.map((row, i) => (
            <i
              key={i}
              title={row[number.name]}
              style={{ height: `${Math.max(0, (Number(row[number.name]) / max) * 100)}%` }}
            />
          ))}
        </div>
        <small>{number.name}</small>
      </>
    )
  }

  return (
    <>
      <header className="topbar">
        <div className="logo">{published ? 'My app' : 'Preview'}</div>
        {!published && <Link to={`/projects/${projectId}/pages`}>← Page builder</Link>}
      </header>

      <main className="container">
        {error && <p className="error">{error}</p>}
        {message && <p className="success">{message}</p>}

        <div className="tabs wrap">
          {pages.map((p) => (
            <button key={p.id} className={p.id === pageId ? '' : 'soft'} onClick={() => openPage(p.id)}>
              {p.name}
            </button>
          ))}
        </div>

        {!published && (
          <div className="actions">
            <button onClick={addSampleData} disabled={loaded?.id !== pageId}>
              Add sample data
            </button>
            <button className="soft" onClick={() => setRows({})}>
              Clear data
            </button>
          </div>
        )}

      
   

        {loaded?.id === pageId &&
          loaded?.widgets.map((w) => (
            <section className="project" key={w.id}>
              {w.type !== 'button' && <h2>{w.title}</h2>}
              {content(w)}
            </section>
          ))}
      </main>
    </>
  )
}