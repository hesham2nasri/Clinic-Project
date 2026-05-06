# Clinic Management System

A simple full-stack Clinic Management System built to practice CRUD operations, authentication, JWT authorization basics, and API integration.

## Overview

This project is a simple clinic management system that allows users to manage the main clinic resources through a dashboard.  
It includes login authentication using JWT and CRUD operations for different modules such as patients, doctors, appointments, medical records, prescriptions, payments, users, roles, and user-role assignments.

## Features

- User login with JWT authentication
- Protected dashboard routes
- CRUD operations for:
  - Patients
  - Doctors
  - Appointments
  - Medical Records
  - Prescriptions
  - Payments
  - Users
  - Roles
  - User Roles
- Assign roles to users
- Cancel and complete appointments
- Reusable API services
- Simple and clean dashboard navigation
- React TypeScript frontend
- ASP.NET Core Web API backend

## Tech Stack

### Frontend

- React
- TypeScript
- React Router
- Axios
- Tailwind CSS

### Backend

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Role-based authorization basics

## Project Structure

```txt
clinic-management-system/
│
├── backend/
│   ├── Controllers/
│   ├── DTOs/
│   ├── Models/
│   ├── Services/
│   ├── Data/
│   └── Program.cs
│
└── frontend/
    ├── src/
    │   ├── features/
    │   │   ├── auth/
    │   │   ├── patients/
    │   │   ├── doctors/
    │   │   ├── appointments/
    │   │   ├── medical-records/
    │   │   ├── prescriptions/
    │   │   ├── payments/
    │   │   ├── users/
    │   │   ├── roles/
    │   │   └── userRoles/
    │   ├── layouts/
    │   ├── routes/
    │   ├── types/
    │   └── services/
    └── package.json
