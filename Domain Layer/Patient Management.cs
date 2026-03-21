using System;
using System.Collections.Generic;
using System.Text;
using static ClinicSystem.Domain_Layer.Enums;

namespace ClinicSystem.Domain_Layer
{
    public class Patient_Management: Person
    {
        private static int _idCounter = 1; // ID generator

        public int Id { get; private set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public Enums.Gender Gender { get; set; }
        public Enums.BloodType BloodType { get; set; }

        public Patient_Management()
        {
            Id = _idCounter++;
        }

        // Public properties to be used by services
        public string Name
        {
            get => GetFullName();
            set
            {
                if (string.IsNullOrWhiteSpace(value)) return;
                var parts = value.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                FirstName = parts.Length > 0 ? parts[0] : string.Empty;
                LastName = parts.Length > 1 ? parts[1] : string.Empty;
            }
        }

 
        public string Phone
        {
            get => PhoneNumber.ToString();
            set
            {
                if (int.TryParse(value, out var num))
                    PhoneNumber = num;
            }
        }

        public override string DisplayInfo()
        {
            return $"ID: {Id}\n" +
                   $"Name: {FirstName} {LastName}\n" +
                   $"Phone Number: {PhoneNumber}\n" +
                   $"Age: {Age}\n" +
                   $"Blood Type: {BloodType}";
        }
    }
}
