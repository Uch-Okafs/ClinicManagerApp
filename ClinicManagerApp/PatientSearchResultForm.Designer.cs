namespace ClinicManagerApp.UI.WinForms
{
    partial class PatientSearchResultForm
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
            PatSearchResultdataGridView = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            PatientName = new DataGridViewTextBoxColumn();
            DateOfBirth = new DataGridViewTextBoxColumn();
            ExitPatSrchFrmbutton = new Button();
            ((System.ComponentModel.ISupportInitialize)PatSearchResultdataGridView).BeginInit();
            SuspendLayout();
            // 
            // PatSearchResultdataGridView
            // 
            PatSearchResultdataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            PatSearchResultdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            PatSearchResultdataGridView.Columns.AddRange(new DataGridViewColumn[] { Id, PatientName, DateOfBirth });
            PatSearchResultdataGridView.Dock = DockStyle.Top;
            PatSearchResultdataGridView.Location = new Point(0, 0);
            PatSearchResultdataGridView.MultiSelect = false;
            PatSearchResultdataGridView.Name = "PatSearchResultdataGridView";
            PatSearchResultdataGridView.RowHeadersWidth = 51;
            PatSearchResultdataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            PatSearchResultdataGridView.Size = new Size(800, 326);
            PatSearchResultdataGridView.TabIndex = 0;
            PatSearchResultdataGridView.CellContentClick += PatSearchResultdataGridView_CellContentClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // PatientName
            // 
            PatientName.DataPropertyName = "Name";
            PatientName.HeaderText = "Name";
            PatientName.MinimumWidth = 6;
            PatientName.Name = "PatientName";
            PatientName.ReadOnly = true;
            // 
            // DateOfBirth
            // 
            DateOfBirth.DataPropertyName = "DateOfBirth";
            DateOfBirth.HeaderText = "Date of Birth";
            DateOfBirth.MinimumWidth = 6;
            DateOfBirth.Name = "DateOfBirth";
            DateOfBirth.ReadOnly = true;
            // 
            // ExitPatSrchFrmbutton
            // 
            ExitPatSrchFrmbutton.Location = new Point(321, 375);
            ExitPatSrchFrmbutton.Name = "ExitPatSrchFrmbutton";
            ExitPatSrchFrmbutton.Size = new Size(94, 29);
            ExitPatSrchFrmbutton.TabIndex = 1;
            ExitPatSrchFrmbutton.Text = "Exit";
            ExitPatSrchFrmbutton.UseVisualStyleBackColor = true;
            ExitPatSrchFrmbutton.Click += ExitPatSrchFrmbutton_Click;
            // 
            // PatientSearchResultForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ExitPatSrchFrmbutton);
            Controls.Add(PatSearchResultdataGridView);
            Name = "PatientSearchResultForm";
            Text = "PatientSearchResultForm";
            ((System.ComponentModel.ISupportInitialize)PatSearchResultdataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView PatSearchResultdataGridView;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn PatientName;
        private DataGridViewTextBoxColumn DateOfBirth;
        private Button ExitPatSrchFrmbutton;
    }
}