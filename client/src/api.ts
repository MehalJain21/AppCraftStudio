export type AuthResponse = { token: string; name: string; email: string }

export async function sendAuth(path: 'login' | 'register', body: object) {
  const response = await fetch(`/api/auth/${path}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  })

  const data = await response.json().catch(() => null)

  if (!response.ok) {
    throw new Error(data?.error ?? 'Something went wrong. Is the API running?')
  }

  return data as AuthResponse
}

export type Project = {
  id: string
  name: string
  description: string | null
  isTemplate: boolean
  updatedAt: string
}

export async function request<T>(path: string, method = 'GET', body?: object) {
  const response = await fetch(`/api${path}`, {
    method,
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${localStorage.getItem('token')}`,
    },
    body: body ? JSON.stringify(body) : undefined,
  })

  // token expired: log in again
  if (response.status === 401) {
    localStorage.clear()
    window.location.href = '/login'
  }

  // delete sends back no data
  if (response.status === 204) return undefined as T

  const data = await response.json().catch(() => null)

  if (!response.ok) {
    throw new Error(data?.error ?? 'Something went wrong. Is the API running?')
  }

  return data as T
}