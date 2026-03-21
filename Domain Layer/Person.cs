using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicSystem.Domain_Layer
{
    public abstract class Person
    {
        public int Id { get; set; }
        protected string FirstName { get; set; }
        protected string LastName { get; set; }
        protected int PhoneNumber { get; set; }
        public string GetFullName() => $"{FirstName} {LastName}";

        // Abstract method returns string
        public abstract string DisplayInfo();
    }
}
