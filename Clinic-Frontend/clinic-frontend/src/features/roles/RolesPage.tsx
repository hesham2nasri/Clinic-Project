import { useEffect, useMemo, useState } from 'react'
import type { AxiosError } from 'axios'
import { createRole, deleteRole, getRoles } from './roles.service'
import type { Role } from '../../types/role'

type RoleFormState = {
  name: string
}

const emptyForm: RoleFormState = {
  name: '',
}

const getErrorMessage = (error: unknown) => {
  const axiosError = error as AxiosError<string | Record<string, unknown>>
  if (typeof axiosError.response?.data === 'string') return axiosError.response.data
  return 'Something went wrong. Please try again.'
}

export default function RolesPage() {
  const [roles, setRoles] = useState<Role[]>([])
  const [form, setForm] = useState<RoleFormState>(emptyForm)
  const [search, setSearch] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const filteredRoles = useMemo(() => {
    const term = search.trim().toLowerCase()
    if (!term) return roles

    return roles.filter((role) => {
      return String(role.id).includes(term) || role.name.toLowerCase().includes(term)
    })
  }, [roles, search])

  const loadRoles = async () => {
    setIsLoading(true)
    setError('')

    try {
      const data = await getRoles()
      setRoles(data)
    } catch (err) {
      setRoles([])
      setError(getErrorMessage(err))
    } finally {
      setIsLoading(false)
    }
  }

  useEffect(() => {
    void loadRoles()
  }, [])

  const resetForm = () => {
    setForm(emptyForm)
  }

  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError('')
    setSuccess('')

    const roleName = form.name.trim()
    if (!roleName) {
      setError('Role name is required.')
      return
    }

    setIsSaving(true)

    try {
      await createRole({ id: 0, name: roleName })
      setSuccess('Role created successfully.')
      resetForm()
      await loadRoles()
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setIsSaving(false)
    }
  }

  const handleDelete = async (role: Role) => {
    const confirmed = window.confirm(`Delete role "${role.name}"?`)
    if (!confirmed) return

    setError('')
    setSuccess('')

    try {
      await deleteRole(role.id)
      setSuccess('Role deleted successfully.')
      await loadRoles()
    } catch (err) {
      setError(getErrorMessage(err))
    }
  }

  return (
    <div className="space-y-6">
      <header className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-3xl font-bold text-white">Roles</h1>
          <p className="mt-1 text-slate-400">
            Create, read and delete system roles.
          </p>
        </div>

        <button
          onClick={resetForm}
          className="rounded-xl bg-slate-800 px-4 py-3 text-sm font-semibold text-white hover:bg-slate-700"
        >
          New Role
        </button>
      </header>

      {(error || success) && (
        <div
          className={`rounded-2xl border px-4 py-3 text-sm ${
            error
              ? 'border-red-500/30 bg-red-500/10 text-red-300'
              : 'border-emerald-500/30 bg-emerald-500/10 text-emerald-300'
          }`}
        >
          {error || success}
        </div>
      )}

      <section className="rounded-3xl border border-slate-800 bg-slate-900 p-6 shadow-xl">
        <h2 className="text-xl font-semibold text-white">Create Role</h2>

        <form onSubmit={handleSubmit} className="mt-5 grid gap-4 md:grid-cols-2">
          <Input
            label="Role Name"
            value={form.name}
            onChange={(value) => setForm({ name: value })}
          />

          <div className="flex items-end gap-3">
            <button
              disabled={isSaving}
              className="rounded-xl bg-blue-600 px-5 py-3 font-semibold text-white hover:bg-blue-500 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {isSaving ? 'Saving...' : 'Create Role'}
            </button>
          </div>
        </form>
      </section>

      <section className="rounded-3xl border border-slate-800 bg-slate-900 p-6 shadow-xl">
        <div className="mb-5 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <h2 className="text-xl font-semibold text-white">Roles List</h2>

          <input
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Search by role id or name"
            className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none focus:border-blue-500 sm:max-w-sm"
          />
        </div>

        <div className="overflow-x-auto">
          <table className="w-full min-w-[600px] text-left text-sm">
            <thead className="border-b border-slate-800 text-slate-400">
              <tr>
                <th className="py-3 pr-4">ID</th>
                <th className="py-3 pr-4">Role Name</th>
                <th className="py-3 pr-4 text-right">Actions</th>
              </tr>
            </thead>

            <tbody>
              {isLoading ? (
                <tr>
                  <td colSpan={3} className="py-8 text-center text-slate-400">
                    Loading roles...
                  </td>
                </tr>
              ) : filteredRoles.length === 0 ? (
                <tr>
                  <td colSpan={3} className="py-8 text-center text-slate-400">
                    No roles found.
                  </td>
                </tr>
              ) : (
                filteredRoles.map((role) => (
                  <tr key={role.id} className="border-b border-slate-800/70">
                    <td className="py-4 pr-4 text-slate-300">#{role.id}</td>
                    <td className="py-4 pr-4 text-slate-300">{role.name}</td>
                    <td className="py-4 pr-4">
                      <div className="flex justify-end gap-2">
                        <button
                          onClick={() => void handleDelete(role)}
                          className="rounded-lg bg-red-600 px-3 py-2 text-xs font-semibold text-white hover:bg-red-500"
                        >
                          Delete
                        </button>
                      </div>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </section>
    </div>
  )
}

type InputProps = {
  label: string
  value: string
  onChange: (value: string) => void
  type?: string
  disabled?: boolean
}

function Input({ label, value, onChange, type = 'text', disabled = false }: InputProps) {
  return (
    <label className="block">
      <span className="mb-2 block text-sm font-medium text-slate-300">
        {label}
      </span>
      <input
        type={type}
        value={value}
        disabled={disabled}
        onChange={(event) => onChange(event.target.value)}
        className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none transition focus:border-blue-500 disabled:cursor-not-allowed disabled:opacity-60"
      />
    </label>
  )
}
