using ClinicSystem.Domain_Layer;
using System;
using System.Collections.Generic;
using System.Linq;
using static ClinicSystem.Domain_Layer.Enums;

namespace ClinicSystem.Application_Layer
{
    public class PMSService : IPMSService
    {
        private List<Patient_Management> _patients = new List<Patient_Management>();
        private List<Doctor> _doctors = new List<Doctor>();
        private List<Appointment_Management> _appointments = new List<Appointment_Management>();
        private List<Medical_Record> _medicalrecords = new List<Medical_Record>();


        // ================= Patient Management =================

        #region Add Patient Method
        public void RegisterPatient(Patient_Management patient) => _patients.Add(patient);
        #endregion

        #region Update Patient Method
        public bool UpdatePatient(int patientId)
        {
            var patient = _patients.FirstOrDefault(p => p.Id == patientId);

            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
                return false;
            }

            return true;
        }
        #endregion

        #region Delete Patient Method
        public bool DeletePatient(int patientId)
        {
            var patient = _patients.FirstOrDefault(p => p.Id == patientId);

            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
                return false;
            }

            _patients.Remove(patient);
           
            return true;
        }
        #endregion

        #region Get All Patients Method
        public List<Patient_Management> ListPatients()
        {
            return _patients;
        }
        #endregion

        #region Search Patient Method
        public Patient_Management SearchPatient(int patientId)=> _patients.FirstOrDefault(p => p.Id == patientId);
        #endregion


        // ================= Appointment Management =================

        #region Add Appointment Method
        public void CreateAppointment(Appointment_Management appointment)
        {
            // Prevent double booking for the same doctor at the same time
            if (_appointments.Any(a => a.DoctorId == appointment.DoctorId
        && a.AppointmentDate == appointment.AppointmentDate))
            {
                Console.WriteLine("Doctor already has an appointment at this time.");
                return;
            }


      
            _appointments.Add(appointment);
         
        }
        #endregion

        #region Update Appointment Status Method
        public void UpdateAppointmentStatus(int appointmentId, AppointmentStatus status)
        {
            var appointment = _appointments.FirstOrDefault(a => a.AppointmentId == appointmentId);

            if (appointment == null)
            {
                Console.WriteLine("Appointment not found.");
                return;
            }

            appointment.AppointmentStatus = status;
            Console.WriteLine("Appointment status updated successfully.");
        }
        #endregion

        #region View Patient Appointments Method
        public List<Appointment_Management> ViewPatientAppointments(int patientId)
        {
            return _appointments.Where(a => a.PatientId == patientId).ToList();
        }
        #endregion


        // ================= Medical Record Management =================

        #region Add Medical Record Method
        public void AddMedicalRecord(Medical_Record record)
        {
            _medicalrecords.Add(record);
          
        }
        #endregion

        #region Get Patient Medical History Method
        public List<Medical_Record> ViewMedicalHistory(int patientId)
        {
            return _medicalrecords.Where(r => r.PatientId == patientId).ToList();
        }
        #endregion

    }
}