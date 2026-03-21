using ClinicSystem.Domain_Layer;
using System.Collections.Generic;
using static ClinicSystem.Domain_Layer.Enums;
namespace ClinicSystem.Application_Layer { 
    public interface IPMSService { 
        // Patient operations
        void RegisterPatient(Patient_Management patient); 
        bool UpdatePatient(int patientId);
        bool DeletePatient(int patientId); 
        List<Patient_Management> ListPatients();
        Patient_Management SearchPatient(int patientId);
        
        // Appointment operations
         void CreateAppointment(Appointment_Management appointment); 
        void UpdateAppointmentStatus(int appointmentId, AppointmentStatus status); 
        List<Appointment_Management> ViewPatientAppointments(int patientId); 
        // Medical records
         void AddMedicalRecord(Medical_Record record); 
         List<Medical_Record> ViewMedicalHistory(int patientId); } 
}