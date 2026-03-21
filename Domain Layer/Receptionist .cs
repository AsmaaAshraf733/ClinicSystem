using ClinicSystem.Application_Layer;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicSystem.Domain_Layer
{
    public class Receptionist : User
    {
        private readonly IPMSService repo;
        public Receptionist(IPMSService repo)
        {
            this.repo = repo;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Receptionist: {FullName}, Username: {Username}");
        }
        // Specific functionality
        public void RegisterPatient(Patient_Management patient)
        {
            repo.RegisterPatient(patient); // Use IPMSService method
            Console.WriteLine("Patient registered successfully.");
        }
    }
}
