namespace ClinicManagerApp.UI.WinForms
{
    partial class PractitionerSearchResultForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PrcSearchResultdataGridView = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            PractitionerName = new DataGridViewTextBoxColumn();
            Specialty = new DataGridViewTextBoxColumn();
            ExitPrcSrchFrmbutton = new Button();
            ((System.ComponentModel.ISupportInitialize)PrcSearchResultdataGridView).BeginInit();
            SuspendLayout();
            // 
            // PrcSearchResultdataGridView
            // 
            PrcSearchResultdataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            PrcSearchResultdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            PrcSearchResultdataGridView.Columns.AddRange(new DataGridViewColumn[] { Id, PractitionerName, Specialty });
            PrcSearchResultdataGridView.Dock = DockStyle.Top;
            PrcSearchResultdataGridView.Location = new Point(0, 0);
            PrcSearchResultdataGridView.Name = "PrcSearchResultdataGridView";
            PrcSearchResultdataGridView.RowHeadersWidth = 51;
            PrcSearchResultdataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            PrcSearchResultdataGridView.Size = new Size(800, 343);
            PrcSearchResultdataGridView.TabIndex = 0;
            PrcSearchResultdataGridView.CellContentClick += PrcSearchResultdataGridView_CellContentClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // PractitionerName
            // 
            PractitionerName.DataPropertyName = "Name";
            PractitionerName.HeaderText = "Name";
            PractitionerName.MinimumWidth = 6;
            PractitionerName.Name = "PractitionerName";
            PractitionerName.ReadOnly = true;
            // 
            // Specialty
            // 
            Specialty.DataPropertyName = "Specialty";
            Specialty.HeaderText = "Specialty";
            Specialty.MinimumWidth = 6;
            Specialty.Name = "Specialty";
            Specialty.ReadOnly = true;
            // 
            // ExitPrcSrchFrmbutton
            // 
            ExitPrcSrchFrmbutton.Location = new Point(331, 382);
            ExitPrcSrchFrmbutton.Name = "ExitPrcSrchFrmbutton";
            ExitPrcSrchFrmbutton.Size = new Size(94, 29);
            ExitPrcSrchFrmbutton.TabIndex = 1;
            ExitPrcSrchFrmbutton.Text = "Exit";
            ExitPrcSrchFrmbutton.UseVisualStyleBackColor = true;
            ExitPrcSrchFrmbutton.Click += ExitPrcSrchFrmbutton_Click;
            // 
            // PractitionerSearchResultForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ExitPrcSrchFrmbutton);
            Controls.Add(PrcSearchResultdataGridView);
            Name = "PractitionerSearchResultForm";
            Text = "PractitionerSearchResultForm";
            ((System.ComponentModel.ISupportInitialize)PrcSearchResultdataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView PrcSearchResultdataGridView;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn PractitionerName;
        private DataGridViewTextBoxColumn Specialty;
        private Button ExitPrcSrchFrmbutton;
    }
}