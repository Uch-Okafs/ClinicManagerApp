namespace ClinicManagerApp.UI.WinForms
{
    partial class PractitionerEditorForm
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
            prcNametextBox = new TextBox();
            prcPhonetextBox = new TextBox();
            prcEmailtextBox = new TextBox();
            prcSpecialtytextBox = new TextBox();
            prcDobDateTimePicker = new DateTimePicker();
            prcEditorSavebtn = new Button();
            prcEditorExitBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(216, 36);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(216, 92);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 1;
            label2.Text = "Phone";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(216, 145);
            label3.Name = "label3";
            label3.Size = new Size(46, 20);
            label3.TabIndex = 2;
            label3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(216, 212);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 3;
            label4.Text = "Date of Birth";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(216, 279);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 4;
            label5.Text = "Specialty";
            // 
            // prcNametextBox
            // 
            prcNametextBox.Location = new Point(505, 29);
            prcNametextBox.Name = "prcNametextBox";
            prcNametextBox.Size = new Size(125, 27);
            prcNametextBox.TabIndex = 5;
            // 
            // prcPhonetextBox
            // 
            prcPhonetextBox.Location = new Point(505, 85);
            prcPhonetextBox.Name = "prcPhonetextBox";
            prcPhonetextBox.Size = new Size(125, 27);
            prcPhonetextBox.TabIndex = 6;
            // 
            // prcEmailtextBox
            // 
            prcEmailtextBox.Location = new Point(505, 142);
            prcEmailtextBox.Name = "prcEmailtextBox";
            prcEmailtextBox.Size = new Size(125, 27);
            prcEmailtextBox.TabIndex = 7;
            // 
            // prcSpecialtytextBox
            // 
            prcSpecialtytextBox.Location = new Point(505, 272);
            prcSpecialtytextBox.Name = "prcSpecialtytextBox";
            prcSpecialtytextBox.Size = new Size(125, 27);
            prcSpecialtytextBox.TabIndex = 8;
            // 
            // prcDobDateTimePicker
            // 
            prcDobDateTimePicker.Location = new Point(445, 205);
            prcDobDateTimePicker.Name = "prcDobDateTimePicker";
            prcDobDateTimePicker.Size = new Size(250, 27);
            prcDobDateTimePicker.TabIndex = 9;
            // 
            // prcEditorSavebtn
            // 
            prcEditorSavebtn.Location = new Point(199, 351);
            prcEditorSavebtn.Name = "prcEditorSavebtn";
            prcEditorSavebtn.Size = new Size(94, 29);
            prcEditorSavebtn.TabIndex = 10;
            prcEditorSavebtn.Text = "Save";
            prcEditorSavebtn.UseVisualStyleBackColor = true;
            prcEditorSavebtn.Click += prcEditorSavebtn_Click;
            // 
            // prcEditorExitBtn
            // 
            prcEditorExitBtn.Location = new Point(519, 351);
            prcEditorExitBtn.Name = "prcEditorExitBtn";
            prcEditorExitBtn.Size = new Size(94, 29);
            prcEditorExitBtn.TabIndex = 11;
            prcEditorExitBtn.Text = "Exit";
            prcEditorExitBtn.UseVisualStyleBackColor = true;
            prcEditorExitBtn.Click += prcEditorExitBtn_Click;
            // 
            // PractitionerEditorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(prcEditorExitBtn);
            Controls.Add(prcEditorSavebtn);
            Controls.Add(prcDobDateTimePicker);
            Controls.Add(prcSpecialtytextBox);
            Controls.Add(prcEmailtextBox);
            Controls.Add(prcPhonetextBox);
            Controls.Add(prcNametextBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PractitionerEditorForm";
            Text = "Practitioner Editor Form";
            Load += PractitionerEditorForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox prcNametextBox;
        private TextBox prcPhonetextBox;
        private TextBox prcEmailtextBox;
        private TextBox prcSpecialtytextBox;
        private DateTimePicker prcDobDateTimePicker;
        private Button prcEditorSavebtn;
        private Button prcEditorExitBtn;
    }
}