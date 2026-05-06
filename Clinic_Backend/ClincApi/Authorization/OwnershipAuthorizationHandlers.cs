using AppointmentsBusinessLayer.AppointmentBusinessLayer;
using MedicalRecordBusinessLayer;
using Microsoft.AspNetCore.Authorization;
using PatientBusinessLayer;
using PaymentBusinessLayer;
using PrescriptionBusinessLayer;

namespace ClincApi.Authorization
{
    public class PatientOwnerOrAdminHandler
        : AuthorizationHandler<PatientOwnerOrAdminRequirement, int>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PatientOwnerOrAdminRequirement requirement,
            int patientId)
        {
            if (context.User.IsAdmin() || (requirement.AllowDoctor && context.User.IsDoctor()))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            int authenticatedUserId = context.User.GetAuthenticatedUserId();
            if (authenticatedUserId <= 0)
                return Task.CompletedTask;

            var patient = Patient.Find(patientId);

            if (patient != null && patient.UserId == authenticatedUserId)
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }

    public class AppointmentOwnerOrAdminOrDoctorHandler
        : AuthorizationHandler<AppointmentOwnerOrAdminOrDoctorRequirement, int>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            AppointmentOwnerOrAdminOrDoctorRequirement requirement,
            int appointmentId)
        {
            if (context.User.IsAdmin() || context.User.IsDoctor())
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            int authenticatedUserId = context.User.GetAuthenticatedUserId();
            if (authenticatedUserId <= 0)
                return Task.CompletedTask;

            var appointment = Appointment.Find(appointmentId);
            if (appointment == null)
                return Task.CompletedTask;

            var patient = Patient.Find(appointment.PatientID);

            if (patient != null && patient.UserId == authenticatedUserId)
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }

    public class MedicalRecordOwnerOrAdminOrDoctorHandler
        : AuthorizationHandler<MedicalRecordOwnerOrAdminOrDoctorRequirement, int>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            MedicalRecordOwnerOrAdminOrDoctorRequirement requirement,
            int medicalRecordId)
        {
            if (context.User.IsAdmin() || context.User.IsDoctor())
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            int authenticatedUserId = context.User.GetAuthenticatedUserId();
            if (authenticatedUserId <= 0)
                return Task.CompletedTask;

            var record = MedicalRecord.Find(medicalRecordId);
            if (record == null)
                return Task.CompletedTask;

            var appointment = Appointment.Find(record.AppointmentID);
            if (appointment == null)
                return Task.CompletedTask;

            var patient = Patient.Find(appointment.PatientID);

            if (patient != null && patient.UserId == authenticatedUserId)
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }

    public class PrescriptionOwnerOrAdminOrDoctorHandler
        : AuthorizationHandler<PrescriptionOwnerOrAdminOrDoctorRequirement, int>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PrescriptionOwnerOrAdminOrDoctorRequirement requirement,
            int prescriptionId)
        {
            if (context.User.IsAdmin() || context.User.IsDoctor())
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            int authenticatedUserId = context.User.GetAuthenticatedUserId();
            if (authenticatedUserId <= 0)
                return Task.CompletedTask;

            var prescription = Prescription.Find(prescriptionId);
            if (prescription == null)
                return Task.CompletedTask;

            var record = MedicalRecord.Find(prescription.MedicalRecordID);
            if (record == null)
                return Task.CompletedTask;

            var appointment = Appointment.Find(record.AppointmentID);
            if (appointment == null)
                return Task.CompletedTask;

            var patient = Patient.Find(appointment.PatientID);

            if (patient != null && patient.UserId == authenticatedUserId)
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }

    public class PaymentOwnerOrAdminHandler
        : AuthorizationHandler<PaymentOwnerOrAdminRequirement, int>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PaymentOwnerOrAdminRequirement requirement,
            int paymentId)
        {
            if (context.User.IsAdmin())
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            int authenticatedUserId = context.User.GetAuthenticatedUserId();
            if (authenticatedUserId <= 0)
                return Task.CompletedTask;

            var payment = Payment.Find(paymentId);
            if (payment == null)
                return Task.CompletedTask;

            var appointment = Appointment.Find(payment.AppointmentID);
            if (appointment == null)
                return Task.CompletedTask;

            var patient = Patient.Find(appointment.PatientID);

            if (patient != null && patient.UserId == authenticatedUserId)
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
}
