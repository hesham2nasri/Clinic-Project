import { useEffect, useMemo, useState } from 'react'
import UserPreviewCard from '../../components/UserPreviewCard'
import type { AxiosError } from 'axios'
import { createDoctor, deleteDoctor, getDoctors, updateDoctor } from './doctors.service'
import type { CreateDoctorRequest, Doctor } from '../../types/doctor'

type DoctorFormState = {
  userId: string
  firstName: string
  lastName: string
  gender: string
  dateOfBirth: string
  specialization: string
}

const emptyForm: DoctorFormState = {
  userId: '',
  firstName: '',
  lastName: '',
  gender: 'Male',
  dateOfBirth: '',
  specialization: '',
}

const toForm = (doctor: Doctor): DoctorFormState => ({
  userId: String(doctor.userId ?? ''),
  firstName: doctor.firstName ?? '',
  lastName: doctor.lastName ?? '',
  gender: doctor.gender ?? 'Male',
  dateOfBirth: doctor.dateOfBirth ? doctor.dateOfBirth.substring(0, 10) : '',
  specialization: doctor.specialization ?? '',
})

const getErrorMessage = (error: unknown) => {
  const axiosError = error as AxiosError<string | Record<string, unknown>>
  if (typeof axiosError.response?.data === 'string') return axiosError.response.data
  return 'Something went wrong. Please try again.'
}

export default function DoctorsPage() {
  const [doctors, setDoctors] = useState<Doctor[]>([])
  const [form, setForm] = useState<DoctorFormState>(emptyForm)
  const [editingDoctorId, setEditingDoctorId] = useState<number | null>(null)
  const [search, setSearch] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const filteredDoctors = useMemo(() => {
    const term = search.trim().toLowerCase()
    if (!term) return doctors

    return doctors.filter((doctor) => {
      const fullName = `${doctor.firstName} ${doctor.lastName}`.toLowerCase()
      return (
        fullName.includes(term) ||
        doctor.specialization?.toLowerCase().includes(term) ||
        String(doctor.doctorId).includes(term)
      )
    })
  }, [doctors, search])

  const loadDoctors = async () => {
    setIsLoading(true)
    setError('')

    try {
      const data = await getDoctors()
      setDoctors(data)
    } catch (err) {
      setDoctors([])
      setError(getErrorMessage(err))
    } finally {
      setIsLoading(false)
    }
  }

  useEffect(() => {
    void loadDoctors()
  }, [])

  const handleChange = (field: keyof DoctorFormState, value: string) => {
    setForm((prev) => ({ ...prev, [field]: value }))
  }

  const resetForm = () => {
    setForm(emptyForm)
    setEditingDoctorId(null)
  }

  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError('')
    setSuccess('')

    const payload: CreateDoctorRequest = {
      userId: Number(form.userId),
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      gender: form.gender,
      dateOfBirth: form.dateOfBirth || null,
      specialization: form.specialization.trim(),
    }

    if (
      !payload.userId ||
      !payload.firstName ||
      !payload.lastName ||
      !payload.gender ||
      !payload.specialization
    ) {
      setError('User ID, first name, last name, gender and specialization are required.')
      return
    }

    setIsSaving(true)
    try {
      if (editingDoctorId) {
        const { userId: _userId, ...updatePayload } = payload
        await updateDoctor(editingDoctorId, updatePayload)
        setSuccess('Doctor updated successfully.')
      } else {
        await createDoctor(payload)
        setSuccess('Doctor created successfully.')
      }

      resetForm()
      await loadDoctors()
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setIsSaving(false)
    }
  }

  const handleEdit = (doctor: Doctor) => {
    setEditingDoctorId(doctor.doctorId)
    setForm(toForm(doctor))
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  const handleDelete = async (doctor: Doctor) => {
    const confirmed = window.confirm(`Delete Dr. ${doctor.firstName} ${doctor.lastName}?`)
    if (!confirmed) return

    setError('')
    setSuccess('')

    try {
      await deleteDoctor(doctor.doctorId)
      setSuccess('Doctor deleted successfully.')
      await loadDoctors()
    } catch (err) {
      setError(getErrorMessage(err))
    }
  }

  return (
    <div className="space-y-6">
      <header className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-3xl font-bold text-white">Doctors</h1>
          <p className="mt-1 text-slate-400">Create, read, update and delete doctors.</p>
        </div>
        <button
          onClick={resetForm}
          className="rounded-xl bg-slate-800 px-4 py-3 text-sm font-semibold text-white hover:bg-slate-700"
        >
          New Doctor
        </button>
      </header>

      {(error || success) && (
        <div
          className={`rounded-2xl border px-4 py-3 text-sm ${error ? 'border-red-500/30 bg-red-500/10 text-red-300' : 'border-emerald-500/30 bg-emerald-500/10 text-emerald-300'}`}
        >
          {error || success}
        </div>
      )}

      <section className="rounded-3xl border border-slate-800 bg-slate-900 p-6 shadow-xl">
        <h2 className="text-xl font-semibold text-white">
          {editingDoctorId ? `Edit doctor #${editingDoctorId}` : 'Create doctor'}
        </h2>

        <form
          onSubmit={handleSubmit}
          className="mt-5 grid gap-4 md:grid-cols-2 lg:grid-cols-3"
        >
          {!editingDoctorId && <div className="md:col-span-2 lg:col-span-3"><UserPreviewCard userId={form.userId} /></div>}
          <Input
            label="User ID"
            value={form.userId}
            onChange={(value) => handleChange('userId', value)}
            type="number"
            disabled={Boolean(editingDoctorId)}
          />
          <Input
            label="First Name"
            value={form.firstName}
            onChange={(value) => handleChange('firstName', value)}
          />
          <Input
            label="Last Name"
            value={form.lastName}
            onChange={(value) => handleChange('lastName', value)}
          />
          <Select
            label="Gender"
            value={form.gender}
            onChange={(value) => handleChange('gender', value)}
          />
          <Input
            label="Date of Birth"
            value={form.dateOfBirth}
            onChange={(value) => handleChange('dateOfBirth', value)}
            type="date"
          />
          <Input
            label="Specialization"
            value={form.specialization}
            onChange={(value) => handleChange('specialization', value)}
          />

          <div className="flex items-end gap-3 md:col-span-2 lg:col-span-3">
            <button
              disabled={isSaving}
              className="rounded-xl bg-blue-600 px-5 py-3 font-semibold text-white hover:bg-blue-500 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {isSaving
                ? 'Saving...'
                : editingDoctorId
                  ? 'Update Doctor'
                  : 'Create Doctor'}
            </button>
            {editingDoctorId && (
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
          <h2 className="text-xl font-semibold text-white">Doctors List</h2>
          <input
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Search by name, specialization or ID"
            className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none focus:border-blue-500 sm:max-w-sm"
          />
        </div>

        <div className="overflow-x-auto">
          <table className="w-full min-w-[800px] text-left text-sm">
            <thead className="border-b border-slate-800 text-slate-400">
              <tr>
                <th className="py-3 pr-4">ID</th>
                <th className="py-3 pr-4">Name</th>
                <th className="py-3 pr-4">Gender</th>
                <th className="py-3 pr-4">Date of Birth</th>
                <th className="py-3 pr-4">Specialization</th>
                <th className="py-3 pr-4">User ID</th>
                <th className="py-3 pr-4 text-right">Actions</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                <tr>
                  <td colSpan={7} className="py-8 text-center text-slate-400">
                    Loading doctors...
                  </td>
                </tr>
              ) : filteredDoctors.length === 0 ? (
                <tr>
                  <td colSpan={7} className="py-8 text-center text-slate-400">
                    No doctors found.
                  </td>
                </tr>
              ) : (
                filteredDoctors.map((doctor) => (
                  <tr key={doctor.doctorId} className="border-b border-slate-800/70">
                    <td className="py-4 pr-4 text-slate-300">#{doctor.doctorId}</td>
                    <td className="py-4 pr-4 font-medium text-white">
                      Dr. {doctor.firstName} {doctor.lastName}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">{doctor.gender}</td>
                    <td className="py-4 pr-4 text-slate-300">
                      {doctor.dateOfBirth ? doctor.dateOfBirth.substring(0, 10) : '-'}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">{doctor.specialization}</td>
                    <td className="py-4 pr-4 text-slate-300">{doctor.userId}</td>
                    <td className="py-4 pr-4">
                      <div className="flex justify-end gap-2">
                        <button
                          onClick={() => handleEdit(doctor)}
                          className="rounded-lg bg-slate-800 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-700"
                        >
                          Edit
                        </button>
                        <button
                          onClick={() => void handleDelete(doctor)}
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
      <span className="mb-2 block text-sm font-medium text-slate-300">{label}</span>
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

function Select({
  label,
  value,
  onChange,
}: Pick<InputProps, 'label' | 'value' | 'onChange'>) {
  return (
    <label className="block">
      <span className="mb-2 block text-sm font-medium text-slate-300">{label}</span>
      <select
        value={value}
        onChange={(event) => onChange(event.target.value)}
        className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none transition focus:border-blue-500"
      >
        <option value="Male">Male</option>
        <option value="Female">Female</option>
      </select>
    </label>
  )
}
