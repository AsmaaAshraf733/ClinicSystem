using System;
using ClinicSystem.Application_Layer;

namespace ClinicSystem.Domain_Layer
{
    public class ClinicAdmin : User
    {
        public override void DisplayInfo()
        {
            Console.WriteLine($"Clinic Admin: {FullName}, Username: {Username}");
        }

        // Full access functionality
        public void DeletePatient(int patientId, IPMSService service)
        {
            service.DeletePatient(patientId);
            Console.WriteLine("Patient deleted successfully.");
        }
    }
}