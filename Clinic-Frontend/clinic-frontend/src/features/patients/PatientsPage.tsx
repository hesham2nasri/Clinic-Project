import { useEffect, useMemo, useState } from 'react'
import UserPreviewCard from '../../components/UserPreviewCard'
import type { AxiosError } from 'axios'
import {
  createPatient,
  deletePatient,
  getPatients,
  updatePatient,
} from './patients.service'
import type { CreatePatientRequest, Patient } from '../../types/patient'

type PatientFormState = {
  userId: string
  firstName: string
  lastName: string
  gender: string
  dateOfBirth: string
  phone: string
}

const emptyForm: PatientFormState = {
  userId: '',
  firstName: '',
  lastName: '',
  gender: 'Male',
  dateOfBirth: '',
  phone: '',
}

const toForm = (patient: Patient): PatientFormState => ({
  userId: String(patient.userId ?? ''),
  firstName: patient.firstName ?? '',
  lastName: patient.lastName ?? '',
  gender: patient.gender ?? 'Male',
  dateOfBirth: patient.dateOfBirth ? patient.dateOfBirth.substring(0, 10) : '',
  phone: patient.phone ?? '',
})

const getErrorMessage = (error: unknown) => {
  const axiosError = error as AxiosError<string | Record<string, unknown>>
  if (typeof axiosError.response?.data === 'string') return axiosError.response.data
  return 'Something went wrong. Please try again.'
}

export default function PatientsPage() {
  const [patients, setPatients] = useState<Patient[]>([])
  const [form, setForm] = useState<PatientFormState>(emptyForm)
  const [editingPatientId, setEditingPatientId] = useState<number | null>(null)
  const [search, setSearch] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const filteredPatients = useMemo(() => {
    const term = search.trim().toLowerCase()
    if (!term) return patients

    return patients.filter((patient) => {
      const fullName = `${patient.firstName} ${patient.lastName}`.toLowerCase()
      return (
        fullName.includes(term) ||
        patient.phone?.toLowerCase().includes(term) ||
        String(patient.patientId).includes(term)
      )
    })
  }, [patients, search])

  const loadPatients = async () => {
    setIsLoading(true)
    setError('')

    try {
      const data = await getPatients()
      setPatients(data)
    } catch (err) {
      setPatients([])
      setError(getErrorMessage(err))
    } finally {
      setIsLoading(false)
    }
  }

  useEffect(() => {
    void loadPatients()
  }, [])

  const handleChange = (field: keyof PatientFormState, value: string) => {
    setForm((prev) => ({ ...prev, [field]: value }))
  }

  const resetForm = () => {
    setForm(emptyForm)
    setEditingPatientId(null)
  }

  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError('')
    setSuccess('')

    const payload: CreatePatientRequest = {
      userId: Number(form.userId),
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      gender: form.gender,
      dateOfBirth: form.dateOfBirth || null,
      phone: form.phone.trim(),
    }

    if (!payload.userId || !payload.firstName || !payload.lastName || !payload.phone) {
      setError('User ID, first name, last name and phone are required.')
      return
    }

    setIsSaving(true)
    try {
      if (editingPatientId) {
        const { userId: _userId, ...updatePayload } = payload
        await updatePatient(editingPatientId, updatePayload)
        setSuccess('Patient updated successfully.')
      } else {
        await createPatient(payload)
        setSuccess('Patient created successfully.')
      }

      resetForm()
      await loadPatients()
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setIsSaving(false)
    }
  }

  const handleEdit = (patient: Patient) => {
    setEditingPatientId(patient.patientId)
    setForm(toForm(patient))
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  const handleDelete = async (patient: Patient) => {
    const confirmed = window.confirm(`Delete ${patient.firstName} ${patient.lastName}?`)
    if (!confirmed) return

    setError('')
    setSuccess('')

    try {
      await deletePatient(patient.patientId)
      setSuccess('Patient deleted successfully.')
      await loadPatients()
    } catch (err) {
      setError(getErrorMessage(err))
    }
  }

  return (
    <div className="space-y-6">
      <header className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-3xl font-bold text-white">Patients</h1>
          <p className="mt-1 text-slate-400">Create, read, update and delete patients.</p>
        </div>
        <button
          onClick={resetForm}
          className="rounded-xl bg-slate-800 px-4 py-3 text-sm font-semibold text-white hover:bg-slate-700"
        >
          New Patient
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
          {editingPatientId ? `Edit patient #${editingPatientId}` : 'Create patient'}
        </h2>

        <form
          onSubmit={handleSubmit}
          className="mt-5 grid gap-4 md:grid-cols-2 lg:grid-cols-3"
        >
          {!editingPatientId && <div className="md:col-span-2 lg:col-span-3"><UserPreviewCard userId={form.userId} /></div>}
          <Input
            label="User ID"
            value={form.userId}
            onChange={(value) => handleChange('userId', value)}
            type="number"
            disabled={Boolean(editingPatientId)}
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
            label="Phone"
            value={form.phone}
            onChange={(value) => handleChange('phone', value)}
          />

          <div className="flex items-end gap-3 md:col-span-2 lg:col-span-3">
            <button
              disabled={isSaving}
              className="rounded-xl bg-blue-600 px-5 py-3 font-semibold text-white hover:bg-blue-500 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {isSaving
                ? 'Saving...'
                : editingPatientId
                  ? 'Update Patient'
                  : 'Create Patient'}
            </button>
            {editingPatientId && (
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
          <h2 className="text-xl font-semibold text-white">Patients List</h2>
          <input
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Search by name, phone or ID"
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
                <th className="py-3 pr-4">Phone</th>
                <th className="py-3 pr-4">User ID</th>
                <th className="py-3 pr-4 text-right">Actions</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                <tr>
                  <td colSpan={7} className="py-8 text-center text-slate-400">
                    Loading patients...
                  </td>
                </tr>
              ) : filteredPatients.length === 0 ? (
                <tr>
                  <td colSpan={7} className="py-8 text-center text-slate-400">
                    No patients found.
                  </td>
                </tr>
              ) : (
                filteredPatients.map((patient) => (
                  <tr key={patient.patientId} className="border-b border-slate-800/70">
                    <td className="py-4 pr-4 text-slate-300">#{patient.patientId}</td>
                    <td className="py-4 pr-4 font-medium text-white">
                      {patient.firstName} {patient.lastName}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">{patient.gender}</td>
                    <td className="py-4 pr-4 text-slate-300">
                      {patient.dateOfBirth ? patient.dateOfBirth.substring(0, 10) : '-'}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">{patient.phone}</td>
                    <td className="py-4 pr-4 text-slate-300">{patient.userId}</td>
                    <td className="py-4 pr-4">
                      <div className="flex justify-end gap-2">
                        <button
                          onClick={() => handleEdit(patient)}
                          className="rounded-lg bg-slate-800 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-700"
                        >
                          Edit
                        </button>
                        <button
                          onClick={() => void handleDelete(patient)}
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
