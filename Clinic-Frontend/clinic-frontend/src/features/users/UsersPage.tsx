import { useEffect, useMemo, useState } from 'react'
import type { AxiosError } from 'axios'
import { changeUserPassword, createUser, deleteUser, getUsers, updateUser } from './users.service'
import type { CreateUserRequest, User } from '../../types/user'

type FormState = { username: string; email: string; password: string; isActive: string; newPassword: string }
const emptyForm: FormState = { username: '', email: '', password: '', isActive: 'true', newPassword: '' }
const toForm = (u: User): FormState => ({ username: u.username ?? '', email: u.email ?? '', password: '', isActive: String(Boolean(u.isActive)), newPassword: '' })
const getErrorMessage = (error: unknown) => { const axiosError = error as AxiosError<string | Record<string, unknown>>; if (typeof axiosError.response?.data === 'string') return axiosError.response.data; return 'Something went wrong. Please try again.' }

export default function UsersPage() {
  const [users, setUsers] = useState<User[]>([])
  const [form, setForm] = useState<FormState>(emptyForm)
  const [editingId, setEditingId] = useState<number | null>(null)
  const [search, setSearch] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const filteredUsers = useMemo(() => { const term = search.trim().toLowerCase(); if (!term) return users; return users.filter((u) => String(u.userId).includes(term) || u.username?.toLowerCase().includes(term) || u.email?.toLowerCase().includes(term) || String(u.isActive).includes(term)) }, [users, search])
  const loadUsers = async () => { setIsLoading(true); setError(''); try { setUsers(await getUsers()) } catch (err) { setUsers([]); setError(getErrorMessage(err)) } finally { setIsLoading(false) } }
  useEffect(() => { void loadUsers() }, [])
  const handleChange = (field: keyof FormState, value: string) => setForm((prev) => ({ ...prev, [field]: value }))
  const resetForm = () => { setForm(emptyForm); setEditingId(null) }

  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault(); setError(''); setSuccess('')
    if (!form.username.trim() || !form.email.trim()) { setError('Username and email are required.'); return }
    if (!editingId && !form.password.trim()) { setError('Password is required when creating a user.'); return }
    const createPayload: CreateUserRequest = { username: form.username.trim(), email: form.email.trim(), password: form.password }
    setIsSaving(true)
    try {
      if (editingId) {
        await updateUser(editingId, { username: form.username.trim(), email: form.email.trim(), isActive: form.isActive === 'true' })
        if (form.newPassword.trim()) await changeUserPassword(editingId, { newPassword: form.newPassword.trim() })
        setSuccess(form.newPassword.trim() ? 'User updated and password changed successfully.' : 'User updated successfully.')
      } else {
        await createUser(createPayload)
        setSuccess('User created successfully.')
      }
      resetForm(); await loadUsers()
    } catch (err) { setError(getErrorMessage(err)) } finally { setIsSaving(false) }
  }

  const handleEdit = (u: User) => { setEditingId(u.userId); setForm(toForm(u)); window.scrollTo({ top: 0, behavior: 'smooth' }) }
  const handleDelete = async (u: User) => { if (!window.confirm(`Delete user ${u.username}?`)) return; setError(''); setSuccess(''); try { await deleteUser(u.userId); setSuccess('User deleted successfully.'); await loadUsers() } catch (err) { setError(getErrorMessage(err)) } }

  return <div className="space-y-6">
    <header className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between"><div><h1 className="text-3xl font-bold text-white">Users CRUD</h1><p className="mt-1 text-slate-400">Create, read, update, delete users and change passwords.</p></div><button onClick={resetForm} className="rounded-xl bg-slate-800 px-4 py-3 text-sm font-semibold text-white hover:bg-slate-700">New User</button></header>
    {(error || success) && <div className={`rounded-2xl border px-4 py-3 text-sm ${error ? 'border-red-500/30 bg-red-500/10 text-red-300' : 'border-emerald-500/30 bg-emerald-500/10 text-emerald-300'}`}>{error || success}</div>}
    <section className="rounded-3xl border border-slate-800 bg-slate-900 p-6 shadow-xl"><h2 className="text-xl font-semibold text-white">{editingId ? `Edit user #${editingId}` : 'Create user'}</h2><form onSubmit={handleSubmit} className="mt-5 grid gap-4 md:grid-cols-2 lg:grid-cols-4">
      <Input label="Username" value={form.username} onChange={(value) => handleChange('username', value)} />
      <Input label="Email" value={form.email} onChange={(value) => handleChange('email', value)} type="email" />
      {!editingId && <Input label="Password" value={form.password} onChange={(value) => handleChange('password', value)} type="password" />}
      {editingId && <Select label="Active" value={form.isActive} onChange={(value) => handleChange('isActive', value)} />}
      {editingId && <Input label="New Password (optional)" value={form.newPassword} onChange={(value) => handleChange('newPassword', value)} type="password" />}
      <div className="flex items-end gap-3 md:col-span-2 lg:col-span-4"><button disabled={isSaving} className="rounded-xl bg-blue-600 px-5 py-3 font-semibold text-white hover:bg-blue-500 disabled:cursor-not-allowed disabled:opacity-60">{isSaving ? 'Saving...' : editingId ? 'Update User' : 'Create User'}</button>{editingId && <button type="button" onClick={resetForm} className="rounded-xl border border-slate-700 px-5 py-3 font-semibold text-slate-200 hover:bg-slate-800">Cancel</button>}</div>
    </form></section>
    <section className="rounded-3xl border border-slate-800 bg-slate-900 p-6 shadow-xl"><div className="mb-5 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between"><h2 className="text-xl font-semibold text-white">Users List</h2><input value={search} onChange={(event) => setSearch(event.target.value)} placeholder="Search by username, email or ID" className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none focus:border-blue-500 sm:max-w-sm" /></div><div className="overflow-x-auto"><table className="w-full min-w-[800px] text-left text-sm"><thead className="border-b border-slate-800 text-slate-400"><tr><th className="py-3 pr-4">ID</th><th className="py-3 pr-4">Username</th><th className="py-3 pr-4">Email</th><th className="py-3 pr-4">Active</th><th className="py-3 pr-4 text-right">Actions</th></tr></thead><tbody>{isLoading ? <EmptyRow colSpan={5} text="Loading users..." /> : filteredUsers.length === 0 ? <EmptyRow colSpan={5} text="No users found." /> : filteredUsers.map((u) => <tr key={u.userId} className="border-b border-slate-800/70"><td className="py-4 pr-4 text-slate-300">#{u.userId}</td><td className="py-4 pr-4 font-medium text-white">{u.username}</td><td className="py-4 pr-4 text-slate-300">{u.email}</td><td className="py-4 pr-4"><span className={`rounded-full px-3 py-1 text-xs font-semibold ${u.isActive ? 'bg-emerald-500/10 text-emerald-300' : 'bg-red-500/10 text-red-300'}`}>{u.isActive ? 'Active' : 'Inactive'}</span></td><td className="py-4 pr-4"><div className="flex justify-end gap-2"><button onClick={() => handleEdit(u)} className="rounded-lg bg-slate-800 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-700">Edit</button><button onClick={() => void handleDelete(u)} className="rounded-lg bg-red-600 px-3 py-2 text-xs font-semibold text-white hover:bg-red-500">Delete</button></div></td></tr>)}</tbody></table></div></section>
  </div>
}

type InputProps = { label: string; value: string; onChange: (value: string) => void; type?: string }
function Input({ label, value, onChange, type = 'text' }: InputProps) { return <label className="block"><span className="mb-2 block text-sm font-medium text-slate-300">{label}</span><input type={type} value={value} onChange={(event) => onChange(event.target.value)} className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none transition focus:border-blue-500" /></label> }
function Select({ label, value, onChange }: InputProps) { return <label className="block"><span className="mb-2 block text-sm font-medium text-slate-300">{label}</span><select value={value} onChange={(event) => onChange(event.target.value)} className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none transition focus:border-blue-500"><option value="true">Active</option><option value="false">Inactive</option></select></label> }
function EmptyRow({ colSpan, text }: { colSpan: number; text: string }) { return <tr><td colSpan={colSpan} className="py-8 text-center text-slate-400">{text}</td></tr> }
