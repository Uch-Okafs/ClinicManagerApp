using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClinicManagerApp.Core.Models;
using ClinicManagerApp.Core.Abstractions;
using Microsoft.Data.Sqlite;
using System.Collections.Concurrent;

namespace ClinicManagerApp.Data.Persistence
{
    public sealed class SqliteStore : IClinicStore
    {
        private readonly string _connectionString;

        public SqliteStore(string connectionString)
        {
            _connectionString = connectionString;
            EnsureCreated();
        }

        private SqliteConnection OpenConnection()
        {
            var conn = new SqliteConnection( _connectionString );
            conn.Open();

            using var pragma = conn.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON";
            pragma.ExecuteNonQuery();

            return conn;
            // Opens a live connection to the db and activates the use of FK
        }

        private void EnsureCreated()
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Patients (
    Id      INTEGER PRIMARY KEY,
    Name    TEXT NOT NULL,
    Phone   TEXT,
    Email   TEXT,
    DateOfBirth   TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS Practitioners (
    Id      INTEGER PRIMARY KEY,
    Name    TEXT NOT NULL,
    Specialty  TEXT,
    Phone   TEXT,
    Email   TEXT,
    DateOfBirth   TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS Appointments (
    Id      INTEGER PRIMARY KEY,
    PatientId   INTEGER NOT NULL,
    PractitionerId   INTEGER NOT NULL,
    StartTime   TEXT NOT NULL,
    Duration    INTEGER NOT NULL,
    ClinicalIndication   TEXT NOT NULL,
    FOREIGN KEY (PatientId)   REFERENCES Patients(Id) ON DELETE RESTRICT
    FOREIGN KEY (PractitionerId)   REFERENCES Practitioners(Id) ON DELETE RESTRICT
);";
            cmd.ExecuteNonQuery();
        }

        //Patient SQLite CRUD Commands

        public List<Patient> LoadAllPatients()
        {
            var list = new List<Patient>();
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, Phone, Email, DateOfBirth FROM Patients";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) // returns false when there is after reading the last value
            {
                list.Add(new Patient()
                {
                    Id = rdr.GetInt32(0),
                    Name = rdr.GetString(1),
                    Phone = rdr.IsDBNull(2) ? null : rdr.GetString(2),
                    Email = rdr.IsDBNull(3) ? null : rdr.GetString(3),
                    DateOfBirth = DateTime.ParseExact(rdr.GetString(4),"yyyy-MM-dd",null),
                });
            }
            return list;
        }

        public void InsertPatient(Patient patient)
        {
            using var conn = OpenConnection();
            using var tx = conn.BeginTransaction();
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"
INSERT INTO Patients (Name, Phone, Email, DateOfBirth)
VALUES (@Name, @Phone, @Email, @Dob);
SELECT last_insert_rowId();
"; //select command selects and returns the id of the last inserted row that is auto-generated
            cmd.Parameters.AddWithValue("@Name", patient.Name);
            cmd.Parameters.AddWithValue("@Phone", (object?)patient.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)patient.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Dob", patient.DateOfBirth.ToString("yyyy-MM-dd"));

            var newId = Convert.ToInt32(cmd.ExecuteScalar());
            tx.Commit();
            patient.Id = newId;
        }

        public void UpdatePatient(Patient patient)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
UPDATE Patients
SET Name=@Name, Phone=@Phone, Email=@Email, DateOfBirth=@Dob
WHERE Id=@Id;
";
            cmd.Parameters.AddWithValue("@Name", patient.Name);
            cmd.Parameters.AddWithValue("@Phone", (object?)patient.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)patient.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Dob", patient.DateOfBirth.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Id", patient.Id);
            cmd.ExecuteNonQuery();

        }

        public bool DeletePatient(int id)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Patients WHERE Id=@Id";
            cmd.Parameters.AddWithValue("@Id", id);
            return cmd.ExecuteNonQuery() > 0; //Will return true if any rows where affected as ExecuteNonQuery returns rows affected
        }


        //Practitioner SQLite CRUD Commands

        public List<Practitioner> LoadAllPractitioners()
        {
            var list = new List<Practitioner>();
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, Specialty, Phone, Email, DateOfBirth FROM Practitioners ";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) 
            {
                list.Add(new Practitioner()
                {
                    Id = rdr.GetInt32(0),
                    Name = rdr.GetString(1),
                    Specialty = rdr.IsDBNull(2) ? null : rdr.GetString(2),
                    Phone = rdr.IsDBNull(3) ? null : rdr.GetString(3),
                    Email = rdr.IsDBNull(4) ? null : rdr.GetString(4),
                    DateOfBirth = DateTime.ParseExact(rdr.GetString(5),"yyyy-MM-dd",null)
                });
            }
            return list;
        }

        public void InsertPractitioner(Practitioner practitioner)
        {
            using var conn = OpenConnection();
            using var tx = conn.BeginTransaction();
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"
INSERT INTO Practitioners (Name, Specialty, Phone, Email, DateOfBirth)
VALUES (@Name, @Specialty, @Phone, @Email, @Dob);
SELECT last_insert_rowid();
"; 
            cmd.Parameters.AddWithValue("@Name", practitioner.Name);
            cmd.Parameters.AddWithValue("@Specialty", (object?)practitioner.Specialty ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object?)practitioner.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)practitioner.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Dob", practitioner.DateOfBirth.ToString("yyyy-MM-dd"));

            var newId = Convert.ToInt32(cmd.ExecuteScalar());
            tx.Commit();
            practitioner.Id = newId;
        }

        public void UpdatePractitioner(Practitioner practitioner)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
UPDATE Practitioners
SET Name=@Name, Specialty=@Specialty, Phone=@Phone, Email=@Email, DateOfBirth=@Dob
WHERE Id=@Id;
";
            cmd.Parameters.AddWithValue("@Name", practitioner.Name);
            cmd.Parameters.AddWithValue("@Specialty", (object?)practitioner.Specialty ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object?)practitioner.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)practitioner.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Dob", practitioner.DateOfBirth.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Id", practitioner.Id);
            cmd.ExecuteNonQuery();

        }

        public bool DeletePractitioner(int id)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Practitioners WHERE Id=@Id";
            cmd.Parameters.AddWithValue("@Id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        //Practitioner SQLite CRUD Commands

        public List<Appointment> LoadAllAppointments()
        {
            var list = new List<Appointment>();
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, PatientId, PractitionerId, StartTime, Duration, ClinicalIndication FROM Appointments";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Appointment()
                {
                    Id = rdr.GetInt32(0),
                    PatientId = rdr.GetInt32(1),
                    PractitionerId = rdr.GetInt32(2),
                    StartTime = DateTime.ParseExact(rdr.GetString(3),"o",null,System.Globalization.DateTimeStyles.RoundtripKind),
                    Duration = rdr.GetInt32(4),
                    ClinicalIndication = rdr.GetString(5)
                }) ;
            }
            return list;
        }

        public List<AppointmentSummary> LoadAppointmentSummaries()
        {
            var list = new List<AppointmentSummary>();
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT
a.Id,
p.Name AS PatientName,
pr.Name AS PractitionerName,
a.StartTime,
a.Duration,
a.ClinicalIndication
FROM Appointments a
JOIN Patients p ON p.Id = a.PatientId
JOIN Practitioners pr ON pr.Id = a.PractitionerId
";
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new AppointmentSummary()
                {
                    Id = rdr.GetInt32(0),
                    PatientName = rdr.GetString(1),
                    PractitionerName = rdr.GetString(2),
                    StartTime = DateTime.Parse(rdr.GetString(3)),
                    Duration = rdr.GetInt32(4),
                    ClinicalIndication = rdr.GetString(5)
                });
            }
            return list;
        }

        public void InsertAppointment(Appointment appointment)
        {
            using var conn = OpenConnection();
            using var tx = conn.BeginTransaction();
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"
INSERT INTO Appointments (PatientId, PractitionerId, StartTime, Duration, ClinicalIndication)
VALUES (@PatientId, @PractitionerId, @StartTime, @Duration, @ClinicalIndication);
SELECT last_insert_rowid();
";
            cmd.Parameters.AddWithValue("@PatientId", appointment.PatientId);
            cmd.Parameters.AddWithValue("@PractitionerId", appointment.PractitionerId);
            cmd.Parameters.AddWithValue("@StartTime", appointment.StartTime.ToUniversalTime().ToString("o"));
            cmd.Parameters.AddWithValue("@Duration", appointment.Duration);
            cmd.Parameters.AddWithValue("@ClinicalIndication", appointment.ClinicalIndication);

            var newId = Convert.ToInt32(cmd.ExecuteScalar());
            tx.Commit();
            appointment.Id = newId;
        }

        public void UpdateAppointment(Appointment appointment)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
UPDATE Appointments
SET PatientId=@PatientId, PractitionerId=@PractitionerId, StartTime=@StartTime, Duration=@Duration, ClinicalIndication=@ClinicalIndication
WHERE Id=@Id;
";
            cmd.Parameters.AddWithValue("@PatientId", appointment.PatientId);
            cmd.Parameters.AddWithValue("@PractitionerId", appointment.PractitionerId);
            cmd.Parameters.AddWithValue("@StartTime", appointment.StartTime.ToUniversalTime().ToString("o"));
            cmd.Parameters.AddWithValue("@Duration", appointment.Duration);
            cmd.Parameters.AddWithValue("@ClinicalIndication", appointment.ClinicalIndication);
            cmd.Parameters.AddWithValue("@Id", appointment.Id);
            cmd.ExecuteNonQuery();

        }

        public bool DeleteAppointment(int id)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Appointments WHERE Id=@Id";
            cmd.Parameters.AddWithValue("@Id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

    }
}
