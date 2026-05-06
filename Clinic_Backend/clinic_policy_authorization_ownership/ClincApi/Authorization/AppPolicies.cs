namespace ClincApi.Authorization
{
    public static class AppPolicies
    {
        public const string AdminOnly = "AdminOnly";
        public const string AdminOrDoctor = "AdminOrDoctor";
        public const string AuthenticatedOnly = "AuthenticatedOnly";

        public const string PatientOwnerOrAdmin = "PatientOwnerOrAdmin";
        public const string PatientOwnerOrAdminOrDoctor = "PatientOwnerOrAdminOrDoctor";

        public const string AppointmentOwnerOrAdminOrDoctor = "AppointmentOwnerOrAdminOrDoctor";
        public const string MedicalRecordOwnerOrAdminOrDoctor = "MedicalRecordOwnerOrAdminOrDoctor";
        public const string PrescriptionOwnerOrAdminOrDoctor = "PrescriptionOwnerOrAdminOrDoctor";
        public const string PaymentOwnerOrAdmin = "PaymentOwnerOrAdmin";
    }
}
