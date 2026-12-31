import { useEffect, useState } from 'react'
import { Link, Navigate, useParams } from 'react-router'
import { request } from '../api'

type CodeFile = { path: string; content: string }

export default function CodeView() {
  const { projectId } = useParams()
  const token = localStorage.getItem('token')

  const [files, setFiles] = useState<CodeFile[]>([])
  const [selected, setSelected] = useState('')
  const [loading, setLoading] = useState(true)
  const [copied, setCopied] = useState('')
  const [error, setError] = useState('')

  useEffect(() => {
    if (!token) return
    request<CodeFile[]>(`/projects/${projectId}/code`)
      .then(setFiles)
      .catch((err: Error) => setError(err.message))
      .finally(() => setLoading(false))
  }, [token, projectId])

  if (!token) return <Navigate to="/login" replace />

  const file = files.find((f) => f.path === selected) ?? files[0]

  async function copy() {
    if (!file) return
    await navigator.clipboard.writeText(file.content)
    setCopied(file.path)
  }

  async function download() {
  setError('')

  try {
    const response = await fetch(`/api/projects/${projectId}/code/zip`, {
      headers: { Authorization: `Bearer ${token}` },
    })
    if (!response.ok) throw new Error('Download failed. Try logging in again.')

    const url = URL.createObjectURL(await response.blob())
    const link = document.createElement('a')
    link.href = url
    link.download = 'generated-code.zip'
    link.click()
    URL.revokeObjectURL(url)
  } catch (err) {
    setError((err as Error).message)
  }
}

  return (
    <>
      <header className="topbar">
        <div className="logo">AppCraft Studio</div>
        <Link to={`/projects/${projectId}/design`}>← Designer</Link>
      </header>

      <main className="container">
        <h1>Your code</h1>

        {files.length > 0 && <button onClick={download}>Download ZIP</button>}

        {error && <p className="error">{error}</p>}
        {loading && <p>Generating...</p>}
        {!loading && !error && files.length === 0 && <p>Add a table first.</p>}

        <div className="tabs wrap">
          {files.map((f) => (
            <button
              key={f.path}
              className={f.path === file?.path ? '' : 'soft'}
              onClick={() => setSelected(f.path)}
            >
              {f.path}
            </button>
          ))}
        </div>

        {file && (
          <div className="new-project">
            <button className="soft" onClick={copy}>
              {copied === file.path ? 'Copied ✓' : 'Copy code'}
            </button>
            <pre className="code-block">{file.content}</pre>
          </div>
        )}
      </main>
    </>
  )
}