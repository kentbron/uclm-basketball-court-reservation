namespace MyProject
{
    partial class AdminEvent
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
            this.btn_Dashboard = new System.Windows.Forms.Button();
            this.cb_Start = new System.Windows.Forms.ComboBox();
            this.lbl_StatusApproval = new System.Windows.Forms.Label();
            this.lbl_Timeended = new System.Windows.Forms.Label();
            this.lbl_timeStart = new System.Windows.Forms.Label();
            this.dtp_ReserveDay = new System.Windows.Forms.DateTimePicker();
            this.tb_inputEvent = new System.Windows.Forms.TextBox();
            this.lbl_PurposeofBooking = new System.Windows.Forms.Label();
            this.lbl_eventDate = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_DELETE = new System.Windows.Forms.Button();
            this.btn_Update = new System.Windows.Forms.Button();
            this.btn_SAVE = new System.Windows.Forms.Button();
            this.btn_New = new System.Windows.Forms.Button();
            this.cb_TimeStart = new System.Windows.Forms.ComboBox();
            this.cb_TimeEnd = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Dashboard
            // 
            this.btn_Dashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Dashboard.Location = new System.Drawing.Point(339, 771);
            this.btn_Dashboard.Name = "btn_Dashboard";
            this.btn_Dashboard.Size = new System.Drawing.Size(206, 45);
            this.btn_Dashboard.TabIndex = 69;
            this.btn_Dashboard.Text = "DASHBOARD";
            this.btn_Dashboard.UseVisualStyleBackColor = true;
            this.btn_Dashboard.Click += new System.EventHandler(this.btn_Dashboard_Click);
            // 
            // cb_Start
            // 
            this.cb_Start.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_Start.FormattingEnabled = true;
            this.cb_Start.Items.AddRange(new object[] {
            "Actived",
            "Cancel"});
            this.cb_Start.Location = new System.Drawing.Point(173, 224);
            this.cb_Start.Name = "cb_Start";
            this.cb_Start.Size = new System.Drawing.Size(174, 28);
            this.cb_Start.TabIndex = 68;
            this.cb_Start.Text = "               Status";
            this.cb_Start.SelectedIndexChanged += new System.EventHandler(this.cb_Start_SelectedIndexChanged);
            // 
            // lbl_StatusApproval
            // 
            this.lbl_StatusApproval.AutoSize = true;
            this.lbl_StatusApproval.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_StatusApproval.Location = new System.Drawing.Point(40, 233);
            this.lbl_StatusApproval.Name = "lbl_StatusApproval";
            this.lbl_StatusApproval.Size = new System.Drawing.Size(106, 19);
            this.lbl_StatusApproval.TabIndex = 67;
            this.lbl_StatusApproval.Text = "Status Event";
            this.lbl_StatusApproval.Click += new System.EventHandler(this.lbl_StatusApproval_Click);
            // 
            // lbl_Timeended
            // 
            this.lbl_Timeended.AutoSize = true;
            this.lbl_Timeended.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Timeended.Location = new System.Drawing.Point(308, 194);
            this.lbl_Timeended.Name = "lbl_Timeended";
            this.lbl_Timeended.Size = new System.Drawing.Size(100, 19);
            this.lbl_Timeended.TabIndex = 65;
            this.lbl_Timeended.Text = "Time Ended";
            this.lbl_Timeended.Click += new System.EventHandler(this.lbl_Timeended_Click);
            // 
            // lbl_timeStart
            // 
            this.lbl_timeStart.AutoSize = true;
            this.lbl_timeStart.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_timeStart.Location = new System.Drawing.Point(40, 194);
            this.lbl_timeStart.Name = "lbl_timeStart";
            this.lbl_timeStart.Size = new System.Drawing.Size(86, 19);
            this.lbl_timeStart.TabIndex = 63;
            this.lbl_timeStart.Text = "Time Start";
            this.lbl_timeStart.Click += new System.EventHandler(this.lbl_timeStart_Click);
            // 
            // dtp_ReserveDay
            // 
            this.dtp_ReserveDay.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_ReserveDay.Location = new System.Drawing.Point(263, 130);
            this.dtp_ReserveDay.Name = "dtp_ReserveDay";
            this.dtp_ReserveDay.Size = new System.Drawing.Size(282, 26);
            this.dtp_ReserveDay.TabIndex = 62;
            this.dtp_ReserveDay.ValueChanged += new System.EventHandler(this.dtp_ReserveDay_ValueChanged);
            // 
            // tb_inputEvent
            // 
            this.tb_inputEvent.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_inputEvent.Location = new System.Drawing.Point(263, 88);
            this.tb_inputEvent.Multiline = true;
            this.tb_inputEvent.Name = "tb_inputEvent";
            this.tb_inputEvent.Size = new System.Drawing.Size(282, 36);
            this.tb_inputEvent.TabIndex = 61;
            this.tb_inputEvent.TextChanged += new System.EventHandler(this.tb_InputPurpose_TextChanged);
            // 
            // lbl_PurposeofBooking
            // 
            this.lbl_PurposeofBooking.AutoSize = true;
            this.lbl_PurposeofBooking.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_PurposeofBooking.Location = new System.Drawing.Point(40, 103);
            this.lbl_PurposeofBooking.Name = "lbl_PurposeofBooking";
            this.lbl_PurposeofBooking.Size = new System.Drawing.Size(89, 19);
            this.lbl_PurposeofBooking.TabIndex = 60;
            this.lbl_PurposeofBooking.Text = "Event Title";
            this.lbl_PurposeofBooking.Click += new System.EventHandler(this.lbl_PurposeofBooking_Click);
            // 
            // lbl_eventDate
            // 
            this.lbl_eventDate.AutoSize = true;
            this.lbl_eventDate.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_eventDate.Location = new System.Drawing.Point(40, 143);
            this.lbl_eventDate.Name = "lbl_eventDate";
            this.lbl_eventDate.Size = new System.Drawing.Size(159, 19);
            this.lbl_eventDate.TabIndex = 59;
            this.lbl_eventDate.Text = "Date of Reservation";
            this.lbl_eventDate.Click += new System.EventHandler(this.lbl_dateofBooking_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(32, 388);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(841, 377);
            this.dataGridView1.TabIndex = 57;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.groupBox1.Controls.Add(this.btn_DELETE);
            this.groupBox1.Controls.Add(this.btn_Update);
            this.groupBox1.Controls.Add(this.btn_SAVE);
            this.groupBox1.Controls.Add(this.btn_New);
            this.groupBox1.Location = new System.Drawing.Point(32, 279);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(0);
            this.groupBox1.Size = new System.Drawing.Size(840, 67);
            this.groupBox1.TabIndex = 58;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btn_DELETE
            // 
            this.btn_DELETE.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DELETE.Location = new System.Drawing.Point(658, 16);
            this.btn_DELETE.Name = "btn_DELETE";
            this.btn_DELETE.Size = new System.Drawing.Size(121, 35);
            this.btn_DELETE.TabIndex = 3;
            this.btn_DELETE.Text = "DELETE";
            this.btn_DELETE.UseVisualStyleBackColor = true;
            this.btn_DELETE.Click += new System.EventHandler(this.btn_DELETE_Click);
            // 
            // btn_Update
            // 
            this.btn_Update.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Update.Location = new System.Drawing.Point(463, 16);
            this.btn_Update.Name = "btn_Update";
            this.btn_Update.Size = new System.Drawing.Size(121, 35);
            this.btn_Update.TabIndex = 2;
            this.btn_Update.Text = "UPDATE";
            this.btn_Update.UseVisualStyleBackColor = true;
            this.btn_Update.Click += new System.EventHandler(this.btn_Update_Click);
            // 
            // btn_SAVE
            // 
            this.btn_SAVE.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SAVE.Location = new System.Drawing.Point(274, 16);
            this.btn_SAVE.Name = "btn_SAVE";
            this.btn_SAVE.Size = new System.Drawing.Size(121, 35);
            this.btn_SAVE.TabIndex = 1;
            this.btn_SAVE.Text = "SAVE";
            this.btn_SAVE.UseVisualStyleBackColor = true;
            this.btn_SAVE.Click += new System.EventHandler(this.btn_SAVE_Click);
            // 
            // btn_New
            // 
            this.btn_New.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_New.Location = new System.Drawing.Point(86, 16);
            this.btn_New.Name = "btn_New";
            this.btn_New.Size = new System.Drawing.Size(121, 35);
            this.btn_New.TabIndex = 0;
            this.btn_New.Text = "NEW";
            this.btn_New.UseVisualStyleBackColor = true;
            this.btn_New.Click += new System.EventHandler(this.btn_New_Click);
            // 
            // cb_TimeStart
            // 
            this.cb_TimeStart.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_TimeStart.FormattingEnabled = true;
            this.cb_TimeStart.Items.AddRange(new object[] {
            "8:00 am",
            "9:00 am",
            "10:00 am",
            "11:00 am",
            "12:00 pm",
            "1:00 pm",
            "2:00 pm",
            "3:00 pm",
            "4:00 pm",
            "5:00 pm"});
            this.cb_TimeStart.Location = new System.Drawing.Point(132, 185);
            this.cb_TimeStart.Name = "cb_TimeStart";
            this.cb_TimeStart.Size = new System.Drawing.Size(174, 28);
            this.cb_TimeStart.TabIndex = 70;
            // 
            // cb_TimeEnd
            // 
            this.cb_TimeEnd.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_TimeEnd.FormattingEnabled = true;
            this.cb_TimeEnd.Items.AddRange(new object[] {
            "8:00 am",
            "9:00 am",
            "10:00 am",
            "11:00 am",
            "12:00 pm",
            "1:00 pm",
            "2:00 pm",
            "3:00 pm",
            "4:00 pm",
            "5:00 pm"});
            this.cb_TimeEnd.Location = new System.Drawing.Point(414, 185);
            this.cb_TimeEnd.Name = "cb_TimeEnd";
            this.cb_TimeEnd.Size = new System.Drawing.Size(174, 28);
            this.cb_TimeEnd.TabIndex = 71;
            // 
            // AdminEvent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(899, 824);
            this.Controls.Add(this.cb_TimeEnd);
            this.Controls.Add(this.cb_TimeStart);
            this.Controls.Add(this.btn_Dashboard);
            this.Controls.Add(this.cb_Start);
            this.Controls.Add(this.lbl_StatusApproval);
            this.Controls.Add(this.lbl_Timeended);
            this.Controls.Add(this.lbl_timeStart);
            this.Controls.Add(this.dtp_ReserveDay);
            this.Controls.Add(this.tb_inputEvent);
            this.Controls.Add(this.lbl_PurposeofBooking);
            this.Controls.Add(this.lbl_eventDate);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "AdminEvent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminEvent";
            this.Load += new System.EventHandler(this.AdminEvent_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_Dashboard;
        private System.Windows.Forms.ComboBox cb_Start;
        private System.Windows.Forms.Label lbl_StatusApproval;
        private System.Windows.Forms.Label lbl_Timeended;
        private System.Windows.Forms.Label lbl_timeStart;
        private System.Windows.Forms.DateTimePicker dtp_ReserveDay;
        private System.Windows.Forms.Button btn_DELETE;
        private System.Windows.Forms.Button btn_Update;
        private System.Windows.Forms.Button btn_SAVE;
        private System.Windows.Forms.Button btn_New;
        private System.Windows.Forms.TextBox tb_inputEvent;
        private System.Windows.Forms.Label lbl_PurposeofBooking;
        private System.Windows.Forms.Label lbl_eventDate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cb_TimeStart;
        private System.Windows.Forms.ComboBox cb_TimeEnd;
    }
}