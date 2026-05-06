export type Payment = {
  paymentID: number
  appointmentID: number
  paymentDate: string
  amount: number
  paymentMethod: string
}

export type CreatePaymentRequest = {
  appointmentID: number
  paymentDate: string
  amount: number
  paymentMethod: string
}

export type UpdatePaymentRequest = {
  paymentID?: number
  appointmentID?: number
  paymentDate?: string
  amount?: number
  paymentMethod?: string
}
