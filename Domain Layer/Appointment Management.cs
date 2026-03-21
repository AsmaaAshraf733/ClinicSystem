using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicSystem.Domain_Layer
{
    public class Appointment_Management
    {
        private static int _appointmentIdCounter = 1; // ID generator

        public int AppointmentId { get; private set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; } 
        public DateTime AppointmentDate { get; set; }
        public Enums.AppointmentStatus AppointmentStatus { get; set; }
        public string DoctorName { get; set; } 

        // Constructor to auto-generate ID
        public Appointment_Management()
        {
            AppointmentId = _appointmentIdCounter++;
        }
    }
}

