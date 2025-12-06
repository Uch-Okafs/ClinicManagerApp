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
    public partial class AppointmentsForm : Form
    {
        private readonly BindingSource bindingSource = new BindingSource(); //creates an instance od BS to bind the forms to my db
        private BindingList<AppointmentSummary> ui;
        public AppointmentsForm()
        {
            InitializeComponent();

            AppointmentsGrid.AutoGenerateColumns = false;

            var appointmentSummaries = RuntimeStore.Instance.LoadAppointmentSummaries();

            ui = new BindingList<AppointmentSummary>(appointmentSummaries);

            bindingSource.DataSource = ui; //bound to the BL object to allow autorefresh on the grid

            AppointmentsGrid.DataSource = bindingSource;
        }

        public void ReloadAppointments()
        {
            var appoitmentSummaries = RuntimeStore.Instance.LoadAppointmentSummaries();
            ui = new BindingList<AppointmentSummary>(appoitmentSummaries);

            bindingSource.DataSource = ui; //bound to the BL object to allow autorefresh on the grid

            AppointmentsGrid.DataSource = bindingSource;

        }

        private void AppointmentsForm_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void AddAppointmentBtn_Click(object sender, EventArgs e)
        {
            var apptEditorFrm = new AppointmentEditorForm();

            if (apptEditorFrm.ShowDialog() != DialogResult.OK) return;

            RuntimeStore.Instance.AddAppointment(apptEditorFrm.Appointment);

            ReloadAppointments();
        }

        private void EditAppointmentBtn_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is not AppointmentSummary selectedSummary) return; //checks if an appointment is selected

            var existing = RuntimeStore.Instance.FindAppointment(selectedSummary.Id); //checks if selected appoitments exist

            if (existing == null)
            {
                MessageBox.Show("Could not find this apppointment", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var apptEditorFrm = new AppointmentEditorForm(existing);

            if (apptEditorFrm.ShowDialog(this) != DialogResult.OK) return;

            RuntimeStore.Instance.UpdateAppointment(apptEditorFrm.Appointment);

            ReloadAppointments();

        }

        private void ExitAppointmentFormBtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void DeleteAppointmentBtn_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is not AppointmentSummary selectedSummary) return ;

            RuntimeStore.Instance.DeleteAppointment(selectedSummary.Id);

            ReloadAppointments();
        }
    }
}
