import { useEffect, useMemo, useState } from 'react'
import type { AxiosError } from 'axios'
import { getPatients } from '../patients/patients.service'
import { getDoctors } from '../doctors/doctors.service'
import type { Patient } from '../../types/patient'
import type { Doctor } from '../../types/doctor'
import {
  cancelAppointment,
  completeAppointment,
  createAppointment,
  getAppointments,
  updateAppointment,
} from './appointments.service'
import type {
  Appointment,
  AppointmentStatus,
  CreateAppointmentRequest,
} from '../../types/appointment'

type AppointmentFormState = {
  patientID: string
  doctorID: string
  appointmentDate: string
  status: AppointmentStatus
}

const emptyForm: AppointmentFormState = {
  patientID: '',
  doctorID: '',
  appointmentDate: '',
  status: 'Scheduled',
}

const toDateTimeLocal = (value: string) => {
  if (!value) return ''
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return value.substring(0, 16)

  const offset = date.getTimezoneOffset()
  const localDate = new Date(date.getTime() - offset * 60 * 1000)
  return localDate.toISOString().slice(0, 16)
}

const toForm = (appointment: Appointment): AppointmentFormState => ({
  patientID: String(appointment.patientID ?? ''),
  doctorID: String(appointment.doctorID ?? ''),
  appointmentDate: toDateTimeLocal(appointment.appointmentDate),
  status: (appointment.status as AppointmentStatus) || 'Scheduled',
})

const getErrorMessage = (error: unknown) => {
  const axiosError = error as AxiosError<string | Record<string, unknown>>
  if (typeof axiosError.response?.data === 'string') return axiosError.response.data
  return 'Something went wrong. Please try again.'
}

export default function AppointmentsPage() {
  const [appointments, setAppointments] = useState<Appointment[]>([])
  const [patients, setPatients] = useState<Patient[]>([])
  const [doctors, setDoctors] = useState<Doctor[]>([])
  const [form, setForm] = useState<AppointmentFormState>(emptyForm)
  const [editingAppointmentId, setEditingAppointmentId] = useState<number | null>(null)
  const [search, setSearch] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const patientNameById = useMemo(() => {
    return new Map(
      patients.map((patient) => [
        patient.patientId,
        `${patient.firstName} ${patient.lastName}`,
      ]),
    )
  }, [patients])

  const doctorNameById = useMemo(() => {
    return new Map(
      doctors.map((doctor) => [
        doctor.doctorId,
        `${doctor.firstName} ${doctor.lastName}`,
      ]),
    )
  }, [doctors])

  const filteredAppointments = useMemo(() => {
    const term = search.trim().toLowerCase()
    if (!term) return appointments

    return appointments.filter((appointment) => {
      const patientName = patientNameById.get(appointment.patientID) ?? ''
      const doctorName = doctorNameById.get(appointment.doctorID) ?? ''

      return (
        String(appointment.appointmentID).includes(term) ||
        String(appointment.patientID).includes(term) ||
        String(appointment.doctorID).includes(term) ||
        patientName.toLowerCase().includes(term) ||
        doctorName.toLowerCase().includes(term) ||
        appointment.status?.toLowerCase().includes(term)
      )
    })
  }, [appointments, search, patientNameById, doctorNameById])

  const loadAppointments = async () => {
    setIsLoading(true)
    setError('')

    try {
      const data = await getAppointments()
      setAppointments(data)
    } catch (err) {
      setAppointments([])
      setError(getErrorMessage(err))
    } finally {
      setIsLoading(false)
    }
  }

  const loadPatients = async () => {
    const data = await getPatients()
    setPatients(data)
  }

  const loadDoctors = async () => {
    const data = await getDoctors()
    setDoctors(data)
  }

  useEffect(() => {
    void loadAppointments()
    void loadPatients()
    void loadDoctors()
  }, [])

  const handleChange = (field: keyof AppointmentFormState, value: string) => {
    setForm((prev) => ({ ...prev, [field]: value }))
  }

  const resetForm = () => {
    setForm(emptyForm)
    setEditingAppointmentId(null)
  }

  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError('')
    setSuccess('')

    const payload: CreateAppointmentRequest = {
      patientID: Number(form.patientID),
      doctorID: Number(form.doctorID),
      appointmentDate: new Date(form.appointmentDate).toISOString(),
    }

    if (!payload.patientID || !payload.doctorID || !form.appointmentDate) {
      setError('Patient, doctor and appointment date are required.')
      return
    }

    setIsSaving(true)
    try {
      if (editingAppointmentId) {
        await updateAppointment(editingAppointmentId, {
          appointmentDate: payload.appointmentDate,
          status: form.status,
        })
        setSuccess('Appointment updated successfully.')
      } else {
        await createAppointment(payload)
        setSuccess('Appointment created successfully.')
      }

      resetForm()
      await loadAppointments()
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setIsSaving(false)
    }
  }

  const handleEdit = (appointment: Appointment) => {
    setEditingAppointmentId(appointment.appointmentID)
    setForm(toForm(appointment))
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  const handleCancel = async (appointment: Appointment) => {
    const confirmed = window.confirm(`Cancel appointment #${appointment.appointmentID}?`)
    if (!confirmed) return

    setError('')
    setSuccess('')

    try {
      await cancelAppointment(appointment.appointmentID)
      setSuccess('Appointment cancelled successfully.')
      await loadAppointments()
    } catch (err) {
      setError(getErrorMessage(err))
    }
  }

  const handleComplete = async (appointment: Appointment) => {
    const confirmed = window.confirm(
      `Mark appointment #${appointment.appointmentID} as completed?`,
    )
    if (!confirmed) return

    setError('')
    setSuccess('')

    try {
      await completeAppointment(appointment.appointmentID)
      setSuccess('Appointment completed successfully.')
      await loadAppointments()
    } catch (err) {
      setError(getErrorMessage(err))
    }
  }

  return (
    <div className="space-y-6">
      <header className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-3xl font-bold text-white">Appointments</h1>
          <p className="mt-1 text-slate-400">
            Create, read and update appointments, with cancel and complete actions.
          </p>
        </div>
        <button
          onClick={resetForm}
          className="rounded-xl bg-slate-800 px-4 py-3 text-sm font-semibold text-white hover:bg-slate-700"
        >
          New Appointment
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
          {editingAppointmentId
            ? `Edit appointment #${editingAppointmentId}`
            : 'Create appointment'}
        </h2>

        <form
          onSubmit={handleSubmit}
          className="mt-5 grid gap-4 md:grid-cols-2 lg:grid-cols-4"
        >
          <Select
            label="Patient"
            value={form.patientID}
            onChange={(value) => handleChange('patientID', value)}
            disabled={Boolean(editingAppointmentId)}
            options={patients.map((patient) => ({
              value: String(patient.patientId),
              label: `${patient.firstName} ${patient.lastName}`,
            }))}
          />

          <Select
            label="Doctor"
            value={form.doctorID}
            onChange={(value) => handleChange('doctorID', value)}
            disabled={Boolean(editingAppointmentId)}
            options={doctors.map((doctor) => ({
              value: String(doctor.doctorId),
              label: `${doctor.firstName} ${doctor.lastName}`,
            }))}
          />

          <Input
            label="Appointment Date"
            value={form.appointmentDate}
            onChange={(value) => handleChange('appointmentDate', value)}
            type="datetime-local"
          />
          <StatusSelect
            label="Status"
            value={form.status}
            onChange={(value) => handleChange('status', value)}
            disabled={!editingAppointmentId}
          />

          <div className="flex items-end gap-3 md:col-span-2 lg:col-span-4">
            <button
              disabled={isSaving}
              className="rounded-xl bg-blue-600 px-5 py-3 font-semibold text-white hover:bg-blue-500 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {isSaving
                ? 'Saving...'
                : editingAppointmentId
                  ? 'Update Appointment'
                  : 'Create Appointment'}
            </button>
            {editingAppointmentId && (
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
          <h2 className="text-xl font-semibold text-white">Appointments List</h2>
          <input
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Search by appointment, patient, doctor or status"
            className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none focus:border-blue-500 sm:max-w-sm"
          />
        </div>

        <div className="overflow-x-auto">
          <table className="w-full min-w-[900px] text-left text-sm">
            <thead className="border-b border-slate-800 text-slate-400">
              <tr>
                <th className="py-3 pr-4">ID</th>
                <th className="py-3 pr-4">Patient</th>
                <th className="py-3 pr-4">Doctor</th>
                <th className="py-3 pr-4">Appointment Date</th>
                <th className="py-3 pr-4">Status</th>
                <th className="py-3 pr-4 text-right">Actions</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                <tr>
                  <td colSpan={6} className="py-8 text-center text-slate-400">
                    Loading appointments...
                  </td>
                </tr>
              ) : filteredAppointments.length === 0 ? (
                <tr>
                  <td colSpan={6} className="py-8 text-center text-slate-400">
                    No appointments found.
                  </td>
                </tr>
              ) : (
                filteredAppointments.map((appointment) => (
                  <tr
                    key={appointment.appointmentID}
                    className="border-b border-slate-800/70"
                  >
                    <td className="py-4 pr-4 text-slate-300">
                      #{appointment.appointmentID}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">
                      {patientNameById.get(appointment.patientID) ??
                        `Patient #${appointment.patientID}`}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">
                      {doctorNameById.get(appointment.doctorID) ??
                        `Doctor #${appointment.doctorID}`}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">
                      {new Date(appointment.appointmentDate).toLocaleString()}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">{appointment.status}</td>
                    <td className="py-4 pr-4">
                      <div className="flex justify-end gap-2">
                        <button
                          onClick={() => handleEdit(appointment)}
                          className="rounded-lg bg-slate-800 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-700"
                        >
                          Edit
                        </button>
                        <button
                          onClick={() => void handleCancel(appointment)}
                          className="rounded-lg bg-amber-600 px-3 py-2 text-xs font-semibold text-white hover:bg-amber-500"
                        >
                          Cancel
                        </button>
                        <button
                          onClick={() => void handleComplete(appointment)}
                          className="rounded-lg bg-emerald-600 px-3 py-2 text-xs font-semibold text-white hover:bg-emerald-500"
                        >
                          Complete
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
      <span className="mb-2 block text-sm font-medium text-slate-300">{label}</span>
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

function StatusSelect({ label, value, onChange, disabled = false }: InputProps) {
  return (
    <label className="block">
      <span className="mb-2 block text-sm font-medium text-slate-300">{label}</span>
      <select
        value={value}
        disabled={disabled}
        onChange={(event) => onChange(event.target.value)}
        className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none transition focus:border-blue-500 disabled:cursor-not-allowed disabled:opacity-60"
      >
        <option value="Scheduled">Scheduled</option>
        <option value="Cancelled">Cancelled</option>
        <option value="Completed">Completed</option>
      </select>
    </label>
  )
}
