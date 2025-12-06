using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicManagerApp.Core.Models;

namespace ClinicManagerApp.UI.WinForms
{
    public partial class PatientEditorForm : Form
    {
        private readonly Regex
            NameRegex = new Regex(@"^\p{L}[\p{L}′ -]{2,80}$", RegexOptions.Compiled);

        private readonly Regex
            EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        private readonly Regex
            PhoneRegex = new Regex(@"^\+?\d{7,15}$");

        public Patient Patient { get; private set; } 
        //the private keyword ensures that only methods with the patienteditor form can assign a new patient object
        public PatientEditorForm()
        {
            InitializeComponent();
            Patient = new Patient();
        }

        public PatientEditorForm(Patient existing)
        {
            InitializeComponent();
            Patient = new Patient
            {
                Id = existing.Id,
                Name = existing.Name,
                Phone = existing.Phone,
                Email = existing.Email,
                DateOfBirth = existing.DateOfBirth,
            };
            //fetches the details of the selected patient and prefills the controls with it
            PatientNameTextBox.Text = Patient.Name;
            PatientsPhoneTextBox.Text = Patient.Phone;
            PatientsEmailTextBox.Text = Patient.Email;
            PatientDobPicker.Value = Patient.DateOfBirth;

        }

        private void PatientEditorForm_Load(object sender, EventArgs e)
        {

        }

        private void PatientEditorSaveBtn_Click(object sender, EventArgs e)
        {
            string name = PatientNameTextBox.Text.Trim();
            string phone = PatientsPhoneTextBox.Text.Trim();
            string email = PatientsEmailTextBox.Text.Trim();
            DateTime dob = PatientDobPicker.Value.Date;

            if (string.IsNullOrWhiteSpace(name) || !NameRegex.IsMatch(name))
            {
                MessageBox.Show("Please Enter valid Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PatientNameTextBox.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(phone) && !PhoneRegex.IsMatch(phone))
            {
                MessageBox.Show("Please Enter valid Phone Number 7-15 Digits", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PatientsPhoneTextBox.Focus();
                return;
            }


            if (!string.IsNullOrWhiteSpace(email) && !EmailRegex.IsMatch(email))
            {
                MessageBox.Show("Please Enter a Valid Email Address", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PatientsEmailTextBox.Focus();
                return;
            }


            if (dob > DateTime.Today)
            {
                MessageBox.Show("Date of Birth Cannot be in the Future", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PatientDobPicker.Focus();
                return;
            }


            Patient.Name = name;
            Patient.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone;
            Patient.Email = string.IsNullOrWhiteSpace(email) ? null : email;
            Patient.DateOfBirth = dob;

            DialogResult = DialogResult.OK;
        }

        private void PatientEditorExitBtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
