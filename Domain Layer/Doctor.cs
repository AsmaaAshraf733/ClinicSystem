using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicSystem.Domain_Layer
{
    public class Doctor: Person
    {
       private string Specialty { get; set; }
        private string LicenseNumber { get; set; }
        public override string DisplayInfo()
        {
            return $"ID: {Id}\n" +
                   $"Name: {FirstName} {LastName}\n" +
                   $"Phone Number: {PhoneNumber}\n" +
                   $"Specialty: {Specialty}\n" +
                   $"License Number: {LicenseNumber}";
        }
    }
}
