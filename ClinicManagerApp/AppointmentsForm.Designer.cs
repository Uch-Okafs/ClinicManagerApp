namespace ClinicManagerApp.UI.WinForms
{
    partial class AppointmentsForm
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
            AppointmentsGrid = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            PatientName = new DataGridViewTextBoxColumn();
            PractitionerName = new DataGridViewTextBoxColumn();
            StartTime = new DataGridViewTextBoxColumn();
            Duration = new DataGridViewTextBoxColumn();
            ClinicalIndication = new DataGridViewTextBoxColumn();
            AddAppointmentBtn = new Button();
            EditAppointmentBtn = new Button();
            DeleteAppointmentBtn = new Button();
            ExitAppointmentFormBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)AppointmentsGrid).BeginInit();
            SuspendLayout();
            // 
            // AppointmentsGrid
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(224, 224, 224);
            AppointmentsGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            AppointmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            AppointmentsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            AppointmentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            AppointmentsGrid.Columns.AddRange(new DataGridViewColumn[] { Id, PatientName, PractitionerName, StartTime, Duration, ClinicalIndication });
            AppointmentsGrid.Dock = DockStyle.Top;
            AppointmentsGrid.Location = new Point(0, 0);
            AppointmentsGrid.MultiSelect = false;
            AppointmentsGrid.Name = "AppointmentsGrid";
            AppointmentsGrid.RowHeadersWidth = 51;
            AppointmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            AppointmentsGrid.Size = new Size(800, 332);
            AppointmentsGrid.TabIndex = 0;
            AppointmentsGrid.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            Id.Visible = false;
            // 
            // PatientName
            // 
            PatientName.DataPropertyName = "PatientName";
            PatientName.HeaderText = "Patient Name";
            PatientName.MinimumWidth = 6;
            PatientName.Name = "PatientName";
            // 
            // PractitionerName
            // 
            PractitionerName.DataPropertyName = "PractitionerName";
            PractitionerName.HeaderText = "Practitioner Name";
            PractitionerName.MinimumWidth = 6;
            PractitionerName.Name = "PractitionerName";
            // 
            // StartTime
            // 
            StartTime.DataPropertyName = "StartTime";
            StartTime.HeaderText = "Start Time";
            StartTime.MinimumWidth = 6;
            StartTime.Name = "StartTime";
            // 
            // Duration
            // 
            Duration.DataPropertyName = "Duration";
            Duration.HeaderText = "Duration";
            Duration.MinimumWidth = 6;
            Duration.Name = "Duration";
            // 
            // ClinicalIndication
            // 
            ClinicalIndication.DataPropertyName = "ClinicalIndication";
            ClinicalIndication.HeaderText = "Clinical Indication";
            ClinicalIndication.MinimumWidth = 6;
            ClinicalIndication.Name = "ClinicalIndication";
            // 
            // AddAppointmentBtn
            // 
            AddAppointmentBtn.Location = new Point(12, 375);
            AddAppointmentBtn.Name = "AddAppointmentBtn";
            AddAppointmentBtn.Size = new Size(94, 29);
            AddAppointmentBtn.TabIndex = 1;
            AddAppointmentBtn.Text = "Add";
            AddAppointmentBtn.UseVisualStyleBackColor = true;
            AddAppointmentBtn.Click += AddAppointmentBtn_Click;
            // 
            // EditAppointmentBtn
            // 
            EditAppointmentBtn.Location = new Point(206, 375);
            EditAppointmentBtn.Name = "EditAppointmentBtn";
            EditAppointmentBtn.Size = new Size(94, 29);
            EditAppointmentBtn.TabIndex = 2;
            EditAppointmentBtn.Text = "Edit";
            EditAppointmentBtn.UseVisualStyleBackColor = true;
            EditAppointmentBtn.Click += EditAppointmentBtn_Click;
            // 
            // DeleteAppointmentBtn
            // 
            DeleteAppointmentBtn.Location = new Point(409, 375);
            DeleteAppointmentBtn.Name = "DeleteAppointmentBtn";
            DeleteAppointmentBtn.Size = new Size(94, 29);
            DeleteAppointmentBtn.TabIndex = 3;
            DeleteAppointmentBtn.Text = "Delete";
            DeleteAppointmentBtn.UseVisualStyleBackColor = true;
            DeleteAppointmentBtn.Click += DeleteAppointmentBtn_Click;
            // 
            // ExitAppointmentFormBtn
            // 
            ExitAppointmentFormBtn.Location = new Point(616, 375);
            ExitAppointmentFormBtn.Name = "ExitAppointmentFormBtn";
            ExitAppointmentFormBtn.Size = new Size(94, 29);
            ExitAppointmentFormBtn.TabIndex = 4;
            ExitAppointmentFormBtn.Text = "Exit";
            ExitAppointmentFormBtn.UseVisualStyleBackColor = true;
            ExitAppointmentFormBtn.Click += ExitAppointmentFormBtn_Click;
            // 
            // AppointmentsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ExitAppointmentFormBtn);
            Controls.Add(DeleteAppointmentBtn);
            Controls.Add(EditAppointmentBtn);
            Controls.Add(AddAppointmentBtn);
            Controls.Add(AppointmentsGrid);
            Name = "AppointmentsForm";
            Text = "AppointmentsForm";
            Load += AppointmentsForm_Load;
            ((System.ComponentModel.ISupportInitialize)AppointmentsGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView AppointmentsGrid;
        private Button AddAppointmentBtn;
        private Button EditAppointmentBtn;
        private Button DeleteAppointmentBtn;
        private Button ExitAppointmentFormBtn;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn PatientName;
        private DataGridViewTextBoxColumn PractitionerName;
        private DataGridViewTextBoxColumn StartTime;
        private DataGridViewTextBoxColumn Duration;
        private DataGridViewTextBoxColumn ClinicalIndication;
    }
}