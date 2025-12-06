using ClinicManagerApp.Core.Models;
using ClinicManagerApp.Data.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagerApp.UI.WinForms
{
    public partial class PatientsForm : Form
    {
        private readonly BindingSource bindingSource = new BindingSource(); //creates an instance od BS to bind the forms to my db
        private BindingList<Patient> ui;
        public PatientsForm()
        {
            InitializeComponent();

            patientsGrid.AutoGenerateColumns = false;

            var patients = RuntimeStore.Instance.GetPatients();

            ui = new BindingList<Patient>(patients);

            bindingSource.DataSource = ui; //bound to the BL object to allow autorefresh on the grid

            patientsGrid.DataSource = bindingSource;
        }

        private void patientsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void ReloadPatientGrid()
        {
            var patients = RuntimeStore.Instance.GetPatients();

            ui = new BindingList<Patient>(patients);

            bindingSource.DataSource = ui; //bound to the BL object to allow autorefresh on the grid

            patientsGrid.DataSource = bindingSource;
        }



        private void PatientsForm_Load(object sender, EventArgs e)
        {


        }

        private void AddPatientBtn_Click(object sender, EventArgs e)
        {
            using var addDialogueForm = new PatientEditorForm();

            if (addDialogueForm.ShowDialog(this) != DialogResult.OK) return;
            
            RuntimeStore.Instance.AddPatient(addDialogueForm.Patient);

            ReloadPatientGrid();
        }

        private void EditPatientBtn_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is not Patient selected) //checks if a patient is selected
            {
                return;
            }

            var existing = RuntimeStore.Instance.FindPatient(selected.Id);

            if (existing == null)
            {
                MessageBox.Show("Could not find this patient", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            } //checks if the patient exists

            using var editDialogueForm = new PatientEditorForm(existing);

            if (editDialogueForm.ShowDialog(this) != DialogResult.OK) return ;
            
            RuntimeStore.Instance.UpdatePatient(editDialogueForm.Patient);

            ReloadPatientGrid();      

        }

        private void DeletePatientBtn_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is not Patient selected)
            {
                return;
            }

            RuntimeStore.Instance.DeletePatient(selected.Id);

            ReloadPatientGrid();
        }

        private void ExitPatientButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
