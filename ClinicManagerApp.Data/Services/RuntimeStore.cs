using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClinicManagerApp.Core.Abstractions;
using ClinicManagerApp.Core.Models;
using ClinicManagerApp.Data.Persistence;

namespace ClinicManagerApp.Data.Services
{
    public sealed class RuntimeStore
    {
        public static RuntimeStore Instance { get; } = new RuntimeStore(); //creates a single Instance in memory only  owned by the class
        private RuntimeStore() { } //keeps constructor private preventing it being called outside the class

        private SqliteStore db;

        public void UseStore(string connectionString)
        {
            db = new SqliteStore(connectionString);
        }


        //for in-memory collection of entities
        public List<Patient> Patients { get; } = new List<Patient>();
        public List<Practitioner> Practitioners { get; } = new List<Practitioner>();
        public List<Appointment> Appointments { get; } = new List<Appointment>();

        //for internal look-ups
        private readonly Dictionary<int, Patient> patientsById = new Dictionary<int, Patient>();
        private readonly Dictionary<int, Practitioner> practitionerById = new Dictionary<int, Practitioner>();
        private readonly Dictionary<int, Appointment> appointmentById = new Dictionary<int, Appointment>();

        public void LoadFromSqlite()
        {
            Patients.Clear();
            Practitioners.Clear();
            Appointments.Clear();
            patientsById.Clear();
            practitionerById.Clear();
            appointmentById.Clear();

            var pts = db.LoadAllPatients();
            var prcs = db.LoadAllPractitioners();
            var appts = db.LoadAllAppointments();

            Patients.AddRange(pts);
            Practitioners.AddRange(prcs);
            Appointments.AddRange(appts);

            foreach (var x in pts) patientsById[x.Id] = x;
            foreach (var y in prcs) practitionerById[y.Id] = y;
            foreach (var z in appts) appointmentById[z.Id] = z;
        }

        //patients helper methods
        public List<Patient> GetPatients()
        {
            return Patients;
        }

        public Patient? FindPatient(int id)
        {
            return patientsById.TryGetValue(id, out var patient) ? patient : null;
        }

        //patients CRUD methods

        public void UpdatePatient(Patient patient)
        {
            if (!patientsById.ContainsKey(patient.Id))
                throw new InvalidOperationException("Patient Not Found");

            db.UpdatePatient(patient); //update database 

            var pIndex = Patients.FindIndex(p => p.Id == patient.Id);
            if (pIndex != -1) Patients[pIndex] = patient; //updates list of patients
            patientsById[patient.Id] = patient; //updates the dictionary
        }

        public Patient AddPatient(Patient patient)
        {
            db.InsertPatient(patient);

            Patients.Add(patient);
            patientsById[patient.Id] = patient;
            return patient;
        }

        public void DeletePatient(int id, bool cascadeAppts = false)
        {
            var haveAppts = Appointments.Any(a => a.PatientId == id);

            if (haveAppts && !cascadeAppts)
                throw new InvalidOperationException("Delete Patient Appointments First");

            if (cascadeAppts)
            {
                var toDelete = Appointments.Where(a =>  a.Id == id).Select(a => a.Id).ToList();
                //filters the appointments list and picks appoitments with ids where patient id matches the inputed id

                foreach (var apptId in toDelete) DeleteAppointment(apptId);
            }

            db.DeletePatient(id);

            if (patientsById.Remove(id, out var p)) 
                Patients.RemoveAll(x => x.Id == id);
        }

        public List<Patient> SearchPatientsByName (string name)
        {
            List<Patient> results = new List<Patient>();

            if (string.IsNullOrWhiteSpace(name)) return results; // returns an empty list tif the user does not input any text

            name = name.Trim();

            foreach(var  patient in Patients)
            {
                if (patient.Name != null && patient.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(patient);
                }
            }

            return results;

        }




        //practitioner helper methods
        public List<Practitioner> GetPractitioners()
        {
            return Practitioners;
        }


        public Practitioner? FindPractitioner(int id)
        {
            return practitionerById.TryGetValue(id, out var practitioner) ? practitioner : null;
        }

        //practitioner CRUD operations
        public void UpdatePractitioner(Practitioner practitioner)
        {
            if (!practitionerById.ContainsKey(practitioner.Id))
                throw new InvalidOperationException("Practitioner Not Found");

            db.UpdatePractitioner(practitioner);

            var prcIndex = Practitioners.FindIndex(prc => prc.Id == practitioner.Id);
            if (prcIndex != -1) Practitioners[prcIndex] = practitioner;

            practitionerById[practitioner.Id] = practitioner;

        }

        public Practitioner AddPractitioner(Practitioner practitioner)
        {
            db.InsertPractitioner(practitioner);

            Practitioners.Add(practitioner);

            practitionerById[practitioner.Id] = practitioner;

            return practitioner;
        }

        public void DeletePractitioner(int id, bool cascadeAppt = false)
        {
            var hasAppts = Appointments.Any(a => a.PractitionerId == id);

            if (hasAppts && !cascadeAppt) throw new InvalidOperationException("Delete Appoitments Linked to this Practitioner");

            if (cascadeAppt)
            {
                var toDelete = Appointments.Where(a => a.Id == id).Select(a => a.Id).ToList();
                foreach (var apptId in toDelete) DeleteAppointment(apptId);

            }
            db.DeletePractitioner(id);
                
            if (practitionerById.Remove(id, out var p))
                Practitioners.RemoveAll(p => p.Id == id);
        }

        public List<Practitioner> SearchPractitionersByName(string name)
        {
            List<Practitioner> results = new List<Practitioner>();

            if (string.IsNullOrWhiteSpace(name)) return results; // returns an empty list tif the user does not input any text

            name = name.Trim();

            foreach (var practitioner in Practitioners)
            {
                if (practitioner.Name != null && practitioner.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(practitioner);
                }
            }

            return results;

        }


        //appointments helper methods
        public List<Appointment> GetAppointments()
        {
            return Appointments;
        }

        public List<AppointmentSummary> LoadAppointmentSummaries()
        {
            return db.LoadAppointmentSummaries();
        }

        public Appointment? FindAppointment(int id)
        {
            return appointmentById.TryGetValue(id, out var appointment) ? appointment : null;
        }

        public AppointmentSummary? GetNextUpcomingAppointment(DateTime now)
        {
            var apptSummaries = LoadAppointmentSummaries();
            return apptSummaries
               .Where(a => a.StartTime >= now)
               .OrderBy(a => a.StartTime)
               .FirstOrDefault();
        }
            

        //appoitments CRUD methods

        public Appointment AddAppointment(Appointment appointment)
        {
            if (!patientsById.ContainsKey(appointment.PatientId)) //checks if given appointment has a patient
                throw new InvalidOperationException("Patient Does Not Exist");

            if (!practitionerById.ContainsKey(appointment.PractitionerId)) //checks if given appointment has a practitioner
                throw new InvalidOperationException("Practitioner Does Not Exist");

            if (HasOverlap(appointment))
                throw new InvalidOperationException("Appointment Overlaps an Existing Booking for This Practitioner");

            db.InsertAppointment(appointment);

            Appointments.Add(appointment);

            appointmentById[appointment.Id] = appointment;

            return appointment;
        }

        public void UpdateAppointment(Appointment appointment)
        {
            if (!appointmentById.ContainsKey(appointment.Id))
                throw new InvalidOperationException("Appointment Does Not Exist");

            if (HasOverlap(appointment))
                throw new InvalidOperationException("Appointment Overlaps an Existing Booking for This Practitioner");

            db.UpdateAppointment(appointment);

            var apptIdx = Appointments.FindIndex(a => a.Id == appointment.Id);
            if (apptIdx !=  -1) Appointments[apptIdx] = appointment;
            appointmentById[appointment.Id] = appointment;
        }

        public void DeleteAppointment(int id)
        {
            db.DeleteAppointment(id);

            if (appointmentById.Remove(id, out var p))
                Appointments.RemoveAll(p => p.Id == id);
        }

        public bool HasOverlap(Appointment appointment)
        {
            //defines the start and end times of the appointment to be checked
            var start = appointment.StartTime;
            var end = appointment.EndTime;

            foreach(var existing in Appointments)
            {
                if (existing.Id == appointment.Id) continue;
                if (existing.PractitionerId != appointment.PractitionerId) continue;

                //searches the existing appointments for a match of appointment and practitioner id for the appointment being checked
                //each practitioner can only engage in one appointment at a time

                var startExisting = existing.StartTime;
                var endExisting = existing.EndTime;
                //defines the start and end times of the matched appointment 

                if (start <  endExisting && startExisting < end) //checks if each appointment starts before the end of the other
                    return true;
            }
            return false;
        }

        private void InsertionSortAppointments (List<AppointmentSummary> list, Comparison<AppointmentSummary> comparison)
        {
            for (int i = 1; i < list.Count; i++)
            {
                var key = list[i];

                int j = i - 1;

                while (j >= 0 && comparison(list[j], key) > 0)
                {
                    list[j + 1] = list[j];
                    j--;
                }

                list[j + 1] = key;
            }
        } // insertion sort method that takes a list of appointment summaries and the comparison entity i.e name, duration etc

        public List<AppointmentSummary> GetAppointmentsSortedByStartTime()
        {
            var list = LoadAppointmentSummaries();
            InsertionSortAppointments(list, (a,b) => a.StartTime.CompareTo(b.StartTime));
            return list;
        }

        public List<AppointmentSummary> GetAppointmentsSortedByDuration()
        {
            var list = LoadAppointmentSummaries();
            InsertionSortAppointments(list, (a, b) => a.Duration.CompareTo(b.Duration));
            return list;
        }

        public List<AppointmentSummary> GetAppointmentsSortedByPatientName()
        {
            var list = LoadAppointmentSummaries();
            InsertionSortAppointments(list, (a, b) => string.Compare(a.PatientName, b.PatientName, StringComparison.OrdinalIgnoreCase));
            return list;
        }

        public List<AppointmentSummary> GetAppointmentsSortedByPractitionerName()
        {
            var list = LoadAppointmentSummaries();
            InsertionSortAppointments(list, (a, b) => string.Compare(a.PractitionerName, b.PractitionerName, StringComparison.OrdinalIgnoreCase));
            return list;
        }
    }
}
