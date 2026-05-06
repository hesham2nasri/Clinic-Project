import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { login } from '../auth/auth.service'
import { setToken } from '../auth/token'

export default function Login() {
  const navigate = useNavigate()
  const [usernameOrEmail, setUsernameOrEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [isLoading, setIsLoading] = useState(false)
  const [showPassword, setShowPassword] = useState(false)

  const handleLogin = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault()
    setError('')
    setIsLoading(true)

    try {
      const data = await login({
        usernameOrEmail,
        password,
      })

      setToken(data.accessToken)
      localStorage.setItem('user', JSON.stringify(data.user))

      navigate('/dashboard', { replace: true })
    } catch {
      setError('Invalid email/username or password')
    } finally {
      setIsLoading(false)
    }
  }

  return (
    <div className="min-h-screen bg-slate-950 text-white flex items-center justify-center px-4">
      <div className="w-full max-w-5xl overflow-hidden rounded-3xl bg-slate-900 shadow-2xl border border-slate-800 grid md:grid-cols-2">
        <div className="hidden md:flex flex-col justify-between bg-gradient-to-br from-blue-600 to-cyan-500 p-10">
          <div>
            <div className="text-2xl font-bold">Clinic System</div>
            <p className="mt-3 text-blue-50">
              Manage patients, doctors, appointments and medical records from one place.
            </p>
          </div>

          <div>
            <h2 className="text-4xl font-bold leading-tight">Welcome back</h2>
            <p className="mt-4 text-blue-50">
              Sign in to continue to your clinic dashboard.
            </p>
          </div>
        </div>

        <div className="p-8 sm:p-10">
          <div className="mb-8">
            <h1 className="text-3xl font-bold">Sign in</h1>
            <p className="mt-2 text-slate-400">Enter your account credentials below.</p>
          </div>

          <form onSubmit={handleLogin} className="space-y-5">
            <div>
              <label className="mb-2 block text-sm font-medium text-slate-300">
                Email or Username
              </label>
              <input
                value={usernameOrEmail}
                onChange={(e) => setUsernameOrEmail(e.target.value)}
                className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none transition focus:border-blue-500 focus:ring-2 focus:ring-blue-500/30"
                placeholder="admin@clinic.com"
                autoComplete="username"
              />
            </div>

            <div>
              <label className="mb-2 block text-sm font-medium text-slate-300">
                Password
              </label>

              <div className="relative">
                <input
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  type={showPassword ? 'text' : 'password'}
                  className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 pr-20 text-white outline-none transition focus:border-blue-500 focus:ring-2 focus:ring-blue-500/30"
                  placeholder="••••••••"
                  autoComplete="current-password"
                />

                <button
                  type="button"
                  onClick={() => setShowPassword((prev) => !prev)}
                  className="absolute right-3 top-1/2 -translate-y-1/2 text-sm text-slate-400 hover:text-white"
                >
                  {showPassword ? 'Hide' : 'Show'}
                </button>
              </div>
            </div>

            {error && (
              <div className="rounded-xl border border-red-500/30 bg-red-500/10 px-4 py-3 text-sm text-red-300">
                {error}
              </div>
            )}

            <button
              disabled={isLoading}
              className="w-full rounded-xl bg-blue-600 px-4 py-3 font-semibold text-white transition hover:bg-blue-500 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {isLoading ? 'Signing in...' : 'Sign in'}
            </button>
          </form>

          <div className="mt-8 text-center text-sm text-slate-500">
            Clinic Management Dashboard
          </div>
        </div>
      </div>
    </div>
  )
}
