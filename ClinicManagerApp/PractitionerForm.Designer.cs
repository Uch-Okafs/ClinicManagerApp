namespace ClinicManagerApp.UI.WinForms
{
    partial class PractitionersForm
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
            practitionerGrid = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            DateOfBirth = new DataGridViewTextBoxColumn();
            Specialty = new DataGridViewTextBoxColumn();
            AddPractitionerBtn = new Button();
            EditPractitionerBtn = new Button();
            DeletePractitionerBtn = new Button();
            ExitPractitionerFormBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)practitionerGrid).BeginInit();
            SuspendLayout();
            // 
            // practitionerGrid
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(224, 224, 224);
            practitionerGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            practitionerGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            practitionerGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            practitionerGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            practitionerGrid.Columns.AddRange(new DataGridViewColumn[] { Id, colName, Phone, Email, DateOfBirth, Specialty });
            practitionerGrid.Dock = DockStyle.Top;
            practitionerGrid.Location = new Point(0, 0);
            practitionerGrid.MultiSelect = false;
            practitionerGrid.Name = "practitionerGrid";
            practitionerGrid.RowHeadersWidth = 51;
            practitionerGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            practitionerGrid.Size = new Size(800, 335);
            practitionerGrid.TabIndex = 0;
            practitionerGrid.CellContentClick += practitionerGrid_CellContentClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            Id.ReadOnly = true;
            Id.Visible = false;
            // 
            // colName
            // 
            colName.DataPropertyName = "Name";
            colName.HeaderText = "Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            // 
            // Phone
            // 
            Phone.DataPropertyName = "Phone";
            Phone.HeaderText = "Phone";
            Phone.MinimumWidth = 6;
            Phone.Name = "Phone";
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            // 
            // DateOfBirth
            // 
            DateOfBirth.DataPropertyName = "DateOfBirth";
            DateOfBirth.HeaderText = "Date of Birth";
            DateOfBirth.MinimumWidth = 6;
            DateOfBirth.Name = "DateOfBirth";
            // 
            // Specialty
            // 
            Specialty.DataPropertyName = "Specialty";
            Specialty.HeaderText = "Specialty";
            Specialty.MinimumWidth = 6;
            Specialty.Name = "Specialty";
            // 
            // AddPractitionerBtn
            // 
            AddPractitionerBtn.Location = new Point(49, 376);
            AddPractitionerBtn.Name = "AddPractitionerBtn";
            AddPractitionerBtn.Size = new Size(94, 29);
            AddPractitionerBtn.TabIndex = 1;
            AddPractitionerBtn.Text = "Add";
            AddPractitionerBtn.UseVisualStyleBackColor = true;
            AddPractitionerBtn.Click += AddPractitionerBtn_Click;
            // 
            // EditPractitionerBtn
            // 
            EditPractitionerBtn.Location = new Point(205, 376);
            EditPractitionerBtn.Name = "EditPractitionerBtn";
            EditPractitionerBtn.Size = new Size(94, 29);
            EditPractitionerBtn.TabIndex = 2;
            EditPractitionerBtn.Text = "Edit";
            EditPractitionerBtn.UseVisualStyleBackColor = true;
            EditPractitionerBtn.Click += EditPractitionerBtn_Click;
            // 
            // DeletePractitionerBtn
            // 
            DeletePractitionerBtn.Location = new Point(433, 376);
            DeletePractitionerBtn.Name = "DeletePractitionerBtn";
            DeletePractitionerBtn.Size = new Size(94, 29);
            DeletePractitionerBtn.TabIndex = 3;
            DeletePractitionerBtn.Text = "Delete";
            DeletePractitionerBtn.UseVisualStyleBackColor = true;
            DeletePractitionerBtn.Click += DeletePractitionerBtn_Click;
            // 
            // ExitPractitionerFormBtn
            // 
            ExitPractitionerFormBtn.Location = new Point(624, 376);
            ExitPractitionerFormBtn.Name = "ExitPractitionerFormBtn";
            ExitPractitionerFormBtn.Size = new Size(94, 29);
            ExitPractitionerFormBtn.TabIndex = 4;
            ExitPractitionerFormBtn.Text = "Exit";
            ExitPractitionerFormBtn.UseVisualStyleBackColor = true;
            ExitPractitionerFormBtn.Click += ExitPractitionerFormBtn_Click;
            // 
            // PractitionersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ExitPractitionerFormBtn);
            Controls.Add(DeletePractitionerBtn);
            Controls.Add(EditPractitionerBtn);
            Controls.Add(AddPractitionerBtn);
            Controls.Add(practitionerGrid);
            Name = "PractitionersForm";
            Text = "Practitioner Form";
            Load += PractitionerDataGrid_Load;
            ((System.ComponentModel.ISupportInitialize)practitionerGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView practitionerGrid;
        private Button AddPractitionerBtn;
        private Button EditPractitionerBtn;
        private Button DeletePractitionerBtn;
        private Button ExitPractitionerFormBtn;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn Phone;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn DateOfBirth;
        private DataGridViewTextBoxColumn Specialty;
    }
}