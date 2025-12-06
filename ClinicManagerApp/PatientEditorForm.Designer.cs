namespace ClinicManagerApp.UI.WinForms
{
    partial class PatientEditorForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            PatientDobPicker = new DateTimePicker();
            PatientsPhoneTextBox = new TextBox();
            PatientNameTextBox = new TextBox();
            PatientsEmailTextBox = new TextBox();
            PatientEditorSaveBtn = new Button();
            PatientEditorExitBtn = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(201, 35);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(201, 158);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(201, 212);
            label3.Name = "label3";
            label3.Size = new Size(94, 20);
            label3.TabIndex = 2;
            label3.Text = "Date of Birth";
            // 
            // PatientDobPicker
            // 
            PatientDobPicker.Location = new Point(382, 212);
            PatientDobPicker.Name = "PatientDobPicker";
            PatientDobPicker.Size = new Size(250, 27);
            PatientDobPicker.TabIndex = 3;
            // 
            // PatientsPhoneTextBox
            // 
            PatientsPhoneTextBox.Location = new Point(382, 90);
            PatientsPhoneTextBox.Name = "PatientsPhoneTextBox";
            PatientsPhoneTextBox.Size = new Size(125, 27);
            PatientsPhoneTextBox.TabIndex = 4;
            // 
            // PatientNameTextBox
            // 
            PatientNameTextBox.Location = new Point(382, 32);
            PatientNameTextBox.Name = "PatientNameTextBox";
            PatientNameTextBox.Size = new Size(125, 27);
            PatientNameTextBox.TabIndex = 5;
            // 
            // PatientsEmailTextBox
            // 
            PatientsEmailTextBox.Location = new Point(382, 151);
            PatientsEmailTextBox.Name = "PatientsEmailTextBox";
            PatientsEmailTextBox.Size = new Size(125, 27);
            PatientsEmailTextBox.TabIndex = 6;
            // 
            // PatientEditorSaveBtn
            // 
            PatientEditorSaveBtn.Location = new Point(201, 318);
            PatientEditorSaveBtn.Name = "PatientEditorSaveBtn";
            PatientEditorSaveBtn.Size = new Size(94, 29);
            PatientEditorSaveBtn.TabIndex = 7;
            PatientEditorSaveBtn.Text = "Save";
            PatientEditorSaveBtn.UseVisualStyleBackColor = true;
            PatientEditorSaveBtn.Click += PatientEditorSaveBtn_Click;
            // 
            // PatientEditorExitBtn
            // 
            PatientEditorExitBtn.Location = new Point(455, 318);
            PatientEditorExitBtn.Name = "PatientEditorExitBtn";
            PatientEditorExitBtn.Size = new Size(94, 29);
            PatientEditorExitBtn.TabIndex = 8;
            PatientEditorExitBtn.Text = "Exit";
            PatientEditorExitBtn.UseVisualStyleBackColor = true;
            PatientEditorExitBtn.Click += PatientEditorExitBtn_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(201, 93);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 9;
            label4.Text = "Phone";
            // 
            // PatientEditorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(PatientEditorExitBtn);
            Controls.Add(PatientEditorSaveBtn);
            Controls.Add(PatientsEmailTextBox);
            Controls.Add(PatientNameTextBox);
            Controls.Add(PatientsPhoneTextBox);
            Controls.Add(PatientDobPicker);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PatientEditorForm";
            Text = "PatientEditorForm";
            Load += PatientEditorForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private DateTimePicker PatientDobPicker;
        private TextBox PatientsPhoneTextBox;
        private TextBox PatientNameTextBox;
        private TextBox PatientsEmailTextBox;
        private Button PatientEditorSaveBtn;
        private Button PatientEditorExitBtn;
        private Label label4;
    }
}