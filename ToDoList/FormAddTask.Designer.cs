namespace ToDoList
{
    partial class FormAddTask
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
            this.LabelAddTask = new System.Windows.Forms.Label();
            this.panelup2 = new System.Windows.Forms.Panel();
            this.LabelTaskName = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LabelDateAndTime = new System.Windows.Forms.Label();
            this.LabelDescription = new System.Windows.Forms.Label();
            this.TextBoxTitle = new System.Windows.Forms.TextBox();
            this.TextBoxDescription = new System.Windows.Forms.TextBox();
            this.DateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.ButtonSave = new System.Windows.Forms.Button();
            this.ButtonCancel = new System.Windows.Forms.Button();
            this.panelup2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // LabelAddTask
            // 
            this.LabelAddTask.AutoSize = true;
            this.LabelAddTask.Font = new System.Drawing.Font("Copperplate Gothic Bold", 16F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelAddTask.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(252)))));
            this.LabelAddTask.Location = new System.Drawing.Point(20, 20);
            this.LabelAddTask.Name = "LabelAddTask";
            this.LabelAddTask.Size = new System.Drawing.Size(287, 35);
            this.LabelAddTask.TabIndex = 0;
            this.LabelAddTask.Text = "add a new task";
            this.LabelAddTask.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelup2
            // 
            this.panelup2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(182)))), ((int)(((byte)(3)))));
            this.panelup2.Controls.Add(this.LabelAddTask);
            this.panelup2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelup2.Location = new System.Drawing.Point(0, 0);
            this.panelup2.Name = "panelup2";
            this.panelup2.Size = new System.Drawing.Size(578, 71);
            this.panelup2.TabIndex = 1;
            // 
            // LabelTaskName
            // 
            this.LabelTaskName.AutoSize = true;
            this.LabelTaskName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(182)))), ((int)(((byte)(3)))));
            this.LabelTaskName.Font = new System.Drawing.Font("Copperplate Gothic Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelTaskName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(252)))));
            this.LabelTaskName.Location = new System.Drawing.Point(22, 26);
            this.LabelTaskName.Name = "LabelTaskName";
            this.LabelTaskName.Size = new System.Drawing.Size(111, 20);
            this.LabelTaskName.TabIndex = 2;
            this.LabelTaskName.Text = "task name";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(133)))), ((int)(((byte)(90)))));
            this.panel1.Controls.Add(this.LabelDateAndTime);
            this.panel1.Controls.Add(this.LabelDescription);
            this.panel1.Controls.Add(this.LabelTaskName);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 71);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(158, 373);
            this.panel1.TabIndex = 3;
            // 
            // LabelDateAndTime
            // 
            this.LabelDateAndTime.AutoSize = true;
            this.LabelDateAndTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(182)))), ((int)(((byte)(3)))));
            this.LabelDateAndTime.Font = new System.Drawing.Font("Copperplate Gothic Bold", 9F);
            this.LabelDateAndTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(252)))));
            this.LabelDateAndTime.Location = new System.Drawing.Point(6, 186);
            this.LabelDateAndTime.Name = "LabelDateAndTime";
            this.LabelDateAndTime.Size = new System.Drawing.Size(146, 20);
            this.LabelDateAndTime.TabIndex = 4;
            this.LabelDateAndTime.Text = "date and time";
            // 
            // LabelDescription
            // 
            this.LabelDescription.AutoSize = true;
            this.LabelDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(182)))), ((int)(((byte)(3)))));
            this.LabelDescription.Font = new System.Drawing.Font("Copperplate Gothic Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(254)))), ((int)(((byte)(252)))));
            this.LabelDescription.Location = new System.Drawing.Point(12, 74);
            this.LabelDescription.Name = "LabelDescription";
            this.LabelDescription.Size = new System.Drawing.Size(130, 20);
            this.LabelDescription.TabIndex = 3;
            this.LabelDescription.Text = "Description";
            // 
            // TextBoxTitle
            // 
            this.TextBoxTitle.Location = new System.Drawing.Point(167, 91);
            this.TextBoxTitle.Name = "TextBoxTitle";
            this.TextBoxTitle.Size = new System.Drawing.Size(399, 26);
            this.TextBoxTitle.TabIndex = 4;
            // 
            // TextBoxDescription
            // 
            this.TextBoxDescription.Location = new System.Drawing.Point(168, 139);
            this.TextBoxDescription.Multiline = true;
            this.TextBoxDescription.Name = "TextBoxDescription";
            this.TextBoxDescription.Size = new System.Drawing.Size(398, 92);
            this.TextBoxDescription.TabIndex = 5;
            // 
            // DateTimePicker
            // 
            this.DateTimePicker.CustomFormat = "dd.MM.yyyy HH:mm";
            this.DateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateTimePicker.Location = new System.Drawing.Point(168, 251);
            this.DateTimePicker.Name = "DateTimePicker";
            this.DateTimePicker.ShowUpDown = true;
            this.DateTimePicker.Size = new System.Drawing.Size(398, 26);
            this.DateTimePicker.TabIndex = 6;
            // 
            // ButtonSave
            // 
            this.ButtonSave.Location = new System.Drawing.Point(399, 372);
            this.ButtonSave.Name = "ButtonSave";
            this.ButtonSave.Size = new System.Drawing.Size(79, 60);
            this.ButtonSave.TabIndex = 7;
            this.ButtonSave.Text = "save";
            this.ButtonSave.UseVisualStyleBackColor = true;
            this.ButtonSave.Click += new System.EventHandler(this.ButtonSave_Click);
            // 
            // ButtonCancel
            // 
            this.ButtonCancel.Location = new System.Drawing.Point(484, 372);
            this.ButtonCancel.Name = "ButtonCancel";
            this.ButtonCancel.Size = new System.Drawing.Size(79, 60);
            this.ButtonCancel.TabIndex = 8;
            this.ButtonCancel.Text = "Cancel";
            this.ButtonCancel.UseVisualStyleBackColor = true;
            this.ButtonCancel.Click += new System.EventHandler(this.ButtonCancel_Click);
            // 
            // FormAddTask
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(159)))), ((int)(((byte)(148)))));
            this.ClientSize = new System.Drawing.Size(578, 444);
            this.Controls.Add(this.ButtonCancel);
            this.Controls.Add(this.ButtonSave);
            this.Controls.Add(this.DateTimePicker);
            this.Controls.Add(this.TextBoxDescription);
            this.Controls.Add(this.TextBoxTitle);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelup2);
            this.Name = "FormAddTask";
            this.Text = "FormAddTask";
            this.panelup2.ResumeLayout(false);
            this.panelup2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LabelAddTask;
        private System.Windows.Forms.Panel panelup2;
        private System.Windows.Forms.Label LabelTaskName;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label LabelDescription;
        private System.Windows.Forms.TextBox TextBoxTitle;
        private System.Windows.Forms.TextBox TextBoxDescription;
        private System.Windows.Forms.Label LabelDateAndTime;
        private System.Windows.Forms.DateTimePicker DateTimePicker;
        private System.Windows.Forms.Button ButtonSave;
        private System.Windows.Forms.Button ButtonCancel;
    }
}