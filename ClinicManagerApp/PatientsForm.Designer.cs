namespace ClinicManagerApp.UI.WinForms
{
    partial class PatientsForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            patientsGrid = new DataGridView();
            ColId = new DataGridViewTextBoxColumn();
            ColName = new DataGridViewTextBoxColumn();
            ColPhone = new DataGridViewTextBoxColumn();
            ColEmail = new DataGridViewTextBoxColumn();
            ColDob = new DataGridViewTextBoxColumn();
            AddPatientBtn = new Button();
            EditPatientBtn = new Button();
            DeletePatientBtn = new Button();
            ExitPatientButton = new Button();
            ((System.ComponentModel.ISupportInitialize)patientsGrid).BeginInit();
            SuspendLayout();
            // 
            // patientsGrid
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(224, 224, 224);
            patientsGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            patientsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            patientsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            patientsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            patientsGrid.Columns.AddRange(new DataGridViewColumn[] { ColId, ColName, ColPhone, ColEmail, ColDob });
            patientsGrid.Dock = DockStyle.Top;
            patientsGrid.Location = new Point(0, 0);
            patientsGrid.MultiSelect = false;
            patientsGrid.Name = "patientsGrid";
            patientsGrid.ReadOnly = true;
            patientsGrid.RowHeadersWidth = 51;
            patientsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            patientsGrid.Size = new Size(841, 341);
            patientsGrid.TabIndex = 0;
            patientsGrid.CellContentClick += patientsGrid_CellContentClick;
            // 
            // ColId
            // 
            ColId.DataPropertyName = "Id";
            ColId.HeaderText = "Id";
            ColId.MinimumWidth = 6;
            ColId.Name = "ColId";
            ColId.ReadOnly = true;
            ColId.Visible = false;
            // 
            // ColName
            // 
            ColName.DataPropertyName = "Name";
            ColName.HeaderText = "Name";
            ColName.MinimumWidth = 6;
            ColName.Name = "ColName";
            ColName.ReadOnly = true;
            // 
            // ColPhone
            // 
            ColPhone.DataPropertyName = "Phone";
            ColPhone.HeaderText = "Phone";
            ColPhone.MinimumWidth = 6;
            ColPhone.Name = "ColPhone";
            ColPhone.ReadOnly = true;
            // 
            // ColEmail
            // 
            ColEmail.DataPropertyName = "Email";
            ColEmail.HeaderText = "Email";
            ColEmail.MinimumWidth = 6;
            ColEmail.Name = "ColEmail";
            ColEmail.ReadOnly = true;
            // 
            // ColDob
            // 
            ColDob.DataPropertyName = "DateOfBirth";
            ColDob.HeaderText = "Date of Birth";
            ColDob.MinimumWidth = 6;
            ColDob.Name = "ColDob";
            ColDob.ReadOnly = true;
            // 
            // AddPatientBtn
            // 
            AddPatientBtn.Location = new Point(49, 403);
            AddPatientBtn.Name = "AddPatientBtn";
            AddPatientBtn.Size = new Size(94, 29);
            AddPatientBtn.TabIndex = 1;
            AddPatientBtn.Text = "Add";
            AddPatientBtn.UseVisualStyleBackColor = true;
            AddPatientBtn.Click += AddPatientBtn_Click;
            // 
            // EditPatientBtn
            // 
            EditPatientBtn.Location = new Point(228, 403);
            EditPatientBtn.Name = "EditPatientBtn";
            EditPatientBtn.Size = new Size(94, 29);
            EditPatientBtn.TabIndex = 2;
            EditPatientBtn.Text = "Edit";
            EditPatientBtn.UseVisualStyleBackColor = true;
            EditPatientBtn.Click += EditPatientBtn_Click;
            // 
            // DeletePatientBtn
            // 
            DeletePatientBtn.Location = new Point(451, 403);
            DeletePatientBtn.Name = "DeletePatientBtn";
            DeletePatientBtn.Size = new Size(94, 29);
            DeletePatientBtn.TabIndex = 3;
            DeletePatientBtn.Text = "Delete";
            DeletePatientBtn.UseVisualStyleBackColor = true;
            DeletePatientBtn.Click += DeletePatientBtn_Click;
            // 
            // ExitPatientButton
            // 
            ExitPatientButton.Location = new Point(652, 403);
            ExitPatientButton.Name = "ExitPatientButton";
            ExitPatientButton.Size = new Size(94, 29);
            ExitPatientButton.TabIndex = 4;
            ExitPatientButton.Text = "Exit";
            ExitPatientButton.UseVisualStyleBackColor = true;
            ExitPatientButton.Click += ExitPatientButton_Click;
            // 
            // PatientsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(841, 472);
            Controls.Add(ExitPatientButton);
            Controls.Add(DeletePatientBtn);
            Controls.Add(EditPatientBtn);
            Controls.Add(AddPatientBtn);
            Controls.Add(patientsGrid);
            Name = "PatientsForm";
            Text = "Patients Form";
            Load += PatientsForm_Load;
            ((System.ComponentModel.ISupportInitialize)patientsGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView patientsGrid;
        private Button AddPatientBtn;
        private Button EditPatientBtn;
        private Button DeletePatientBtn;
        private Button ExitPatientButton;
        private DataGridViewTextBoxColumn ColId;
        private DataGridViewTextBoxColumn ColName;
        private DataGridViewTextBoxColumn ColPhone;
        private DataGridViewTextBoxColumn ColEmail;
        private DataGridViewTextBoxColumn ColDob;
    }
}