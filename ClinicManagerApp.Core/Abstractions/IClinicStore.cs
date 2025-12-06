using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClinicManagerApp.Core.Models;


namespace ClinicManagerApp.Core.Abstractions
{
    public interface IClinicStore
    {
     
        //CRUD blueprint for patients
        List<Patient> LoadAllPatients();
        void InsertPatient (Patient model);
        void UpdatePatient (Patient model);
        bool DeletePatient (int id);

        //CRUD blueprint for practitioners
        List<Practitioner> LoadAllPractitioners();
        void InsertPractitioner (Practitioner model);
        void UpdatePractitioner (Practitioner model);
        bool DeletePractitioner (int id);

        //CRUD blueprint for appointments
        List<Appointment> LoadAllAppointments();
        void InsertAppointment (Appointment model);
        void UpdateAppointment (Appointment model);
        bool DeleteAppointment (int id);

    }
}
