import { useEffect, useState } from 'react'
import type { SyntheticEvent } from 'react'
import { Link, Navigate } from 'react-router'
import { request } from '../api'

type Team = { id: string; name: string; role: string }
type Member = { name: string; email: string; role: string }

export default function Teams() {
  const token = localStorage.getItem('token')

  const [teams, setTeams] = useState<Team[]>([])
  const [selectedId, setSelectedId] = useState('')
  const [members, setMembers] = useState<Member[]>([])
  const [version, setVersion] = useState(0)
  const [email, setEmail] = useState('')
  const [role, setRole] = useState('Editor')
  const [inviteCode, setInviteCode] = useState('')
  const [joinCode, setJoinCode] = useState('')
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')

  const team = teams.find((t) => t.id === selectedId) ?? teams[0]
  const teamId = team?.id

  // load my teams
  useEffect(() => {
    if (!token) return
    request<Team[]>('/teams')
      .then(setTeams)
      .catch((err: Error) => setError(err.message))
  }, [token, version])

  // load members of the selected team
  useEffect(() => {
    if (!teamId) return
    let ignore = false

    request<Member[]>(`/teams/${teamId}/members`)
      .then((data) => {
        if (!ignore) setMembers(data)
      })
      .catch((err: Error) => {
        if (!ignore) setError(err.message)
      })

    return () => {
      ignore = true
    }
  }, [teamId, version])

  if (!token) return <Navigate to="/login" replace />

  function selectTeam(id: string) {
    if (id === teamId) return
    setSelectedId(id)
    setMembers([])
    setInviteCode('')
    setMessage('')
    setError('')
  }

  async function handleInvite(event: SyntheticEvent) {
    event.preventDefault()
    setError('')
    setMessage('')
    setInviteCode('')

    try {
      const data = await request<{ token: string }>(
        `/teams/${teamId}/invites`,
        'POST',
        { email, role },
      )
      setInviteCode(data.token)
      setEmail('')
    } catch (err) {
      setError((err as Error).message)
    }
  }

  async function handleJoin(event: SyntheticEvent) {
    event.preventDefault()
    setError('')
    setMessage('')

    try {
      await request('/invites/accept', 'POST', { token: joinCode.trim() })
      setJoinCode('')
      setMessage('You joined the team!')
      setVersion((v) => v + 1)
    } catch (err) {
      setError((err as Error).message)
    }
  }

  async function copyCode() {
    await navigator.clipboard.writeText(inviteCode)
    setMessage('Invite code copied!')
  }

  return (
    <>
      <header className="topbar">
        <div className="logo">AppCraft Studio</div>
        <Link to="/home">← Projects</Link>
      </header>

      <main className="container">
        <h1>Your teams</h1>

        {error && <p className="error">{error}</p>}
        {message && <p className="success">{message}</p>}

        <div className="tabs wrap">
          {teams.map((t) => (
            <button
              key={t.id}
              className={t.id === teamId ? '' : 'soft'}
              onClick={() => selectTeam(t.id)}
            >
              {t.name}
            </button>
          ))}
        </div>

        {team && (
          <>
            <p>Your role: <strong>{team.role}</strong></p>

            <div className="grid">
              {members.map((member) => (
                <article className="project" key={member.email}>
                  <h2>{member.name}</h2>
                  <p>{member.email}</p>
                  <span className="badge">{member.role}</span>
                </article>
              ))}
            </div>
          </>
        )}

        {team?.role === 'Owner' && (
          <form className="new-project" onSubmit={handleInvite}>
            <h1>Invite someone</h1>
            <input
              type="email"
              placeholder="Their email"
              aria-label="Email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
            <select aria-label="Role" value={role} onChange={(e) => setRole(e.target.value)}>
              <option value="Editor">Editor</option>
              <option value="Viewer">Viewer</option>
            </select>
            <button>Create invite</button>

            {inviteCode && (
              <>
                <p className="code">{inviteCode}</p>
                <button type="button" className="soft" onClick={copyCode}>
                  Copy code
                </button>
              </>
            )}
          </form>
        )}

        <form className="new-project" onSubmit={handleJoin}>
          <h1>Join a team</h1>
          <input
            placeholder="Paste invite code"
            aria-label="Invite code"
            value={joinCode}
            onChange={(e) => setJoinCode(e.target.value)}
            required
          />
          <button>Join</button>
        </form>
      </main>
    </>
  )
}