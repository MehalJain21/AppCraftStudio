import { useEffect, useState } from 'react'
import type { SyntheticEvent } from 'react'
import { request } from '../api'

type Link = { id: string; fromTable: string; toTable: string; type: string }
type Props = { projectId: string; tables: { id: string; name: string }[] }

export default function Links({ projectId, tables }: Props) {
  const [links, setLinks] = useState<Link[]>([])
  const [version, setVersion] = useState(0)
  const [fromTableId, setFrom] = useState('')
  const [toTableId, setTo] = useState('')
  const [type, setType] = useState('OneToMany')
  const [error, setError] = useState('')

  useEffect(() => {
    request<Link[]>(`/projects/${projectId}/links`)
      .then(setLinks)
      .catch((err: Error) => setError(err.message))
  }, [projectId, version])

  async function addLink(event: SyntheticEvent) {
    event.preventDefault()
    setError('')

    try {
      await request(`/projects/${projectId}/links`, 'POST', { fromTableId, toTableId, type })
      setVersion((v) => v + 1)
    } catch (err) {
      setError((err as Error).message)
    }
  }

  async function removeLink(id: string) {
  if (!window.confirm('Delete this link?')) return
  setError('')

  try {
    await request(`/links/${id}`, 'DELETE')
    setVersion((v) => v + 1)
  } catch (err) {
    setError((err as Error).message)
  }
}

  const options = tables.map((t) => (
    <option key={t.id} value={t.id}>{t.name}</option>
  ))

  return (
    <form className="new-project" onSubmit={addLink}>
      <h1>Link tables</h1>
      {error && <p className="error">{error}</p>}

      <select aria-label="First table" value={fromTableId} onChange={(e) => setFrom(e.target.value)} required>
        <option value="">First table</option>
        {options}
      </select>
      <select aria-label="Link type" value={type} onChange={(e) => setType(e.target.value)}>
        <option value="OneToMany">One to many</option>
        <option value="ManyToMany">Many to many</option>
      </select>
      <select aria-label="Second table" value={toTableId} onChange={(e) => setTo(e.target.value)} required>
        <option value="">Second table</option>
        {options}
      </select>
      <button>Add link</button>

      {links.map((link) => (
  <button type="button" className="soft" key={link.id} onClick={() => removeLink(link.id)}>
    {link.fromTable} → {link.toTable} ({link.type === 'OneToMany' ? 'one to many' : 'many to many'}) ✕
  </button>
))}
    </form>
  )
}