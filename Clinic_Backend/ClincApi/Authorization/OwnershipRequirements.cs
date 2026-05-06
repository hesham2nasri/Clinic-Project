using Microsoft.AspNetCore.Authorization;

namespace ClincApi.Authorization
{
    public class PatientOwnerOrAdminRequirement : IAuthorizationRequirement
    {
        public bool AllowDoctor { get; }

        public PatientOwnerOrAdminRequirement(bool allowDoctor = false)
        {
            AllowDoctor = allowDoctor;
        }
    }

    public class AppointmentOwnerOrAdminOrDoctorRequirement : IAuthorizationRequirement
    {
    }

    public class MedicalRecordOwnerOrAdminOrDoctorRequirement : IAuthorizationRequirement
    {
    }

    public class PrescriptionOwnerOrAdminOrDoctorRequirement : IAuthorizationRequirement
    {
    }

    public class PaymentOwnerOrAdminRequirement : IAuthorizationRequirement
    {
    }
}
