import { useEffect, useState } from 'react'
import type { AxiosError } from 'axios'
import type { User } from '../types/user'
import { getUserById } from '../features/users/users.service'

type UserPreviewCardProps = {
  userId: string
}

const getErrorMessage = (error: unknown) => {
  const axiosError = error as AxiosError<string | Record<string, unknown>>
  if (typeof axiosError.response?.data === 'string') return axiosError.response.data
  return 'User not found or you do not have permission to view it.'
}

export default function UserPreviewCard({ userId }: UserPreviewCardProps) {
  const [user, setUser] = useState<User | null>(null)
  const [isLoading, setIsLoading] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    const id = Number(userId)

    setUser(null)
    setError('')

    if (!id || id < 1) return

    const timeoutId = window.setTimeout(async () => {
      setIsLoading(true)
      try {
        const data = await getUserById(id)
        setUser(data)
      } catch (err) {
        setError(getErrorMessage(err))
      } finally {
        setIsLoading(false)
      }
    }, 350)

    return () => window.clearTimeout(timeoutId)
  }, [userId])

  if (!userId) {
    return (
      <div className="rounded-2xl border border-slate-800 bg-slate-950 p-4 text-sm text-slate-400">
        Enter a User ID to preview the linked account before saving.
      </div>
    )
  }

  if (isLoading) {
    return (
      <div className="rounded-2xl border border-blue-500/30 bg-blue-500/10 p-4 text-sm text-blue-200">
        Checking user #{userId}...
      </div>
    )
  }

  if (error) {
    return (
      <div className="rounded-2xl border border-red-500/30 bg-red-500/10 p-4 text-sm text-red-300">
        {error}
      </div>
    )
  }

  if (!user) return null

  return (
    <div className="rounded-2xl border border-emerald-500/30 bg-emerald-500/10 p-5">
      <div className="flex items-center justify-between gap-4">
        <div>
          <p className="text-xs font-semibold uppercase tracking-wide text-emerald-300">Selected user</p>
          <h3 className="mt-1 text-lg font-bold text-white">{user.username}</h3>
        </div>
        <div className="flex h-12 w-12 items-center justify-center rounded-full bg-slate-800 text-lg font-bold text-white">
          {user.username?.charAt(0)?.toUpperCase() || '?'}
        </div>
      </div>

      <dl className="mt-4 grid gap-3 text-sm sm:grid-cols-2 lg:grid-cols-4">
        <Info label="User ID" value={`#${user.userId}`} />
        <Info label="Username" value={user.username} />
        <Info label="Email" value={user.email} />
        <Info label="Status" value={user.isActive ? 'Active' : 'Inactive'} />
      </dl>
    </div>
  )
}

function Info({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <dt className="text-slate-400">{label}</dt>
      <dd className="mt-1 font-medium text-white">{value || '-'}</dd>
    </div>
  )
}
