using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicSystem.Domain_Layer
{
    public class Medical_Record
    {
        private static int _idCounter = 1; // ID Generator

        public int RecordId { get; private set; }
        public int PatientId { get; set; }
        //List<Patient_Management> Patients { get; set; }
        public string Diagnosis { get; set; }
        public string Prescription { get; set; }
        public string Notes { get; set; }

        public DateTime VisitDate { get; set; }

        public Medical_Record()
        {
            RecordId = _idCounter++;
        }
    }
}
