using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicSystem.Domain_Layer
{
    public class Enums
    {
        public enum Gender
        {
            Male,
            Female
        }

        public enum AppointmentStatus
        {
            Scheduled,
            Completed,
            Cancelled
        }

       public enum BloodType { 
            A_Positive, 
            A_Negative,
            B_Positive,
            B_Negative,
            AB_Positive, 
            AB_Negative,
            O_Positive,
            O_Negative
        }

        public enum RoleType
        {
            Receptionist,
            ClinicAdmin,
            Doctor
        }
    }
}
