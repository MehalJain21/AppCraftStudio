import { useEffect, useState } from 'react'
import type { SyntheticEvent } from 'react'
import { request } from '../api'
import type { Project } from '../api'
import { Link, Navigate, useNavigate } from 'react-router'

export default function Home() {
  const navigate = useNavigate()
  const token = localStorage.getItem('token')
  const userName = localStorage.getItem('name')

  const [projects, setProjects] = useState<Project[]>([])
  const [templates, setTemplates] = useState(false)
  const [version, setVersion] = useState(0)
  const [name, setName] = useState('')
  const [description, setDescription] = useState('')
  const [isTemplate, setIsTemplate] = useState(false)
  const [error, setError] = useState('')

  // load the list when the tab changes or after a change
  useEffect(() => {
    if (!token) return
    let ignore = false

    request<Project[]>(`/projects?templates=${templates}`)
      .then((data) => {
        if (!ignore) setProjects(data)
      })
      .catch((err: Error) => {
        if (!ignore) setError(err.message)
      })

    return () => {
      ignore = true
    }
  }, [token, templates, version])

  if (!token) return <Navigate to="/login" replace />

  async function run(action: () => Promise<unknown>) {
    setError('')
    try {
      await action()
      setVersion((v) => v + 1)
    } catch (err) {
      setError((err as Error).message)
    }
  }

  function handleCreate(event: SyntheticEvent) {
    event.preventDefault()

    run(async () => {
      await request('/projects', 'POST', { name, description, isTemplate })
      setName('')
      setDescription('')
      setIsTemplate(false)
      setTemplates(isTemplate)
    })
  }

  function handleDelete(project: Project) {
    if (!window.confirm(`Delete "${project.name}"?`)) return
    run(() => request(`/projects/${project.id}`, 'DELETE'))
  }

  function handleCopy(project: Project) {
    run(async () => {
      await request(`/projects/${project.id}/copy`, 'POST')
      setTemplates(false)
    })
  }

  function logout() {
    localStorage.clear()
    navigate('/login')
  }

  return (
    <>
      <header className="topbar">
        <div className="logo">AppCraft Studio</div>
        <div className="topbar-right">
  <Link to="/teams">Teams</Link>
  <span>Hi, {userName}!</span>
  <button onClick={logout}>Log out</button>
</div>
      </header>

      <main className="container">
        <form className="new-project" onSubmit={handleCreate}>
          <h1>Start something new</h1>
          <input
            placeholder="Project name"
            aria-label="Project name"
            value={name}
            onChange={(e) => setName(e.target.value)}
            maxLength={80}
            required
          />
          <input
            placeholder="Short description (optional)"
            aria-label="Description"
            value={description}
            onChange={(e) => setDescription(e.target.value)}
          />
          <label className="check">
            <input
              type="checkbox"
              checked={isTemplate}
              onChange={(e) => setIsTemplate(e.target.checked)}
            />
            Save as a template
          </label>
          <button>Create</button>
        </form>

        {error && <p className="error">{error}</p>}

        <div className="tabs">
          <button className={templates ? 'soft' : ''} onClick={() => setTemplates(false)}>
            My projects
          </button>
          <button className={templates ? '' : 'soft'} onClick={() => setTemplates(true)}>
            Templates
          </button>
        </div>

        {projects.length === 0 && <p>Nothing here yet.</p>}

        <div className="grid">
          {projects.map((project) => (
            <article className="project" key={project.id}>
              <h2>{project.name}</h2>
              <p>{project.description || 'No description'}</p>
              <small>Updated {new Date(project.updatedAt).toLocaleDateString('en-IN')}</small>
              <div className="actions">
                <button onClick={() => navigate(`/projects/${project.id}/design`)}>Design</button>
                <button onClick={() => handleCopy(project)}>
                  {project.isTemplate ? 'Use template' : 'Copy'}
                </button>
                <button className="soft" onClick={() => handleDelete(project)}>
                  Delete
                </button>
              </div>
            </article>
          ))}
        </div>
      </main>
    </>
  )
}