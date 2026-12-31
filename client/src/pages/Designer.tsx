import { useEffect, useState } from 'react'
import type { SyntheticEvent } from 'react'
import { Link, Navigate, useParams } from 'react-router'
import { request } from '../api'
import Links from './Links'
import AiHelper from './AiHelper'

type Table = { id: string; name: string; fieldCount: number }
type Field = {
  id: string
  name: string
  type: string
  isRequired: boolean
  isUnique: boolean
  maxLength: number | null
}

export default function Designer() {
  const { projectId } = useParams()
  const token = localStorage.getItem('token')

  const [tables, setTables] = useState<Table[]>([])
  const [selectedId, setSelectedId] = useState('')
  const [fields, setFields] = useState<Field[]>([])
  const [version, setVersion] = useState(0)
  const [tableName, setTableName] = useState('')
  const [name, setName] = useState('')
  const [type, setType] = useState('Text')
  const [isRequired, setIsRequired] = useState(false)
  const [isUnique, setIsUnique] = useState(false)
  const [maxLength, setMaxLength] = useState('')
  const [error, setError] = useState('')

  const table = tables.find((t) => t.id === selectedId) ?? tables[0]
  const tableId = table?.id

  // load tables of this project
  useEffect(() => {
    if (!token) return
    request<Table[]>(`/projects/${projectId}/tables`)
      .then(setTables)
      .catch((err: Error) => setError(err.message))
  }, [token, projectId, version])

  // load fields of the selected table
  useEffect(() => {
    if (!tableId) return
    let ignore = false

    request<Field[]>(`/tables/${tableId}/fields`)
      .then((data) => {
        if (!ignore) setFields(data)
      })
      .catch((err: Error) => {
        if (!ignore) setError(err.message)
      })

    return () => {
      ignore = true
    }
  }, [tableId, version])

  if (!token) return <Navigate to="/login" replace />

  function selectTable(id: string) {
    if (id === tableId) return
    setSelectedId(id)
    setFields([])
    setError('')
  }

  async function addTable(event: SyntheticEvent) {
    event.preventDefault()
    setError('')

    try {
      const data = await request<{ id: string }>(
        `/projects/${projectId}/tables`,
        'POST',
        { name: tableName },
      )
      setTableName('')
      setFields([])
      setSelectedId(data.id)
      setVersion((v) => v + 1)
    } catch (err) {
      setError((err as Error).message)
    }
  }

  async function addField(event: SyntheticEvent) {
    event.preventDefault()
    setError('')

    try {
      await request(`/tables/${tableId}/fields`, 'POST', {
        name,
        type,
        isRequired,
        isUnique,
        maxLength: type === 'Text' && maxLength ? Number(maxLength) : null,
      })
      setName('')
      setIsRequired(false)
      setIsUnique(false)
      setMaxLength('')
      setVersion((v) => v + 1)
    } catch (err) {
      setError((err as Error).message)
    }
  }

  async function remove(kind: 'tables' | 'fields', id: string, label: string) {
  if (!window.confirm(`Delete "${label}"?`)) return
  setError('')

  try {
    await request(`/${kind}/${id}`, 'DELETE')
    if (kind === 'tables') setFields([])
    setVersion((v) => v + 1)
  } catch (err) {
    setError((err as Error).message)
  }
}

  return (
    <>
      <header className="topbar">
        <div className="logo">AppCraft Studio</div>
        <Link to="/home">← Projects</Link>
      </header>

      <main className="container">
        <h1>Design your data</h1>

        <div className="project-menu">

        <Link to={`/projects/${projectId}/code`}>View code →</Link>

        <Link to={`/projects/${projectId}/pages`}>Build pages →</Link>

        <Link to={`/projects/${projectId}/tests`}>Run tests →</Link>

        <Link to={`/projects/${projectId}/publish`}>Publish →</Link>

        <Link to={`/projects/${projectId}/rehearsal`}>Rebuild Rehearsal →</Link>

        <Link to={`/projects/${projectId}/rebuild`}>Rebuild and versions →</Link>

        <Link to={`/projects/${projectId}/dashboard`}>Dashboard →</Link>

        {error && <p className="error">{error}</p>}


        </div>

        <AiHelper
  projectId={projectId!}
  tables={tables}
  onAdded={() => setVersion((v) => v + 1)}
/>

        <form className="new-project" onSubmit={addTable}>
          <input
            placeholder="New table name, like Students"
            aria-label="Table name"
            value={tableName}
            onChange={(e) => setTableName(e.target.value)}
            required
          />
          <button>Add table</button>
        </form>

        <div className="tabs wrap">
          {tables.map((t) => (
            <button
              key={t.id}
              className={t.id === tableId ? '' : 'soft'}
              onClick={() => selectTable(t.id)}
            >
              {t.name} ({t.fieldCount})
            </button>
          ))}
        </div>

        {table && (
          <>
          <button className="soft" onClick={() => remove('tables', table.id, table.name)}>
  Delete table {table.name}
</button>
            <div className="grid">
              {fields.map((field) => (
                <article className="project" key={field.id}>
                  <h2>{field.name}</h2>
                  <span className="badge">{field.type}</span>
                  <small>
                    {field.isRequired ? 'Required' : 'Optional'}
                    {field.isUnique && ' · Unique'}
                    {field.maxLength && ` · Max ${field.maxLength}`}
                  </small>

                  <button className="soft" onClick={() => remove('fields', field.id, field.name)}> Delete</button>
                </article>
              ))}
            </div>

            <form className="new-project" onSubmit={addField}>
              <h1>Add a field to {table.name}</h1>
              <input
                placeholder="Field name, like Age"
                aria-label="Field name"
                value={name}
                onChange={(e) => setName(e.target.value)}
                required
              />
              <select aria-label="Type" value={type} onChange={(e) => setType(e.target.value)}>
                <option value="Text">Text</option>
                <option value="Number">Number</option>
                <option value="Decimal">Decimal</option>
                <option value="YesNo">Yes / No</option>
                <option value="Date">Date</option>
              </select>
              {type === 'Text' && (
                <input
                  type="number"
                  min="1"
                  max="4000"
                  placeholder="Max length (optional)"
                  aria-label="Max length"
                  value={maxLength}
                  onChange={(e) => setMaxLength(e.target.value)}
                />
              )}
              <label className="check">
                <input
                  type="checkbox"
                  checked={isRequired}
                  onChange={(e) => setIsRequired(e.target.checked)}
                />
                Required
              </label>
              <label className="check">
                <input
                  type="checkbox"
                  checked={isUnique}
                  onChange={(e) => setIsUnique(e.target.checked)}
                />
                Unique
              </label>
              <button>Add field</button>
            </form>
          </>
        )}
       {tables.length > 1 && <Links key={version} projectId={projectId!} tables={tables} />}
      </main>
    </>
  )
}