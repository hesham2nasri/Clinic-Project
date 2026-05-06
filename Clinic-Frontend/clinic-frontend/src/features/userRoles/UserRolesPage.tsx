import { useEffect, useMemo, useState } from 'react'
import type { AxiosError } from 'axios'
import { getUsers } from '../users/users.service'
import { getRoles } from '../roles/roles.service'
import { addRoleToUser, deleteUserRole, getUserRoles } from './userRoles.service'
import type { User } from '../../types/user'
import type { Role } from '../../types/role'
import type { UserRole } from '../../types/userRole'

type UserRoleFormState = {
  userID: string
  roleID: string
}

const emptyForm: UserRoleFormState = {
  userID: '',
  roleID: '',
}

const getErrorMessage = (error: unknown) => {
  const axiosError = error as AxiosError<string | Record<string, unknown>>
  if (typeof axiosError.response?.data === 'string') return axiosError.response.data
  return 'Something went wrong. Please try again.'
}

export default function UserRolesPage() {
  const [userRoles, setUserRoles] = useState<UserRole[]>([])
  const [users, setUsers] = useState<User[]>([])
  const [roles, setRoles] = useState<Role[]>([])
  const [form, setForm] = useState<UserRoleFormState>(emptyForm)
  const [editingAssignment, setEditingAssignment] = useState<UserRole | null>(null)
  const [search, setSearch] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const userNameById = useMemo(() => {
    return new Map(users.map((user) => [user.userId, `${user.username} (${user.email})`]))
  }, [users])

  const filteredUserRoles = useMemo(() => {
    const term = search.trim().toLowerCase()
    if (!term) return userRoles

    return userRoles.filter((item) => {
      const userName = userNameById.get(item.userID) ?? ''

      return (
        String(item.userID).includes(term) ||
        String(item.roleID).includes(term) ||
        item.roleName.toLowerCase().includes(term) ||
        userName.toLowerCase().includes(term)
      )
    })
  }, [userRoles, search, userNameById])

  const loadPageData = async () => {
    setIsLoading(true)
    setError('')

    try {
      const [assignments, usersData, rolesData] = await Promise.all([
        getUserRoles(),
        getUsers(),
        getRoles(),
      ])

      setUserRoles(assignments)
      setUsers(usersData)
      setRoles(rolesData)
    } catch (err) {
      setUserRoles([])
      setError(getErrorMessage(err))
    } finally {
      setIsLoading(false)
    }
  }

  useEffect(() => {
    void loadPageData()
  }, [])

  const handleChange = (field: keyof UserRoleFormState, value: string) => {
    setForm((prev) => ({ ...prev, [field]: value }))
  }

  const resetForm = () => {
    setForm(emptyForm)
    setEditingAssignment(null)
  }

  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError('')
    setSuccess('')

    const userID = Number(form.userID)
    const roleID = Number(form.roleID)

    if (!userID || !roleID) {
      setError('User and role are required.')
      return
    }

    setIsSaving(true)

    try {
      if (editingAssignment) {
        await deleteUserRole(editingAssignment.userID, editingAssignment.roleID)
        await addRoleToUser({ userID, roleID })
        setSuccess('User role updated successfully.')
      } else {
        await addRoleToUser({ userID, roleID })
        setSuccess('Role assigned to user successfully.')
      }

      resetForm()
      await loadPageData()
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setIsSaving(false)
    }
  }

  const handleEdit = (assignment: UserRole) => {
    setEditingAssignment(assignment)
    setForm({
      userID: String(assignment.userID),
      roleID: String(assignment.roleID),
    })
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  const handleDelete = async (assignment: UserRole) => {
    const userLabel = userNameById.get(assignment.userID) ?? `User #${assignment.userID}`
    const confirmed = window.confirm(`Remove role "${assignment.roleName}" from ${userLabel}?`)
    if (!confirmed) return

    setError('')
    setSuccess('')

    try {
      await deleteUserRole(assignment.userID, assignment.roleID)
      setSuccess('Role removed from user successfully.')
      await loadPageData()
    } catch (err) {
      setError(getErrorMessage(err))
    }
  }

  return (
    <div className="space-y-6">
      <header className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-3xl font-bold text-white">User Roles</h1>
          <p className="mt-1 text-slate-400">
            Assign, update and remove roles for users.
          </p>
        </div>

        <button
          onClick={resetForm}
          className="rounded-xl bg-slate-800 px-4 py-3 text-sm font-semibold text-white hover:bg-slate-700"
        >
          New Assignment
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
        <h2 className="text-xl font-semibold text-white">
          {editingAssignment ? 'Edit User Role' : 'Assign Role To User'}
        </h2>

        <form onSubmit={handleSubmit} className="mt-5 grid gap-4 md:grid-cols-2 lg:grid-cols-3">
          <Select
            label="User"
            value={form.userID}
            onChange={(value) => handleChange('userID', value)}
            options={users.map((user) => ({
              value: String(user.userId),
              label: `${user.username} (${user.email})`,
            }))}
          />

          <Select
            label="Role"
            value={form.roleID}
            onChange={(value) => handleChange('roleID', value)}
            options={roles.map((role) => ({
              value: String(role.id),
              label: role.name,
            }))}
          />

          <div className="flex items-end gap-3">
            <button
              disabled={isSaving}
              className="rounded-xl bg-blue-600 px-5 py-3 font-semibold text-white hover:bg-blue-500 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {isSaving
                ? 'Saving...'
                : editingAssignment
                  ? 'Update Assignment'
                  : 'Assign Role'}
            </button>

            {editingAssignment && (
              <button
                type="button"
                onClick={resetForm}
                className="rounded-xl border border-slate-700 px-5 py-3 font-semibold text-slate-200 hover:bg-slate-800"
              >
                Cancel
              </button>
            )}
          </div>
        </form>
      </section>

      <section className="rounded-3xl border border-slate-800 bg-slate-900 p-6 shadow-xl">
        <div className="mb-5 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <h2 className="text-xl font-semibold text-white">User Roles List</h2>

          <input
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Search by user, role or id"
            className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none focus:border-blue-500 sm:max-w-sm"
          />
        </div>

        <div className="overflow-x-auto">
          <table className="w-full min-w-[800px] text-left text-sm">
            <thead className="border-b border-slate-800 text-slate-400">
              <tr>
                <th className="py-3 pr-4">User</th>
                <th className="py-3 pr-4">Role</th>
                <th className="py-3 pr-4">User ID</th>
                <th className="py-3 pr-4">Role ID</th>
                <th className="py-3 pr-4 text-right">Actions</th>
              </tr>
            </thead>

            <tbody>
              {isLoading ? (
                <tr>
                  <td colSpan={5} className="py-8 text-center text-slate-400">
                    Loading user roles...
                  </td>
                </tr>
              ) : filteredUserRoles.length === 0 ? (
                <tr>
                  <td colSpan={5} className="py-8 text-center text-slate-400">
                    No user roles found.
                  </td>
                </tr>
              ) : (
                filteredUserRoles.map((assignment) => (
                  <tr
                    key={`${assignment.userID}-${assignment.roleID}`}
                    className="border-b border-slate-800/70"
                  >
                    <td className="py-4 pr-4 text-slate-300">
                      {userNameById.get(assignment.userID) ?? `User #${assignment.userID}`}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">{assignment.roleName}</td>
                    <td className="py-4 pr-4 text-slate-300">#{assignment.userID}</td>
                    <td className="py-4 pr-4 text-slate-300">#{assignment.roleID}</td>
                    <td className="py-4 pr-4">
                      <div className="flex justify-end gap-2">
                        <button
                          onClick={() => handleEdit(assignment)}
                          className="rounded-lg bg-slate-800 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-700"
                        >
                          Edit
                        </button>

                        <button
                          onClick={() => void handleDelete(assignment)}
                          className="rounded-lg bg-red-600 px-3 py-2 text-xs font-semibold text-white hover:bg-red-500"
                        >
                          Remove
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

type SelectProps = {
  label: string
  value: string
  onChange: (value: string) => void
  options: {
    value: string
    label: string
  }[]
  disabled?: boolean
}

function Select({ label, value, onChange, options, disabled = false }: SelectProps) {
  return (
    <label className="block">
      <span className="mb-2 block text-sm font-medium text-slate-300">
        {label}
      </span>
      <select
        value={value}
        disabled={disabled}
        onChange={(event) => onChange(event.target.value)}
        className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none transition focus:border-blue-500 disabled:cursor-not-allowed disabled:opacity-60"
      >
        <option value="">Select {label}</option>

        {options.map((option) => (
          <option key={option.value} value={option.value}>
            {option.label}
          </option>
        ))}
      </select>
    </label>
  )
}
