import { createBrowserRouter, Navigate } from 'react-router-dom'
import Login from '../pages/Login'
import DashboardLayout from '../layouts/DashboardLayout'
import PatientsPage from '../features/patients/PatientsPage'
import DoctorsPage from '../features/doctors/DoctorsPage'
import AppointmentsPage from '../features/appointments/AppointmentsPage'
import MedicalRecordsPage from '../features/medicalRecords/MedicalRecordsPage'
import PrescriptionsPage from '../features/prescriptions/PrescriptionsPage'
import PaymentsPage from '../features/payments/PaymentsPage'
import UsersPage from '../features/users/UsersPage'
import RolesPage from '../features/roles/RolesPage'
import UserRolesPage from '../features/userRoles/UserRolesPage'

export const router = createBrowserRouter([
  {
    path: '/',
    element: <Login />,
  },
  {
    path: '/',
    element: <DashboardLayout />,
    children: [
      {
        path: 'patients',
        element: <PatientsPage />,
      },
      {
        path: 'doctors',
        element: <DoctorsPage />,
      },
      {
        path: 'appointments',
        element: <AppointmentsPage />,
      },
      {
        path: 'medical-records',
        element: <MedicalRecordsPage />,
      },
      {
        path: 'prescriptions',
        element: <PrescriptionsPage />,
      },
      {
        path: 'payments',
        element: <PaymentsPage />,
      },
      {
        path: 'users',
        element: <UsersPage />,
      },
      {
        path: 'roles',
        element: <RolesPage />,
      },
      {
        path: 'user-roles',
        element: <UserRolesPage />,
      },
      {
        path: 'dashboard',
        element: <Navigate to="/patients" replace />,
      },
    ],
  },
])
