import { useEffect, useState } from 'react'
import type { DragEvent, SyntheticEvent } from 'react'
import { Link, Navigate, useParams } from 'react-router'
import { request } from '../api'

type Page = { id: string; name: string }
type Table = { id: string; name: string }
type Widget = { id: string; type: string; title: string; tableId: string }
type PageDetail = Page & { layout: Widget[] }

const labels: Record<string, string> = {
  form: 'Form',
  table: 'Table',
  button: 'Button',
  chart: 'Chart',
  menu: 'Menu',
}

export default function PageBuilder() {
  const { projectId } = useParams()
  const token = localStorage.getItem('token')

  const [pages, setPages] = useState<Page[]>([])
  const [tables, setTables] = useState<Table[]>([])
  const [selectedId, setSelectedId] = useState('')
  const [loadedId, setLoadedId] = useState('')
  const [widgets, setWidgets] = useState<Widget[]>([])
  const [pageName, setPageName] = useState('')
  const [dirty, setDirty] = useState(false)
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')

  const page = pages.find((p) => p.id === selectedId) ?? pages[0]
  const pageId = page?.id
  const ready = !!pageId && loadedId === pageId

  // load pages and tables of this project
  useEffect(() => {
    if (!token) return
    request<Page[]>(`/projects/${projectId}/pages`)
      .then(setPages)
      .catch((err: Error) => setError(err.message))
    request<Table[]>(`/projects/${projectId}/tables`)
      .then(setTables)
      .catch((err: Error) => setError(err.message))
  }, [token, projectId])

  // load widgets of the selected page
  useEffect(() => {
    if (!pageId) return
    let ignore = false

    request<PageDetail>(`/projects/${projectId}/pages/${pageId}`)
      .then((data) => {
        if (ignore) return
        setWidgets(data.layout)
        setLoadedId(data.id)
        setDirty(false)
      })
      .catch((err: Error) => {
        if (!ignore) setError(err.message)
      })

    return () => {
      ignore = true
    }
  }, [projectId, pageId])

  if (!token) return <Navigate to="/login" replace />

  function canLeave() {
    return !dirty || window.confirm('You have unsaved changes. Leave them?')
  }

  function openPage(id: string) {
    setSelectedId(id)
    setLoadedId('')
    setDirty(false)
    setMessage('')
    setError('')
  }

  function change(next: Widget[]) {
    setWidgets(next)
    setDirty(true)
    setMessage('')
  }

  // put a widget before another one, or at the end
  function place(list: Widget[], widget: Widget, beforeId?: string) {
    const found = list.findIndex((w) => w.id === beforeId)
    const index = found === -1 ? list.length : found
    change([...list.slice(0, index), widget, ...list.slice(index)])
  }

  function addWidget(type: string, beforeId?: string) {
    const widget = { id: crypto.randomUUID(), type, title: labels[type], tableId: '' }
    place(widgets, widget, beforeId)
  }

  function drag(event: DragEvent, data: string) {
    event.dataTransfer.setData('text/plain', data)
  }

  function drop(event: DragEvent, beforeId?: string) {
    event.preventDefault()
    event.stopPropagation()
    const [action, value] = event.dataTransfer.getData('text/plain').split(':')

    if (action === 'new') addWidget(value, beforeId)

    if (action === 'move' && value !== beforeId) {
      const moved = widgets.find((w) => w.id === value)
      if (moved) place(widgets.filter((w) => w.id !== value), moved, beforeId)
    }
  }

  function update(id: string, values: Partial<Widget>) {
    change(widgets.map((w) => (w.id === id ? { ...w, ...values } : w)))
  }

  async function addPage(event: SyntheticEvent) {
    event.preventDefault()
    if (!canLeave()) return
    setError('')

    try {
      const data = await request<{ id: string }>(
        `/projects/${projectId}/pages`,
        'POST',
        { name: pageName },
      )
      setPages([...pages, { id: data.id, name: pageName.trim() }])
      setPageName('')
      openPage(data.id)
    } catch (err) {
      setError((err as Error).message)
    }
  }

  async function save() {
    setError('')

    try {
      await request(`/projects/${projectId}/pages/${pageId}/layout`, 'PUT', {
        layout: widgets,
      })
      setDirty(false)
      setMessage('Page saved.')
    } catch (err) {
      setError((err as Error).message)
    }
  }

  async function removePage() {
    if (!page || !window.confirm(`Delete page "${page.name}"?`)) return

    try {
      await request(`/projects/${projectId}/pages/${page.id}`, 'DELETE')
      setPages(pages.filter((p) => p.id !== page.id))
      openPage('')
    } catch (err) {
      setError((err as Error).message)
    }
  }

  
  function preview(widget: Widget) {
    const table = tables.find((t) => t.id === widget.tableId)
    const source = table ? table.name : 'no table picked'

    if (widget.type === 'button') return <button type="button">{widget.title}</button>
    if (widget.type === 'menu') {
      return <div className="fake-menu">{pages.map((p) => <span key={p.id}>{p.name}</span>)}</div>
    }
    if (widget.type === 'chart') {
      return (
        <>
          <div className="fake-chart"><i /><i /><i /><i /></div>
          <small>Chart of {source}</small>
        </>
      )
    }
    return <div className="fake-box">{labels[widget.type]} for {source}</div>
  }

  return (
    <>
      <header className="topbar">
        <div className="logo">AppCraft Studio</div>
        <Link to={`/projects/${projectId}/design`}>← Data designer</Link>
      </header>

      <main className="container wide">
        <h1>Build your pages</h1>

        {error && <p className="error">{error}</p>}
        {message && <p className="success">{message}</p>}

        <div className="builder">
          <aside className="project">
            <h2>Pages</h2>
            {pages.map((p) => (
              <button
                key={p.id}
                className={p.id === pageId ? '' : 'soft'}
                onClick={() => p.id !== pageId && canLeave() && openPage(p.id)}
              >
                {p.name}
              </button>
            ))}
            <form className="stack" onSubmit={addPage}>
              <input
                placeholder="Page name"
                aria-label="Page name"
                value={pageName}
                onChange={(e) => setPageName(e.target.value)}
                required
              />
              <button>Add page</button>
            </form>
          </aside>

          <section
            className="canvas"
            onDragOver={(e) => e.preventDefault()}
            onDrop={(e) => ready && drop(e)}
          >
            {!page && <p>Add your first page on the left.</p>}
            {ready && widgets.length === 0 && <p>Drag a widget here.</p>}

            {ready &&
              widgets.map((w) => (
                <article className="project" key={w.id} onDrop={(e) => drop(e, w.id)}>
                  <span
                    className="badge handle"
                    draggable
                    onDragStart={(e) => drag(e, `move:${w.id}`)}
                  >
                    ⠿ {labels[w.type]}
                  </span>

                  <input
                    aria-label="Widget title"
                    value={w.title}
                    onChange={(e) => update(w.id, { title: e.target.value })}
                  />

                  {['form', 'table', 'chart'].includes(w.type) && (
                    <select
                      aria-label="Table"
                      value={w.tableId}
                      onChange={(e) => update(w.id, { tableId: e.target.value })}
                    >
                      <option value="">Pick a table</option>
                      {tables.map((t) => (
                        <option key={t.id} value={t.id}>{t.name}</option>
                      ))}
                    </select>
                  )}

                  {preview(w)}

                  <button className="soft" onClick={() => change(widgets.filter((x) => x.id !== w.id))}>
                    Remove
                  </button>
                </article>
              ))}
          </section>

          <aside className="project">
            <h2>Widgets</h2>
            {Object.keys(labels).map((type) => (
              <button
                key={type}
                className="soft"
                draggable
                disabled={!ready}
                onDragStart={(e) => drag(e, `new:${type}`)}
                onClick={() => addWidget(type)}
              >
                + {labels[type]}
              </button>
            ))}
          </aside>
        </div>

        {ready && (
          <div className="actions">
            <button onClick={save} disabled={!dirty}>Save page</button>
            <button className="soft" onClick={removePage}>Delete page</button>
            {!dirty && <Link to={`/projects/${projectId}/preview`}>Preview →</Link>}
          </div>
        )}
      </main>
    </>
  )
}