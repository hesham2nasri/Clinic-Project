import { useEffect, useMemo, useState } from 'react'
import type { AxiosError } from 'axios'
import { getAppointmentById } from '../appointments/appointments.service'
import EntityPreviewCard from '../../components/EntityPreviewCard'
import {
  createPayment,
  deletePayment,
  getPayments,
  updatePayment,
} from './payments.service'
import type { CreatePaymentRequest, Payment } from '../../types/payment'

type FormState = {
  appointmentID: string
  paymentDate: string
  amount: string
  paymentMethod: string
}
const emptyForm: FormState = {
  appointmentID: '',
  paymentDate: '',
  amount: '',
  paymentMethod: 'Cash',
}
const toDateTimeLocal = (value: string) => {
  if (!value) return ''
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return value.substring(0, 16)
  const offset = date.getTimezoneOffset()
  return new Date(date.getTime() - offset * 60 * 1000).toISOString().slice(0, 16)
}
const toForm = (p: Payment): FormState => ({
  appointmentID: String(p.appointmentID ?? ''),
  paymentDate: toDateTimeLocal(p.paymentDate),
  amount: String(p.amount ?? ''),
  paymentMethod: p.paymentMethod ?? 'Cash',
})
const getErrorMessage = (error: unknown) => {
  const axiosError = error as AxiosError<string | Record<string, unknown>>
  if (typeof axiosError.response?.data === 'string') return axiosError.response.data
  return 'Something went wrong. Please try again.'
}

export default function PaymentsPage() {
  const [payments, setPayments] = useState<Payment[]>([])
  const [form, setForm] = useState<FormState>(emptyForm)
  const [editingId, setEditingId] = useState<number | null>(null)
  const [search, setSearch] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const filteredPayments = useMemo(() => {
    const term = search.trim().toLowerCase()
    if (!term) return payments
    return payments.filter(
      (p) =>
        String(p.paymentID).includes(term) ||
        String(p.appointmentID).includes(term) ||
        p.paymentMethod?.toLowerCase().includes(term) ||
        String(p.amount).includes(term),
    )
  }, [payments, search])
  const loadPayments = async () => {
    setIsLoading(true)
    setError('')
    try {
      setPayments(await getPayments())
    } catch (err) {
      setPayments([])
      setError(getErrorMessage(err))
    } finally {
      setIsLoading(false)
    }
  }
  useEffect(() => {
    void loadPayments()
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
    const payload: CreatePaymentRequest = {
      appointmentID: Number(form.appointmentID),
      paymentDate: form.paymentDate ? new Date(form.paymentDate).toISOString() : '',
      amount: Number(form.amount),
      paymentMethod: form.paymentMethod.trim(),
    }
    if (
      !payload.appointmentID ||
      !payload.paymentDate ||
      !payload.amount ||
      !payload.paymentMethod
    ) {
      setError('Appointment ID, payment date, amount and payment method are required.')
      return
    }
    setIsSaving(true)
    try {
      if (editingId) {
        await updatePayment(editingId, payload)
        setSuccess('Payment updated successfully.')
      } else {
        await createPayment(payload)
        setSuccess('Payment created successfully.')
      }
      resetForm()
      await loadPayments()
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setIsSaving(false)
    }
  }

  const handleEdit = (p: Payment) => {
    setEditingId(p.paymentID)
    setForm(toForm(p))
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }
  const handleDelete = async (p: Payment) => {
    if (!window.confirm(`Delete payment #${p.paymentID}?`)) return
    setError('')
    setSuccess('')
    try {
      await deletePayment(p.paymentID)
      setSuccess('Payment deleted successfully.')
      await loadPayments()
    } catch (err) {
      setError(getErrorMessage(err))
    }
  }

  return (
    <div className="space-y-6">
      <header className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-3xl font-bold text-white">Payments</h1>
          <p className="mt-1 text-slate-400">Create, read, update and delete payments.</p>
        </div>
        <button
          onClick={resetForm}
          className="rounded-xl bg-slate-800 px-4 py-3 text-sm font-semibold text-white hover:bg-slate-700"
        >
          New Payment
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
          {editingId ? `Edit payment #${editingId}` : 'Create payment'}
        </h2>
        <form
          onSubmit={handleSubmit}
          className="mt-5 grid gap-4 md:grid-cols-2 lg:grid-cols-4"
        >
          <Input
            label="Appointment ID"
            value={form.appointmentID}
            onChange={(value) => handleChange('appointmentID', value)}
            type="number"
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
            label="Payment Date"
            value={form.paymentDate}
            onChange={(value) => handleChange('paymentDate', value)}
            type="datetime-local"
          />
          <Input
            label="Amount"
            value={form.amount}
            onChange={(value) => handleChange('amount', value)}
            type="number"
          />
          <Input
            label="Payment Method"
            value={form.paymentMethod}
            onChange={(value) => handleChange('paymentMethod', value)}
          />
          <div className="flex items-end gap-3 md:col-span-2 lg:col-span-4">
            <button
              disabled={isSaving}
              className="rounded-xl bg-blue-600 px-5 py-3 font-semibold text-white hover:bg-blue-500 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {isSaving ? 'Saving...' : editingId ? 'Update Payment' : 'Create Payment'}
            </button>
            {editingId && (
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
          <h2 className="text-xl font-semibold text-white">Payments List</h2>
          <input
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Search by ID, appointment, method or amount"
            className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none focus:border-blue-500 sm:max-w-sm"
          />
        </div>
        <div className="overflow-x-auto">
          <table className="w-full min-w-[900px] text-left text-sm">
            <thead className="border-b border-slate-800 text-slate-400">
              <tr>
                <th className="py-3 pr-4">ID</th>
                <th className="py-3 pr-4">Appointment</th>
                <th className="py-3 pr-4">Date</th>
                <th className="py-3 pr-4">Amount</th>
                <th className="py-3 pr-4">Method</th>
                <th className="py-3 pr-4 text-right">Actions</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                <EmptyRow colSpan={6} text="Loading payments..." />
              ) : filteredPayments.length === 0 ? (
                <EmptyRow colSpan={6} text="No payments found." />
              ) : (
                filteredPayments.map((p) => (
                  <tr key={p.paymentID} className="border-b border-slate-800/70">
                    <td className="py-4 pr-4 text-slate-300">#{p.paymentID}</td>
                    <td className="py-4 pr-4 text-slate-300">#{p.appointmentID}</td>
                    <td className="py-4 pr-4 text-slate-300">
                      {p.paymentDate
                        ? p.paymentDate.substring(0, 16).replace('T', ' ')
                        : '-'}
                    </td>
                    <td className="py-4 pr-4 font-medium text-white">{p.amount}</td>
                    <td className="py-4 pr-4 text-slate-300">{p.paymentMethod}</td>
                    <td className="py-4 pr-4">
                      <div className="flex justify-end gap-2">
                        <button
                          onClick={() => handleEdit(p)}
                          className="rounded-lg bg-slate-800 px-3 py-2 text-xs font-semibold text-white hover:bg-slate-700"
                        >
                          Edit
                        </button>
                        <button
                          onClick={() => void handleDelete(p)}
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
}
function Input({ label, value, onChange, type = 'text' }: InputProps) {
  return (
    <label className="block">
      <span className="mb-2 block text-sm font-medium text-slate-300">{label}</span>
      <input
        type={type}
        value={value}
        onChange={(event) => onChange(event.target.value)}
        className="w-full rounded-xl border border-slate-700 bg-slate-950 px-4 py-3 text-white outline-none transition focus:border-blue-500"
      />
    </label>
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
