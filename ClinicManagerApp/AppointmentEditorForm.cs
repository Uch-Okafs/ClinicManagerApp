using ClinicManagerApp.Core.Models;
using ClinicManagerApp.Data.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagerApp.UI.WinForms
{
    public partial class AppointmentEditorForm : Form
    {
        public Appointment Appointment { get; private set; }

        private readonly BindingSource patientBS = new BindingSource();
        private readonly BindingSource practitionerBS = new BindingSource();
        public AppointmentEditorForm()
        {
            InitializeComponent();

            var patients = RuntimeStore.Instance.Patients;
            var practitioners = RuntimeStore.Instance.Practitioners;

            var patientBL = new BindingList<Patient>(patients);
            var practitionerBL = new BindingList<Practitioner>(practitioners);

            patientBS.DataSource = patientBL;
            practitionerBS.DataSource = practitionerBL;

            patientCombBox.DataSource = patientBS;
            practitionerCombobox.DataSource = practitionerBS;

            Appointment = new Appointment();

            patientCombBox.SelectedIndex = -1;
            practitionerCombobox.SelectedIndex = -1;
            STdateTimePicker.Value = DateTime.Now;

        }

        public AppointmentEditorForm(Appointment existing)
        {
            InitializeComponent();

            var patients = RuntimeStore.Instance.Patients;
            var practitioners = RuntimeStore.Instance.Practitioners;

            var patientBL = new BindingList<Patient>(patients);
            var practitionerBL = new BindingList<Practitioner>(practitioners);

            patientBS.DataSource = patientBL;
            practitionerBS.DataSource = practitionerBL;
            patientCombBox.DataSource = patientBS;
            practitionerCombobox.DataSource = practitionerBS;

            Appointment = new Appointment
            {   
                Id = existing.Id,
                PatientId = existing.PatientId,
                PractitionerId = existing.PractitionerId,
                Duration = existing.Duration,
                StartTime = existing.StartTime,
                ClinicalIndication = existing.ClinicalIndication,
            };
            patientCombBox.SelectedValue = Appointment.PatientId;
            practitionerCombobox.SelectedValue = Appointment.PractitionerId;
            durationtextBox.Text = Appointment.Duration.ToString();
            STdateTimePicker.Value = Appointment.StartTime;
            cIndicationtextBox.Text = Appointment.ClinicalIndication;

        }

        private void AppointmentEditorForm_Load(object sender, EventArgs e)
        {

        }

        private void SaveApptEditorBtn_Click(object sender, EventArgs e)
        {
            if (patientCombBox.SelectedValue == null || practitionerCombobox.SelectedValue == null)
            {
                MessageBox.Show("Please Select a Patient and Practitioner");
                return;
            }

            if (!int.TryParse(durationtextBox.Text, out var duration) || duration <= 0 )
            {
                MessageBox.Show("Duration Must be a Positive Number");
                return;
            }

            if (string.IsNullOrWhiteSpace(cIndicationtextBox.Text))
            {
                MessageBox.Show("Please Include Clinical Indication for this Appointment");
                return;
            }

            Appointment.PatientId = (int)patientCombBox.SelectedValue;
            Appointment.PractitionerId = (int)practitionerCombobox.SelectedValue;
            Appointment.Duration = int.Parse(durationtextBox.Text);
            Appointment.StartTime = STdateTimePicker.Value;
            Appointment.ClinicalIndication = cIndicationtextBox.Text.Trim();

            DialogResult = DialogResult.OK;
        }

        private void CloseEditorFormBtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
