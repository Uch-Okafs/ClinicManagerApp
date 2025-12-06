using ClinicManagerApp.Core.Models;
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

namespace ClinicManagerApp.UI.WinForms
{
    public partial class PractitionerEditorForm : Form
    {
        private readonly Regex
            NameRegex = new Regex(@"^[A-Za-zÀ-ÖØ–öø–ÿ′ -]{2,80}$", RegexOptions.Compiled);

        private readonly Regex
            EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        private readonly Regex
            PhoneRegex = new Regex(@"^\+?\d{7,15}$");

        public Practitioner Practitioner { get; private set; }
        public PractitionerEditorForm()
        {
            InitializeComponent();
            Practitioner = new Practitioner();

        }

        public PractitionerEditorForm(Practitioner existing)
        {
            InitializeComponent();
            Practitioner = new Practitioner
            {
                Id = existing.Id,
                Name = existing.Name,
                Email = existing.Email,
                Phone = existing.Phone,
                DateOfBirth = existing.DateOfBirth,
                Specialty = existing.Specialty,
            };

            prcNametextBox.Text = existing.Name;
            prcEmailtextBox.Text = existing.Email;
            prcPhonetextBox.Text = existing.Phone;
            prcDobDateTimePicker.Value = existing.DateOfBirth;
            prcSpecialtytextBox.Text = existing.Specialty;

        }

        private void PractitionerEditorForm_Load(object sender, EventArgs e)
        {

        }

        private void prcEditorSavebtn_Click(object sender, EventArgs e)
        {
            string name = prcNametextBox.Text.Trim();
            string phone = prcPhonetextBox.Text.Trim();
            string email = prcEmailtextBox.Text.Trim();
            DateTime dob = prcDobDateTimePicker.Value.Date;
            string specialty = prcSpecialtytextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || !NameRegex.IsMatch(name))
            {
                MessageBox.Show("Please Enter valid Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                prcNametextBox.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(phone) && !PhoneRegex.IsMatch(phone))
            {
                MessageBox.Show("Please Enter valid Phone Number 7-15 Digits", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                prcPhonetextBox.Focus();
                return;
            }


            if (!string.IsNullOrWhiteSpace(email) && !EmailRegex.IsMatch(email))
            {
                MessageBox.Show("Please Enter a Valid Email Address", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                prcEmailtextBox.Focus();
                return;
            }


            if (dob > DateTime.Today)
            {
                MessageBox.Show("Date of Birth Cannot be in the Future", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                prcDobDateTimePicker.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(specialty))
            {
                MessageBox.Show("Please Enter Practitioners Specialty", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                prcSpecialtytextBox.Focus();
                return;
            }


            Practitioner.Name = name;
            Practitioner.Email = string.IsNullOrWhiteSpace(email) ? null : email;
            Practitioner.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone;
            Practitioner.DateOfBirth = dob;
            Practitioner.Specialty = string.IsNullOrWhiteSpace(specialty) ? null : specialty;

            DialogResult = DialogResult.OK;
        }

        private void prcEditorExitBtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
