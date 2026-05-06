import { useEffect, useState } from 'react'
import type { AxiosError } from 'axios'

type PreviewField = {
  label: string
  value: string | number | null | undefined
}

type EntityPreviewCardProps<T> = {
  id: string
  entityName: string
  title: string
  loadEntity: (id: number) => Promise<T>
  getFields: (entity: T) => PreviewField[]
  getHeading?: (entity: T) => string
}

const getErrorMessage = (error: unknown, entityName: string) => {
  const axiosError = error as AxiosError<string | Record<string, unknown>>
  if (typeof axiosError.response?.data === 'string') return axiosError.response.data
  return `${entityName} not found or you do not have permission to view it.`
}

export default function EntityPreviewCard<T>({
  id,
  entityName,
  title,
  loadEntity,
  getFields,
  getHeading,
}: EntityPreviewCardProps<T>) {
  const [entity, setEntity] = useState<T | null>(null)
  const [isLoading, setIsLoading] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    const numericId = Number(id)
    setEntity(null)
    setError('')

    if (!numericId || numericId < 1) return

    const timeoutId = window.setTimeout(async () => {
      setIsLoading(true)
      try {
        const data = await loadEntity(numericId)
        setEntity(data)
      } catch (err) {
        setError(getErrorMessage(err, entityName))
      } finally {
        setIsLoading(false)
      }
    }, 350)

    return () => window.clearTimeout(timeoutId)
  }, [id, entityName, loadEntity])

  if (!id) {
    return (
      <div className="rounded-2xl border border-slate-800 bg-slate-950 p-4 text-sm text-slate-400">
        Enter an ID to preview the linked {entityName.toLowerCase()} before saving.
      </div>
    )
  }

  if (isLoading) {
    return (
      <div className="rounded-2xl border border-blue-500/30 bg-blue-500/10 p-4 text-sm text-blue-200">
        Checking {entityName.toLowerCase()} #{id}...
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

  if (!entity) return null

  return (
    <div className="rounded-2xl border border-emerald-500/30 bg-emerald-500/10 p-5 md:col-span-2 lg:col-span-3">
      <div className="flex items-center justify-between gap-4">
        <div>
          <p className="text-xs font-semibold uppercase tracking-wide text-emerald-300">
            {title}
          </p>
          <h3 className="mt-1 text-lg font-bold text-white">
            {getHeading ? getHeading(entity) : `${entityName} #${id}`}
          </h3>
        </div>
        <div className="flex h-12 w-12 items-center justify-center rounded-full bg-slate-800 text-lg font-bold text-white">
          ✓
        </div>
      </div>

      <dl className="mt-4 grid gap-3 text-sm sm:grid-cols-2 lg:grid-cols-4">
        {getFields(entity).map((field) => (
          <Info key={field.label} label={field.label} value={field.value} />
        ))}
      </dl>
    </div>
  )
}

function Info({ label, value }: PreviewField) {
  return (
    <div>
      <dt className="text-slate-400">{label}</dt>
      <dd className="mt-1 font-medium text-white">
        {value === null || value === undefined || value === '' ? '-' : String(value)}
      </dd>
    </div>
  )
}
