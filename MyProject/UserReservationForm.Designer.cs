namespace MyProject
{
    partial class UserReservationForm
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
            this.gb_Reservation = new System.Windows.Forms.GroupBox();
            this.tb_Fullname = new System.Windows.Forms.TextBox();
            this.lbl_fullname = new System.Windows.Forms.Label();
            this.btn_ReserveNow = new System.Windows.Forms.Button();
            this.cb_End = new System.Windows.Forms.ComboBox();
            this.cb_Start = new System.Windows.Forms.ComboBox();
            this.DTP_Reservation = new System.Windows.Forms.DateTimePicker();
            this.tb_InputPurpose = new System.Windows.Forms.TextBox();
            this.lbl_End = new System.Windows.Forms.Label();
            this.lbl_Start = new System.Windows.Forms.Label();
            this.lbl_DateOfReservation = new System.Windows.Forms.Label();
            this.lbl_Purpose = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.gb_Design = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel_Slide = new System.Windows.Forms.Panel();
            this.btn_Security = new System.Windows.Forms.Button();
            this.btn_booking = new System.Windows.Forms.Button();
            this.btn_LogOut = new System.Windows.Forms.Button();
            this.btn_Reservation = new System.Windows.Forms.Button();
            this.btn_Profile = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbl_IDnumber = new System.Windows.Forms.Label();
            this.tb_IDnumber = new System.Windows.Forms.TextBox();
            this.gb_Reservation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.gb_Design.SuspendLayout();
            this.panel_Slide.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // gb_Reservation
            // 
            this.gb_Reservation.Controls.Add(this.tb_IDnumber);
            this.gb_Reservation.Controls.Add(this.lbl_IDnumber);
            this.gb_Reservation.Controls.Add(this.tb_Fullname);
            this.gb_Reservation.Controls.Add(this.lbl_fullname);
            this.gb_Reservation.Controls.Add(this.btn_ReserveNow);
            this.gb_Reservation.Controls.Add(this.cb_End);
            this.gb_Reservation.Controls.Add(this.cb_Start);
            this.gb_Reservation.Controls.Add(this.DTP_Reservation);
            this.gb_Reservation.Controls.Add(this.tb_InputPurpose);
            this.gb_Reservation.Controls.Add(this.lbl_End);
            this.gb_Reservation.Controls.Add(this.lbl_Start);
            this.gb_Reservation.Controls.Add(this.lbl_DateOfReservation);
            this.gb_Reservation.Controls.Add(this.lbl_Purpose);
            this.gb_Reservation.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Reservation.Location = new System.Drawing.Point(267, 152);
            this.gb_Reservation.Name = "gb_Reservation";
            this.gb_Reservation.Size = new System.Drawing.Size(478, 430);
            this.gb_Reservation.TabIndex = 8;
            this.gb_Reservation.TabStop = false;
            this.gb_Reservation.Text = "Reservation Form";
            this.gb_Reservation.Enter += new System.EventHandler(this.gb_Reservation_Enter);
            // 
            // tb_Fullname
            // 
            this.tb_Fullname.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Fullname.Location = new System.Drawing.Point(197, 33);
            this.tb_Fullname.Multiline = true;
            this.tb_Fullname.Name = "tb_Fullname";
            this.tb_Fullname.Size = new System.Drawing.Size(257, 37);
            this.tb_Fullname.TabIndex = 10;
            this.tb_Fullname.TextChanged += new System.EventHandler(this.tb_Username_TextChanged);
            // 
            // lbl_fullname
            // 
            this.lbl_fullname.AutoSize = true;
            this.lbl_fullname.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fullname.Location = new System.Drawing.Point(20, 47);
            this.lbl_fullname.Name = "lbl_fullname";
            this.lbl_fullname.Size = new System.Drawing.Size(75, 23);
            this.lbl_fullname.TabIndex = 9;
            this.lbl_fullname.Text = "Fullname";
            this.lbl_fullname.Click += new System.EventHandler(this.lbl_Username_Click);
            // 
            // btn_ReserveNow
            // 
            this.btn_ReserveNow.Location = new System.Drawing.Point(209, 364);
            this.btn_ReserveNow.Name = "btn_ReserveNow";
            this.btn_ReserveNow.Size = new System.Drawing.Size(245, 34);
            this.btn_ReserveNow.TabIndex = 8;
            this.btn_ReserveNow.Text = "Reserve Now";
            this.btn_ReserveNow.UseVisualStyleBackColor = true;
            this.btn_ReserveNow.Click += new System.EventHandler(this.btn_ReserveNow_Click);
            // 
            // cb_End
            // 
            this.cb_End.FormattingEnabled = true;
            this.cb_End.Items.AddRange(new object[] {
            "8:00am",
            "9:00am",
            "10:00am",
            "11:00am",
            "12:00am",
            "1:00pm",
            "2:00pm",
            "3:00pm",
            "4:00pm",
            "5:00pm"});
            this.cb_End.Location = new System.Drawing.Point(197, 265);
            this.cb_End.Name = "cb_End";
            this.cb_End.Size = new System.Drawing.Size(257, 28);
            this.cb_End.TabIndex = 7;
            this.cb_End.SelectedIndexChanged += new System.EventHandler(this.cb_End_SelectedIndexChanged);
            // 
            // cb_Start
            // 
            this.cb_Start.FormattingEnabled = true;
            this.cb_Start.Items.AddRange(new object[] {
            "8:00am",
            "9:00am",
            "10:00am",
            "11:00am",
            "12:00am",
            "1:00pm",
            "2:00pm",
            "3:00pm",
            "4:00pm",
            "5:00pm"});
            this.cb_Start.Location = new System.Drawing.Point(197, 222);
            this.cb_Start.Name = "cb_Start";
            this.cb_Start.Size = new System.Drawing.Size(257, 28);
            this.cb_Start.TabIndex = 6;
            this.cb_Start.SelectedIndexChanged += new System.EventHandler(this.cb_Start_SelectedIndexChanged);
            // 
            // DTP_Reservation
            // 
            this.DTP_Reservation.Location = new System.Drawing.Point(197, 176);
            this.DTP_Reservation.Name = "DTP_Reservation";
            this.DTP_Reservation.Size = new System.Drawing.Size(257, 26);
            this.DTP_Reservation.TabIndex = 5;
            this.DTP_Reservation.ValueChanged += new System.EventHandler(this.DTP_Reservation_ValueChanged);
            // 
            // tb_InputPurpose
            // 
            this.tb_InputPurpose.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_InputPurpose.Location = new System.Drawing.Point(197, 122);
            this.tb_InputPurpose.Multiline = true;
            this.tb_InputPurpose.Name = "tb_InputPurpose";
            this.tb_InputPurpose.Size = new System.Drawing.Size(257, 37);
            this.tb_InputPurpose.TabIndex = 4;
            this.tb_InputPurpose.TextChanged += new System.EventHandler(this.tb_InputPurpose_TextChanged);
            // 
            // lbl_End
            // 
            this.lbl_End.AutoSize = true;
            this.lbl_End.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_End.Location = new System.Drawing.Point(20, 265);
            this.lbl_End.Name = "lbl_End";
            this.lbl_End.Size = new System.Drawing.Size(76, 23);
            this.lbl_End.TabIndex = 3;
            this.lbl_End.Text = "Time End";
            this.lbl_End.Click += new System.EventHandler(this.lbl_End_Click);
            // 
            // lbl_Start
            // 
            this.lbl_Start.AutoSize = true;
            this.lbl_Start.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Start.Location = new System.Drawing.Point(20, 222);
            this.lbl_Start.Name = "lbl_Start";
            this.lbl_Start.Size = new System.Drawing.Size(78, 23);
            this.lbl_Start.TabIndex = 2;
            this.lbl_Start.Text = "Time Start";
            this.lbl_Start.Click += new System.EventHandler(this.lbl_Start_Click);
            // 
            // lbl_DateOfReservation
            // 
            this.lbl_DateOfReservation.AutoSize = true;
            this.lbl_DateOfReservation.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DateOfReservation.Location = new System.Drawing.Point(20, 176);
            this.lbl_DateOfReservation.Name = "lbl_DateOfReservation";
            this.lbl_DateOfReservation.Size = new System.Drawing.Size(144, 23);
            this.lbl_DateOfReservation.TabIndex = 1;
            this.lbl_DateOfReservation.Text = "Date of Reservation";
            this.lbl_DateOfReservation.Click += new System.EventHandler(this.lbl_DateOfReservation_Click);
            // 
            // lbl_Purpose
            // 
            this.lbl_Purpose.AutoSize = true;
            this.lbl_Purpose.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Purpose.Location = new System.Drawing.Point(20, 136);
            this.lbl_Purpose.Name = "lbl_Purpose";
            this.lbl_Purpose.Size = new System.Drawing.Size(171, 23);
            this.lbl_Purpose.TabIndex = 0;
            this.lbl_Purpose.Text = "Purpose of Reservation";
            this.lbl_Purpose.Click += new System.EventHandler(this.lbl_Purpose_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::MyProject.Properties.Resources.images__4_;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(193, 103);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(604, 529);
            this.pictureBox2.TabIndex = 7;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.groupBox1.Location = new System.Drawing.Point(193, 638);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(604, 100);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // gb_Design
            // 
            this.gb_Design.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.gb_Design.Controls.Add(this.label1);
            this.gb_Design.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Design.Location = new System.Drawing.Point(193, -3);
            this.gb_Design.Name = "gb_Design";
            this.gb_Design.Size = new System.Drawing.Size(604, 100);
            this.gb_Design.TabIndex = 5;
            this.gb_Design.TabStop = false;
            this.gb_Design.Enter += new System.EventHandler(this.gb_Design_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(107, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(340, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "UCLM Reservation Basketballcourt";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel_Slide
            // 
            this.panel_Slide.BackgroundImage = global::MyProject.Properties.Resources.BackroundTest;
            this.panel_Slide.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel_Slide.Controls.Add(this.btn_Security);
            this.panel_Slide.Controls.Add(this.btn_booking);
            this.panel_Slide.Controls.Add(this.btn_LogOut);
            this.panel_Slide.Controls.Add(this.btn_Reservation);
            this.panel_Slide.Controls.Add(this.btn_Profile);
            this.panel_Slide.Controls.Add(this.pictureBox1);
            this.panel_Slide.Location = new System.Drawing.Point(1, -3);
            this.panel_Slide.Name = "panel_Slide";
            this.panel_Slide.Size = new System.Drawing.Size(192, 741);
            this.panel_Slide.TabIndex = 4;
            this.panel_Slide.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_Slide_Paint);
            // 
            // btn_Security
            // 
            this.btn_Security.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Security.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_Security.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_Security.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Security.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Security.Location = new System.Drawing.Point(0, 278);
            this.btn_Security.Name = "btn_Security";
            this.btn_Security.Size = new System.Drawing.Size(192, 53);
            this.btn_Security.TabIndex = 11;
            this.btn_Security.Text = "Security ";
            this.btn_Security.UseVisualStyleBackColor = false;
            this.btn_Security.Click += new System.EventHandler(this.btn_Security_Click);
            // 
            // btn_booking
            // 
            this.btn_booking.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_booking.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_booking.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_booking.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_booking.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_booking.Location = new System.Drawing.Point(0, 225);
            this.btn_booking.Name = "btn_booking";
            this.btn_booking.Size = new System.Drawing.Size(192, 53);
            this.btn_booking.TabIndex = 9;
            this.btn_booking.Text = "MyBooking And Event";
            this.btn_booking.UseVisualStyleBackColor = false;
            this.btn_booking.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // btn_LogOut
            // 
            this.btn_LogOut.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_LogOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_LogOut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_LogOut.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LogOut.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_LogOut.Location = new System.Drawing.Point(0, 678);
            this.btn_LogOut.Name = "btn_LogOut";
            this.btn_LogOut.Size = new System.Drawing.Size(192, 63);
            this.btn_LogOut.TabIndex = 6;
            this.btn_LogOut.Text = "LOG OUT";
            this.btn_LogOut.UseVisualStyleBackColor = false;
            this.btn_LogOut.Click += new System.EventHandler(this.btn_LogOut_Click);
            // 
            // btn_Reservation
            // 
            this.btn_Reservation.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Reservation.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_Reservation.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_Reservation.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Reservation.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Reservation.Location = new System.Drawing.Point(0, 172);
            this.btn_Reservation.Name = "btn_Reservation";
            this.btn_Reservation.Size = new System.Drawing.Size(192, 53);
            this.btn_Reservation.TabIndex = 5;
            this.btn_Reservation.Text = "Reserve Now";
            this.btn_Reservation.UseVisualStyleBackColor = false;
            this.btn_Reservation.Click += new System.EventHandler(this.btn_Reservation_Click);
            // 
            // btn_Profile
            // 
            this.btn_Profile.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Profile.BackgroundImage = global::MyProject.Properties.Resources.logoaccount11;
            this.btn_Profile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_Profile.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_Profile.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Profile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Profile.Location = new System.Drawing.Point(0, 119);
            this.btn_Profile.Name = "btn_Profile";
            this.btn_Profile.Size = new System.Drawing.Size(192, 53);
            this.btn_Profile.TabIndex = 3;
            this.btn_Profile.Text = "   My Profile";
            this.btn_Profile.UseVisualStyleBackColor = false;
            this.btn_Profile.Click += new System.EventHandler(this.btn_Profile_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::MyProject.Properties.Resources.images_removebg_preview;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(192, 119);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // lbl_IDnumber
            // 
            this.lbl_IDnumber.AutoSize = true;
            this.lbl_IDnumber.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_IDnumber.Location = new System.Drawing.Point(20, 83);
            this.lbl_IDnumber.Name = "lbl_IDnumber";
            this.lbl_IDnumber.Size = new System.Drawing.Size(80, 23);
            this.lbl_IDnumber.TabIndex = 11;
            this.lbl_IDnumber.Text = "IDNumber";
            // 
            // tb_IDnumber
            // 
            this.tb_IDnumber.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_IDnumber.Location = new System.Drawing.Point(197, 76);
            this.tb_IDnumber.Multiline = true;
            this.tb_IDnumber.Name = "tb_IDnumber";
            this.tb_IDnumber.Size = new System.Drawing.Size(257, 37);
            this.tb_IDnumber.TabIndex = 12;
            // 
            // UserReservationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(799, 736);
            this.Controls.Add(this.gb_Reservation);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gb_Design);
            this.Controls.Add(this.panel_Slide);
            this.Name = "UserReservationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UserReservationForm";
            this.Load += new System.EventHandler(this.UserReservationForm_Load);
            this.gb_Reservation.ResumeLayout(false);
            this.gb_Reservation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.gb_Design.ResumeLayout(false);
            this.gb_Design.PerformLayout();
            this.panel_Slide.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox gb_Design;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel_Slide;
        private System.Windows.Forms.Button btn_Profile;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_Reservation;
        private System.Windows.Forms.GroupBox gb_Reservation;
        private System.Windows.Forms.Label lbl_Purpose;
        private System.Windows.Forms.Label lbl_End;
        private System.Windows.Forms.Label lbl_Start;
        private System.Windows.Forms.Label lbl_DateOfReservation;
        private System.Windows.Forms.ComboBox cb_End;
        private System.Windows.Forms.ComboBox cb_Start;
        private System.Windows.Forms.DateTimePicker DTP_Reservation;
        private System.Windows.Forms.Button btn_ReserveNow;
        private System.Windows.Forms.Button btn_LogOut;
        private System.Windows.Forms.TextBox tb_InputPurpose;
        private System.Windows.Forms.TextBox tb_Fullname;
        private System.Windows.Forms.Label lbl_fullname;
        private System.Windows.Forms.Button btn_Security;
        private System.Windows.Forms.Button btn_booking;
        private System.Windows.Forms.TextBox tb_IDnumber;
        private System.Windows.Forms.Label lbl_IDnumber;
    }
}