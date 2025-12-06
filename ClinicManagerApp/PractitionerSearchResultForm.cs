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
    public partial class PractitionerSearchResultForm : Form
    {
        public PractitionerSearchResultForm(List<Practitioner> results)
        {
            InitializeComponent();

            PrcSearchResultdataGridView.AutoGenerateColumns = false;

            PrcSearchResultdataGridView.DataSource = results;
            
        }

        private void PrcSearchResultdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ExitPrcSrchFrmbutton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
