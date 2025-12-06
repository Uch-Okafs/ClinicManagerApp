namespace ClinicManagerApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            PractitionersList_Btn = new Button();
            AppointmentsList_Btn = new Button();
            label1 = new Label();
            NxtAppt_label = new Label();
            Appointments_DataGrid = new DataGridView();
            PatientList_Btn = new Button();
            SearchNametextBox = new TextBox();
            PractitionerSearchbutton = new Button();
            PatientSearchbutton = new Button();
            label2 = new Label();
            SortApptsbutton = new Button();
            ApptsSortcomboBox = new ComboBox();
            label3 = new Label();
            PatientName = new DataGridViewTextBoxColumn();
            PractitionerName = new DataGridViewTextBoxColumn();
            Duration = new DataGridViewTextBoxColumn();
            StartTime = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)Appointments_DataGrid).BeginInit();
            SuspendLayout();
            // 
            // PractitionersList_Btn
            // 
            PractitionersList_Btn.Location = new Point(12, 75);
            PractitionersList_Btn.Name = "PractitionersList_Btn";
            PractitionersList_Btn.Size = new Size(109, 29);
            PractitionersList_Btn.TabIndex = 1;
            PractitionersList_Btn.Text = "Practitioners";
            PractitionersList_Btn.UseVisualStyleBackColor = true;
            PractitionersList_Btn.Click += PractitionersList_Btn_Click;
            // 
            // AppointmentsList_Btn
            // 
            AppointmentsList_Btn.Location = new Point(12, 123);
            AppointmentsList_Btn.Name = "AppointmentsList_Btn";
            AppointmentsList_Btn.Size = new Size(120, 29);
            AppointmentsList_Btn.TabIndex = 2;
            AppointmentsList_Btn.Text = "Appointments";
            AppointmentsList_Btn.UseVisualStyleBackColor = true;
            AppointmentsList_Btn.Click += AppointmentsList_Btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(171, 102);
            label1.Name = "label1";
            label1.Size = new Size(132, 20);
            label1.TabIndex = 3;
            label1.Text = "Next Appointment";
            // 
            // NxtAppt_label
            // 
            NxtAppt_label.BorderStyle = BorderStyle.Fixed3D;
            NxtAppt_label.Location = new Point(309, 92);
            NxtAppt_label.Name = "NxtAppt_label";
            NxtAppt_label.Size = new Size(479, 30);
            NxtAppt_label.TabIndex = 4;
            NxtAppt_label.Click += NxtAppt_label_Click;
            // 
            // Appointments_DataGrid
            // 
            Appointments_DataGrid.AllowUserToAddRows = false;
            Appointments_DataGrid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(224, 224, 224);
            Appointments_DataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            Appointments_DataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            Appointments_DataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Appointments_DataGrid.Columns.AddRange(new DataGridViewColumn[] { PatientName, PractitionerName, Duration, StartTime });
            Appointments_DataGrid.Dock = DockStyle.Bottom;
            Appointments_DataGrid.Location = new Point(0, 214);
            Appointments_DataGrid.Name = "Appointments_DataGrid";
            Appointments_DataGrid.ReadOnly = true;
            Appointments_DataGrid.RowHeadersVisible = false;
            Appointments_DataGrid.RowHeadersWidth = 51;
            Appointments_DataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Appointments_DataGrid.Size = new Size(800, 236);
            Appointments_DataGrid.TabIndex = 5;
            Appointments_DataGrid.CellContentClick += Appointments_DataGrid_CellContentClick;
            // 
            // PatientList_Btn
            // 
            PatientList_Btn.Location = new Point(12, 24);
            PatientList_Btn.Name = "PatientList_Btn";
            PatientList_Btn.Size = new Size(94, 29);
            PatientList_Btn.TabIndex = 6;
            PatientList_Btn.Text = "Patients";
            PatientList_Btn.UseVisualStyleBackColor = true;
            PatientList_Btn.Click += PatientList_Btn_Click;
            // 
            // SearchNametextBox
            // 
            SearchNametextBox.Location = new Point(604, 12);
            SearchNametextBox.Name = "SearchNametextBox";
            SearchNametextBox.Size = new Size(184, 27);
            SearchNametextBox.TabIndex = 7;
            // 
            // PractitionerSearchbutton
            // 
            PractitionerSearchbutton.Location = new Point(647, 48);
            PractitionerSearchbutton.Name = "PractitionerSearchbutton";
            PractitionerSearchbutton.Size = new Size(141, 29);
            PractitionerSearchbutton.TabIndex = 8;
            PractitionerSearchbutton.Text = "Search Practitioner";
            PractitionerSearchbutton.UseVisualStyleBackColor = true;
            PractitionerSearchbutton.Click += PractitionerSearchbutton_Click;
            // 
            // PatientSearchbutton
            // 
            PatientSearchbutton.Location = new Point(508, 48);
            PatientSearchbutton.Name = "PatientSearchbutton";
            PatientSearchbutton.Size = new Size(115, 29);
            PatientSearchbutton.TabIndex = 9;
            PatientSearchbutton.Text = "Search Patient";
            PatientSearchbutton.UseVisualStyleBackColor = true;
            PatientSearchbutton.Click += PatientSearchbutton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(508, 15);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 10;
            label2.Text = "Enter Name:";
            // 
            // SortApptsbutton
            // 
            SortApptsbutton.Location = new Point(673, 145);
            SortApptsbutton.Name = "SortApptsbutton";
            SortApptsbutton.Size = new Size(94, 29);
            SortApptsbutton.TabIndex = 11;
            SortApptsbutton.Text = "Sort";
            SortApptsbutton.UseVisualStyleBackColor = true;
            SortApptsbutton.Click += SortApptsbutton_Click;
            // 
            // ApptsSortcomboBox
            // 
            ApptsSortcomboBox.FormattingEnabled = true;
            ApptsSortcomboBox.Items.AddRange(new object[] { "Patient Name", "Practitioner Name", "Duration", "Start Time" });
            ApptsSortcomboBox.Location = new Point(501, 146);
            ApptsSortcomboBox.Name = "ApptsSortcomboBox";
            ApptsSortcomboBox.Size = new Size(151, 28);
            ApptsSortcomboBox.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(341, 154);
            label3.Name = "label3";
            label3.Size = new Size(154, 20);
            label3.TabIndex = 13;
            label3.Text = "Sort Appointments By";
            // 
            // PatientName
            // 
            PatientName.DataPropertyName = "PatientName";
            PatientName.HeaderText = "Patient Name";
            PatientName.MinimumWidth = 6;
            PatientName.Name = "PatientName";
            PatientName.ReadOnly = true;
            PatientName.Width = 199;
            // 
            // PractitionerName
            // 
            PractitionerName.DataPropertyName = "PractitionerName";
            PractitionerName.HeaderText = "Practitioner Name";
            PractitionerName.MinimumWidth = 6;
            PractitionerName.Name = "PractitionerName";
            PractitionerName.ReadOnly = true;
            PractitionerName.Width = 200;
            // 
            // Duration
            // 
            Duration.DataPropertyName = "Duration";
            Duration.HeaderText = "Duration (Mins)";
            Duration.MinimumWidth = 6;
            Duration.Name = "Duration";
            Duration.ReadOnly = true;
            Duration.Width = 199;
            // 
            // StartTime
            // 
            StartTime.DataPropertyName = "StartTime";
            StartTime.HeaderText = "Start Time";
            StartTime.MinimumWidth = 6;
            StartTime.Name = "StartTime";
            StartTime.ReadOnly = true;
            StartTime.Width = 199;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(ApptsSortcomboBox);
            Controls.Add(SortApptsbutton);
            Controls.Add(label2);
            Controls.Add(PatientSearchbutton);
            Controls.Add(PractitionerSearchbutton);
            Controls.Add(SearchNametextBox);
            Controls.Add(PatientList_Btn);
            Controls.Add(Appointments_DataGrid);
            Controls.Add(NxtAppt_label);
            Controls.Add(label1);
            Controls.Add(AppointmentsList_Btn);
            Controls.Add(PractitionersList_Btn);
            Name = "MainForm";
            Text = "Clinic Manager App";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)Appointments_DataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button PractitionersList_Btn;
        private Button AppointmentsList_Btn;
        private Label label1;
        private Label NxtAppt_label;
        private DataGridView Appointments_DataGrid;
        private Button PatientList_Btn;
        private TextBox SearchNametextBox;
        private Button PractitionerSearchbutton;
        private Button PatientSearchbutton;
        private Label label2;
        private Button SortApptsbutton;
        private ComboBox ApptsSortcomboBox;
        private Label label3;
        private DataGridViewTextBoxColumn PatientName;
        private DataGridViewTextBoxColumn PractitionerName;
        private DataGridViewTextBoxColumn Duration;
        private DataGridViewTextBoxColumn StartTime;
    }
}
