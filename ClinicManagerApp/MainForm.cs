using ClinicManagerApp.Core.Models;
using ClinicManagerApp.Data.Services;
using ClinicManagerApp.UI.WinForms;
using System.ComponentModel;
using System.Windows.Forms;

namespace ClinicManagerApp
{
    public partial class MainForm : Form
    {
        private readonly BindingSource bindingSource = new BindingSource(); //creates an instance od BS to bind the forms to my db
        private BindingList<AppointmentSummary> ui;
        public MainForm()
        {
            InitializeComponent();

            this.Load += MainForm_Load;

            Appointments_DataGrid.AutoGenerateColumns = false;

            var appoitmentSummaries = RuntimeStore.Instance.LoadAppointmentSummaries();
            ui = new BindingList<AppointmentSummary>(appoitmentSummaries);

            bindingSource.DataSource = ui; //bound to the BL object to allow autorefresh on the grid

            Appointments_DataGrid.DataSource = bindingSource;

        }

        public void ReloadAppointmentsGrid()
        {
            var appoitmentSummaries = RuntimeStore.Instance.LoadAppointmentSummaries();
            ui = new BindingList<AppointmentSummary>(appoitmentSummaries);

            bindingSource.DataSource = ui; //bound to the BL object to allow autorefresh on the grid

        }

        private void PatientList_Btn_Click(object sender, EventArgs e)
        {
            var ptForm = new PatientsForm();
            ptForm.ShowDialog();

        }


        private void PractitionersList_Btn_Click(object sender, EventArgs e)
        {
            var prcForm = new PractitionersForm();
            prcForm.ShowDialog();
        }

        private void AppointmentsList_Btn_Click(object sender, EventArgs e)
        {

            var apptForm = new AppointmentsForm();
            apptForm.ShowDialog();

            RefreshNextAppoitmentLabel();
            ReloadAppointmentsGrid();
        }

        private void RefreshNextAppoitmentLabel()
        {
            var currentTime = DateTime.UtcNow;
            var nxtAppt = RuntimeStore.Instance.GetNextUpcomingAppointment(currentTime);

            if (nxtAppt == null)
            {
                NxtAppt_label.Text = "No Upcoming Appointments";
            }
            else
            {
                NxtAppt_label.Text = $"{nxtAppt.PatientName} with {nxtAppt.PractitionerName} at {nxtAppt.StartTime:t}";
            }


        }

        private void Appointments_DataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshNextAppoitmentLabel();
            ReloadAppointmentsGrid();
        }

        private void NxtAppt_label_Click(object sender, EventArgs e)
        {

        }

        private void PatientSearchbutton_Click(object sender, EventArgs e)
        {
            var query = SearchNametextBox.Text;

            var matches = RuntimeStore.Instance.SearchPatientsByName(query);

            if (matches == null || matches.Count == 0)
            {
                MessageBox.Show($"No patients by name {query} was found", "Search Patients", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ptSearchResults = new PatientSearchResultForm(matches);
            ptSearchResults.ShowDialog(this);
        }

        private void PractitionerSearchbutton_Click(object sender, EventArgs e)
        {
            var query = SearchNametextBox.Text;

            var matches = RuntimeStore.Instance.SearchPractitionersByName(query);

            if (matches == null || matches.Count == 0)
            {
                MessageBox.Show($"No practitioners by name {query} was found", "Search Practitionerss", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ptSearchResults = new PractitionerSearchResultForm(matches);
            ptSearchResults.ShowDialog(this);
        }

        private void SortApptsbutton_Click(object sender, EventArgs e)
        {
            if (ApptsSortcomboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a sort option");
            }

            List<AppointmentSummary> list = new List<AppointmentSummary>();

            string selected = ApptsSortcomboBox.SelectedItem.ToString();

            if (selected == "Patient Name")
            {
                list =RuntimeStore.Instance.GetAppointmentsSortedByPatientName();
            }
            else if (selected == "Practitioner Name")
            {
                list = RuntimeStore.Instance.GetAppointmentsSortedByPractitionerName();
            }
            else if (selected == "Duration")
            {
                list = RuntimeStore.Instance.GetAppointmentsSortedByDuration();
            }
            else if (selected == "Start Time")
            {
                list = RuntimeStore.Instance.GetAppointmentsSortedByStartTime();
            }

            bindingSource.DataSource = new BindingList<AppointmentSummary>(list);
                
        }
    }
}
