import { FormEvent, useState } from 'react'

interface LoginResponse {
  token: string
  username: string
  role: string
}

interface Project {
  id: number
  name: string
  description: string
  ownerId: number
}

export default function App() {
  const [token, setToken] = useState<string | null>(null)
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [projects, setProjects] = useState<Project[]>([])

  async function handleLogin(e: FormEvent) {
    e.preventDefault()
    setError(null)

    const res = await fetch('/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ username, password }),
    })

    if (!res.ok) {
      setError('Login failed — check credentials')
      return
    }

    const data: LoginResponse = await res.json()
    setToken(data.token)
    await loadProjects(data.token)
  }

  async function loadProjects(authToken: string) {
    const res = await fetch('/api/projects', {
      headers: { Authorization: `Bearer ${authToken}` },
    })
    if (res.ok) {
      setProjects(await res.json())
    }
  }

  if (!token) {
    return (
      <main>
        <h1>Secure Agentic SDLC Lab</h1>
        <form onSubmit={handleLogin}>
          <input
            value={username}
            onChange={(e) => setUsername(e.target.value)}
            placeholder="username"
            autoComplete="username"
          />
          <input
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            placeholder="password"
            autoComplete="current-password"
          />
          <button type="submit">Sign in</button>
        </form>
        {error && <p className="error">{error}</p>}
        <p className="hint">Demo users: alice / password123 · admin / admin123</p>
      </main>
    )
  }

  return (
    <main>
      <h1>Projects</h1>
      <p>
        Signed in as <strong>{username}</strong>{' '}
        <button onClick={() => setToken(null)}>Sign out</button>
      </p>
      <ul>
        {projects.map((p) => (
          <li key={p.id}>
            <strong>{p.name}</strong> — {p.description}
          </li>
        ))}
      </ul>
    </main>
  )
}
