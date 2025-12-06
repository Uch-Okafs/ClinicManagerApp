using ClinicManagerApp.Core.Models;
using ClinicManagerApp.Data.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagerApp.UI.WinForms
{
    public partial class PractitionersForm : Form
    {
        private BindingList<Practitioner> ui;
        private BindingSource bindingSource = new BindingSource();
        public PractitionersForm()
        {
            InitializeComponent();
            practitionerGrid.AutoGenerateColumns = false;

            var practitioners = RuntimeStore.Instance.GetPractitioners();

            ui = new BindingList<Practitioner>(practitioners);

            bindingSource.DataSource = ui; //bound to the BL object to allow autorefresh on the grid

            practitionerGrid.DataSource = bindingSource;
        }

        public void ReloadPractitionerGrid()
        {
            var practitioners = RuntimeStore.Instance.GetPractitioners();

            ui = new BindingList<Practitioner>(practitioners);

            bindingSource.DataSource = ui; //bound to the BL object to allow autorefresh on the grid

            practitionerGrid.DataSource = bindingSource;
        }

        private void AddPractitionerBtn_Click(object sender, EventArgs e)
        {
            using var addPractitionerForm = new PractitionerEditorForm();

            if (addPractitionerForm.ShowDialog(this) != DialogResult.OK) return;
            
            RuntimeStore.Instance.AddPractitioner(addPractitionerForm.Practitioner);
            
            ReloadPractitionerGrid();
            
        }

        private void practitionerGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void EditPractitionerBtn_Click(object sender, EventArgs e)
        {

            if (bindingSource.Current is not Practitioner selected)
            {
                return;
            }

            var existing = RuntimeStore.Instance.FindPractitioner(selected.Id);

            if (existing == null)
            {
                MessageBox.Show("Could not find this practitioner","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            using var editPractitionerForm = new PractitionerEditorForm(selected);

            if (editPractitionerForm.ShowDialog(this) != DialogResult.OK) return ;

             RuntimeStore.Instance.UpdatePractitioner(editPractitionerForm.Practitioner);

            ReloadPractitionerGrid();
        }

        private void DeletePractitionerBtn_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is not Practitioner selected)
            {
                return;
            }

            RuntimeStore.Instance.DeletePractitioner(selected.Id);

            ReloadPractitionerGrid();
        }

        private void ExitPractitionerFormBtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void PractitionerDataGrid_Load(object sender, EventArgs e)
        {

        }
    }
}
