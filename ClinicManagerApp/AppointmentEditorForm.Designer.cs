namespace ClinicManagerApp.UI.WinForms
{
    partial class AppointmentEditorForm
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
            label4 = new Label();
            label5 = new Label();
            durationtextBox = new TextBox();
            cIndicationtextBox = new TextBox();
            SaveApptEditorBtn = new Button();
            CloseEditorFormBtn = new Button();
            STdateTimePicker = new DateTimePicker();
            patientCombBox = new ComboBox();
            practitionerCombobox = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(200, 16);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 0;
            label1.Text = "Patient Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(200, 69);
            label2.Name = "label2";
            label2.Size = new Size(129, 20);
            label2.TabIndex = 1;
            label2.Text = "Practitioner Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(200, 126);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 2;
            label3.Text = "Duration";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(200, 193);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 3;
            label4.Text = "Start Time";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(200, 264);
            label5.Name = "label5";
            label5.Size = new Size(127, 20);
            label5.TabIndex = 4;
            label5.Text = "Clinical Indication";
            // 
            // durationtextBox
            // 
            durationtextBox.Location = new Point(488, 119);
            durationtextBox.Name = "durationtextBox";
            durationtextBox.Size = new Size(268, 27);
            durationtextBox.TabIndex = 7;
            // 
            // cIndicationtextBox
            // 
            cIndicationtextBox.Location = new Point(488, 257);
            cIndicationtextBox.Name = "cIndicationtextBox";
            cIndicationtextBox.Size = new Size(268, 27);
            cIndicationtextBox.TabIndex = 9;
            // 
            // SaveApptEditorBtn
            // 
            SaveApptEditorBtn.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SaveApptEditorBtn.Location = new Point(176, 340);
            SaveApptEditorBtn.Name = "SaveApptEditorBtn";
            SaveApptEditorBtn.Size = new Size(94, 29);
            SaveApptEditorBtn.TabIndex = 10;
            SaveApptEditorBtn.Text = "Save";
            SaveApptEditorBtn.UseVisualStyleBackColor = true;
            SaveApptEditorBtn.Click += SaveApptEditorBtn_Click;
            // 
            // CloseEditorFormBtn
            // 
            CloseEditorFormBtn.Location = new Point(507, 340);
            CloseEditorFormBtn.Name = "CloseEditorFormBtn";
            CloseEditorFormBtn.Size = new Size(94, 29);
            CloseEditorFormBtn.TabIndex = 11;
            CloseEditorFormBtn.Text = "Exit";
            CloseEditorFormBtn.UseVisualStyleBackColor = true;
            CloseEditorFormBtn.Click += CloseEditorFormBtn_Click;
            // 
            // STdateTimePicker
            // 
            STdateTimePicker.CustomFormat = "dd/MM/yyyy HH:mm";
            STdateTimePicker.Format = DateTimePickerFormat.Custom;
            STdateTimePicker.Location = new Point(488, 186);
            STdateTimePicker.Name = "STdateTimePicker";
            STdateTimePicker.Size = new Size(250, 27);
            STdateTimePicker.TabIndex = 12;
            // 
            // patientCombBox
            // 
            patientCombBox.DisplayMember = "Name";
            patientCombBox.FormattingEnabled = true;
            patientCombBox.Location = new Point(488, 8);
            patientCombBox.Name = "patientCombBox";
            patientCombBox.Size = new Size(151, 28);
            patientCombBox.TabIndex = 13;
            patientCombBox.ValueMember = "Id";
            // 
            // practitionerCombobox
            // 
            practitionerCombobox.DisplayMember = "Name";
            practitionerCombobox.FormattingEnabled = true;
            practitionerCombobox.Location = new Point(488, 61);
            practitionerCombobox.Name = "practitionerCombobox";
            practitionerCombobox.Size = new Size(151, 28);
            practitionerCombobox.TabIndex = 14;
            practitionerCombobox.ValueMember = "Id";
            // 
            // AppointmentEditorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(practitionerCombobox);
            Controls.Add(patientCombBox);
            Controls.Add(STdateTimePicker);
            Controls.Add(CloseEditorFormBtn);
            Controls.Add(SaveApptEditorBtn);
            Controls.Add(cIndicationtextBox);
            Controls.Add(durationtextBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AppointmentEditorForm";
            Text = "Apointment Editor Form";
            Load += AppointmentEditorForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox durationtextBox;
        private TextBox cIndicationtextBox;
        private Button SaveApptEditorBtn;
        private Button CloseEditorFormBtn;
        private DateTimePicker STdateTimePicker;
        private ComboBox patientCombBox;
        private ComboBox practitionerCombobox;
    }
}