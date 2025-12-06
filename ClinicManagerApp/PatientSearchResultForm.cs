using ClinicManagerApp.Core.Models;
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
    public partial class PatientSearchResultForm : Form
    {
        public PatientSearchResultForm(List<Patient> results)
        {
            InitializeComponent();

            PatSearchResultdataGridView.AutoGenerateColumns = false;

            PatSearchResultdataGridView.DataSource = results;
        }

        private void PatSearchResultdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ExitPatSrchFrmbutton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
