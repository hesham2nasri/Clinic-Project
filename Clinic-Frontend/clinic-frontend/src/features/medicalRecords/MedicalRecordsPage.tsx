import { useEffect, useMemo, useState } from 'react'
import type { AxiosError } from 'axios'
import { getAppointmentById } from '../appointments/appointments.service'
import EntityPreviewCard from '../../components/EntityPreviewCard'
import {
  createMedicalRecord,
  getMedicalRecords,
  updateMedicalRecord,
} from './medicalRecords.service'
import type { CreateMedicalRecordRequest, MedicalRecord } from '../../types/medicalRecord'

type FormState = {
  appointmentID: string
  visitDescription: string
  diagnosis: string
  additionalNotes: string
}
const emptyForm: FormState = {
  appointmentID: '',
  visitDescription: '',
  diagnosis: '',
  additionalNotes: '',
}

const toForm = (record: MedicalRecord): FormState => ({
  appointmentID: String(record.appointmentID ?? ''),
  visitDescription: record.visitDescription ?? '',
  diagnosis: record.diagnosis ?? '',
  additionalNotes: record.additionalNotes ?? '',
})

const getErrorMessage = (error: unknown) => {
  const axiosError = error as AxiosError<string | Record<string, unknown>>
  if (typeof axiosError.response?.data === 'string') return axiosError.response.data
  return 'Something went wrong. Please try again.'
}

export default function MedicalRecordsPage() {
  const [records, setRecords] = useState<MedicalRecord[]>([])
  const [form, setForm] = useState<FormState>(emptyForm)
  const [editingId, setEditingId] = useState<number | null>(null)
  const [search, setSearch] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const filteredRecords = useMemo(() => {
    const term = search.trim().toLowerCase()
    if (!term) return records
    return records.filter(
      (record) =>
        String(record.medicalRecordID).includes(term) ||
        String(record.appointmentID).includes(term) ||
        record.visitDescription?.toLowerCase().includes(term) ||
        record.diagnosis?.toLowerCase().includes(term),
    )
  }, [records, search])

  const loadRecords = async () => {
    setIsLoading(true)
    setError('')
    try {
      setRecords(await getMedicalRecords())
    } catch (err) {
      setRecords([])
      setError(getErrorMessage(err))
    } finally {
      setIsLoading(false)
    }
  }

  useEffect(() => {
    void loadRecords()
  }, [])

  const handleChange = (field: keyof FormState, value: string) =>
    setForm((prev) => ({ ...prev, [field]: value }))
  const resetForm = () => {
    setForm(emptyForm)
    setEditingId(null)
  }

  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError('')
    setSuccess('')
    const payload: CreateMedicalRecordRequest = {
      appointmentID: Number(form.appointmentID),
      visitDescription: form.visitDescription.trim(),
      diagnosis: form.diagnosis.trim(),
      additionalNotes: form.additionalNotes.trim(),
    }
    if (!payload.appointmentID || !payload.visitDescription || !payload.diagnosis) {
      setError('Appointment ID, visit description and diagnosis are required.')
      return
    }
    setIsSaving(true)
    try {
      if (editingId) {
        const { appointmentID: _appointmentID, ...updatePayload } = payload
        await updateMedicalRecord(editingId, updatePayload)
        setSuccess('Medical record updated successfully.')
      } else {
        await createMedicalRecord(payload)
        setSuccess('Medical record created successfully.')
      }
      resetForm()
      await loadRecords()
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setIsSaving(false)
    }
  }

  const handleEdit = (record: MedicalRecord) => {
    setEditingId(record.medicalRecordID)
    setForm(toForm(record))
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Medical Records"
        description="Create, read and update medical records."
        buttonLabel="New Medical Record"
        onReset={resetForm}
      />
      <Alert error={error} success={success} />
      <section className="rounded-3xl border border-slate-800 bg-slate-900 p-6 shadow-xl">
        <h2 className="text-xl font-semibold text-white">
          {editingId ? `Edit medical record #${editingId}` : 'Create medical record'}
        </h2>
        <form onSubmit={handleSubmit} className="mt-5 grid gap-4 md:grid-cols-2">
          <Input
            label="Appointment ID"
            value={form.appointmentID}
            onChange={(value) => handleChange('appointmentID', value)}
            type="number"
            disabled={Boolean(editingId)}
          />
          {!editingId && (
            <EntityPreviewCard
              id={form.appointmentID}
              entityName="Appointment"
              title="Selected appointment"
              loadEntity={getAppointmentById}
              getHeading={(appointment) => `Appointment #${appointment.appointmentID}`}
              getFields={(appointment) => [
                { label: 'Appointment ID', value: `#${appointment.appointmentID}` },
                { label: 'Patient ID', value: `#${appointment.patientID}` },
                { label: 'Doctor ID', value: `#${appointment.doctorID}` },
                {
                  label: 'Date',
                  value: appointment.appointmentDate?.substring(0, 16).replace('T', ' '),
                },
                { label: 'Status', value: appointment.status },
              ]}
            />
          )}
          <Input
            label="Diagnosis"
            value={form.diagnosis}
            onChange={(value) => handleChange('diagnosis', value)}
          />
          <TextArea
            label="Visit Description"
            value={form.visitDescription}
            onChange={(value) => handleChange('visitDescription', value)}
          />
          <TextArea
            label="Additional Notes"
            value={form.additionalNotes}
            onChange={(value) => handleChange('additionalNotes', value)}
          />
          <FormActions
            isSaving={isSaving}
            editing={Boolean(editingId)}
            saveText="Medical Record"
            onCancel={resetForm}
          />
        </form>
      </section>
      <section className="rounded-3xl border border-slate-800 bg-slate-900 p-6 shadow-xl">
        <ListHeader
          title="Medical Records List"
          search={search}
          setSearch={setSearch}
          placeholder="Search by ID, appointment or diagnosis"
        />
        <div className="overflow-x-auto">
          <table className="w-full min-w-[900px] text-left text-sm">
            <thead className="border-b border-slate-800 text-slate-400">
              <tr>
                <th className="py-3 pr-4">ID</th>
                <th className="py-3 pr-4">Appointment</th>
                <th className="py-3 pr-4">Diagnosis</th>
                <th className="py-3 pr-4">Visit Description</th>
                <th className="py-3 pr-4">Notes</th>
                <th className="py-3 pr-4 text-right">Actions</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                <EmptyRow colSpan={6} text="Loading medical records..." />
              ) : filteredRecords.length === 0 ? (
                <EmptyRow colSpan={6} text="No medical records found." />
              ) : (
                filteredRecords.map((record) => (
                  <tr
                    key={record.medicalRecordID}
                    className="border-b border-slate-800/70"
                  >
                    <td className="py-4 pr-4 text-slate-300">
                      #{record.medicalRecordID}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">#{record.appointmentID}</td>
                    <td className="py-4 pr-4 font-medium text-white">
                      {record.diagnosis}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">
                      {record.visitDescription}
                    </td>
                    <td className="py-4 pr-4 text-slate-300">
                      {record.additionalNotes || '-'}
                    </td>
                    <td className="py-4 pr-4">
                      <div className="flex justify-end">
                        <button
                          onClick={() => handleEdit(record)}
                          className="rounded-lg bg-slate-800 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-700"
                        >
                          Edit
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
function TextArea({ label, value, onChange }: InputProps) {
  return (
    <label className="block">
      <span className="mb-2 block text-sm font-medium text-slate-300">{label}</span>
      <textarea
        value={value}
        onChange={(event) => onChange(event.target.value)}
        className="min-h-[112px] w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none transition focus:border-blue-500"
      />
    </label>
  )
}
function PageHeader({
  title,
  description,
  buttonLabel,
  onReset,
}: {
  title: string
  description: string
  buttonLabel: string
  onReset: () => void
}) {
  return (
    <header className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
      <div>
        <h1 className="text-3xl font-bold text-white">{title}</h1>
        <p className="mt-1 text-slate-400">{description}</p>
      </div>
      <button
        onClick={onReset}
        className="rounded-xl bg-slate-800 px-4 py-3 text-sm font-semibold text-white hover:bg-slate-700"
      >
        {buttonLabel}
      </button>
    </header>
  )
}
function Alert({ error, success }: { error: string; success: string }) {
  return error || success ? (
    <div
      className={`rounded-2xl border px-4 py-3 text-sm ${error ? 'border-red-500/30 bg-red-500/10 text-red-300' : 'border-emerald-500/30 bg-emerald-500/10 text-emerald-300'}`}
    >
      {error || success}
    </div>
  ) : null
}
function FormActions({
  isSaving,
  editing,
  saveText,
  onCancel,
}: {
  isSaving: boolean
  editing: boolean
  saveText: string
  onCancel: () => void
}) {
  return (
    <div className="flex items-end gap-3 md:col-span-2">
      <button
        disabled={isSaving}
        className="rounded-xl bg-blue-600 px-5 py-3 font-semibold text-white hover:bg-blue-500 disabled:cursor-not-allowed disabled:opacity-60"
      >
        {isSaving ? 'Saving...' : editing ? `Update ${saveText}` : `Create ${saveText}`}
      </button>
      {editing && (
        <button
          type="button"
          onClick={onCancel}
          className="rounded-xl border border-slate-700 px-5 py-3 font-semibold text-slate-200 hover:bg-slate-800"
        >
          Cancel
        </button>
      )}
    </div>
  )
}
function ListHeader({
  title,
  search,
  setSearch,
  placeholder,
}: {
  title: string
  search: string
  setSearch: (value: string) => void
  placeholder: string
}) {
  return (
    <div className="mb-5 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
      <h2 className="text-xl font-semibold text-white">{title}</h2>
      <input
        value={search}
        onChange={(event) => setSearch(event.target.value)}
        placeholder={placeholder}
        className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none focus:border-blue-500 sm:max-w-sm"
      />
    </div>
  )
}
function EmptyRow({ colSpan, text }: { colSpan: number; text: string }) {
  return (
    <tr>
      <td colSpan={colSpan} className="py-8 text-center text-slate-400">
        {text}
      </td>
    </tr>
  )
}
