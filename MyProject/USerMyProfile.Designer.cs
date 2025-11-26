namespace MyProject
{
    partial class USerMyProfile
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
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.tb_Email = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cb_selectYear = new System.Windows.Forms.ComboBox();
            this.cb_InputCourse = new System.Windows.Forms.ComboBox();
            this.tb_InputID = new System.Windows.Forms.TextBox();
            this.lbl_year = new System.Windows.Forms.Label();
            this.lbl_Course = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lbl_IDNumber = new System.Windows.Forms.Label();
            this.lbl_Birthdate = new System.Windows.Forms.Label();
            this.tb_ChangeLastname = new System.Windows.Forms.TextBox();
            this.lbl_LastName = new System.Windows.Forms.Label();
            this.lbl_Firstname = new System.Windows.Forms.Label();
            this.tb_ChangeFirstname = new System.Windows.Forms.TextBox();
            this.panel_UpperDesign = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel_Slide = new System.Windows.Forms.Panel();
            this.btn_Security = new System.Windows.Forms.Button();
            this.btn_booking = new System.Windows.Forms.Button();
            this.btn_Reservation = new System.Windows.Forms.Button();
            this.btn_LogOut = new System.Windows.Forms.Button();
            this.btn_Profile = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_update = new System.Windows.Forms.Button();
            this.groupBox3.SuspendLayout();
            this.panel_UpperDesign.SuspendLayout();
            this.panel_Slide.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(334, 191);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker1.TabIndex = 18;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // tb_Email
            // 
            this.tb_Email.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Email.Location = new System.Drawing.Point(207, 131);
            this.tb_Email.Multiline = true;
            this.tb_Email.Name = "tb_Email";
            this.tb_Email.Size = new System.Drawing.Size(207, 33);
            this.tb_Email.TabIndex = 13;
            this.tb_Email.TextChanged += new System.EventHandler(this.tb_Email_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "Email";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // cb_selectYear
            // 
            this.cb_selectYear.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_selectYear.FormattingEnabled = true;
            this.cb_selectYear.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4"});
            this.cb_selectYear.Location = new System.Drawing.Point(207, 101);
            this.cb_selectYear.Name = "cb_selectYear";
            this.cb_selectYear.Size = new System.Drawing.Size(104, 24);
            this.cb_selectYear.TabIndex = 11;
            this.cb_selectYear.Text = "Year";
            this.cb_selectYear.SelectedIndexChanged += new System.EventHandler(this.cb_selectYear_SelectedIndexChanged);
            // 
            // cb_InputCourse
            // 
            this.cb_InputCourse.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_InputCourse.FormattingEnabled = true;
            this.cb_InputCourse.Items.AddRange(new object[] {
            "BACHELOR  OF  CUSTOMS ADMINISTATION",
            "BACHELOR OF  INFORMATION TECHNOLOGY"});
            this.cb_InputCourse.Location = new System.Drawing.Point(207, 68);
            this.cb_InputCourse.Name = "cb_InputCourse";
            this.cb_InputCourse.Size = new System.Drawing.Size(207, 24);
            this.cb_InputCourse.TabIndex = 10;
            this.cb_InputCourse.Text = "Select Course  ";
            this.cb_InputCourse.SelectedIndexChanged += new System.EventHandler(this.cb_InputCourse_SelectedIndexChanged);
            // 
            // tb_InputID
            // 
            this.tb_InputID.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_InputID.Location = new System.Drawing.Point(207, 28);
            this.tb_InputID.Multiline = true;
            this.tb_InputID.Name = "tb_InputID";
            this.tb_InputID.Size = new System.Drawing.Size(207, 33);
            this.tb_InputID.TabIndex = 8;
            this.tb_InputID.TextChanged += new System.EventHandler(this.tb_InputID_TextChanged);
            // 
            // lbl_year
            // 
            this.lbl_year.AutoSize = true;
            this.lbl_year.Location = new System.Drawing.Point(30, 103);
            this.lbl_year.Name = "lbl_year";
            this.lbl_year.Size = new System.Drawing.Size(61, 13);
            this.lbl_year.TabIndex = 9;
            this.lbl_year.Text = "Year  Level";
            this.lbl_year.Click += new System.EventHandler(this.lbl_year_Click);
            // 
            // lbl_Course
            // 
            this.lbl_Course.AutoSize = true;
            this.lbl_Course.Location = new System.Drawing.Point(30, 71);
            this.lbl_Course.Name = "lbl_Course";
            this.lbl_Course.Size = new System.Drawing.Size(40, 13);
            this.lbl_Course.TabIndex = 8;
            this.lbl_Course.Text = "Course";
            this.lbl_Course.Click += new System.EventHandler(this.lbl_Course_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tb_Email);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.cb_selectYear);
            this.groupBox3.Controls.Add(this.cb_InputCourse);
            this.groupBox3.Controls.Add(this.tb_InputID);
            this.groupBox3.Controls.Add(this.lbl_year);
            this.groupBox3.Controls.Add(this.lbl_Course);
            this.groupBox3.Controls.Add(this.lbl_IDNumber);
            this.groupBox3.Location = new System.Drawing.Point(223, 226);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(434, 165);
            this.groupBox3.TabIndex = 17;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Student Info";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // lbl_IDNumber
            // 
            this.lbl_IDNumber.AutoSize = true;
            this.lbl_IDNumber.Location = new System.Drawing.Point(30, 40);
            this.lbl_IDNumber.Name = "lbl_IDNumber";
            this.lbl_IDNumber.Size = new System.Drawing.Size(58, 13);
            this.lbl_IDNumber.TabIndex = 8;
            this.lbl_IDNumber.Text = "ID Number";
            this.lbl_IDNumber.Click += new System.EventHandler(this.lbl_IDNumber_Click);
            // 
            // lbl_Birthdate
            // 
            this.lbl_Birthdate.AutoSize = true;
            this.lbl_Birthdate.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Birthdate.Location = new System.Drawing.Point(230, 189);
            this.lbl_Birthdate.Name = "lbl_Birthdate";
            this.lbl_Birthdate.Size = new System.Drawing.Size(95, 22);
            this.lbl_Birthdate.TabIndex = 16;
            this.lbl_Birthdate.Text = "Birthdate";
            this.lbl_Birthdate.Click += new System.EventHandler(this.lbl_Birthdate_Click);
            // 
            // tb_ChangeLastname
            // 
            this.tb_ChangeLastname.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_ChangeLastname.Location = new System.Drawing.Point(339, 136);
            this.tb_ChangeLastname.Multiline = true;
            this.tb_ChangeLastname.Name = "tb_ChangeLastname";
            this.tb_ChangeLastname.Size = new System.Drawing.Size(179, 33);
            this.tb_ChangeLastname.TabIndex = 15;
            this.tb_ChangeLastname.TextChanged += new System.EventHandler(this.tb_ChangeLastname_TextChanged);
            // 
            // lbl_LastName
            // 
            this.lbl_LastName.AutoSize = true;
            this.lbl_LastName.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_LastName.Location = new System.Drawing.Point(232, 147);
            this.lbl_LastName.Name = "lbl_LastName";
            this.lbl_LastName.Size = new System.Drawing.Size(101, 22);
            this.lbl_LastName.TabIndex = 12;
            this.lbl_LastName.Text = "Lastname";
            this.lbl_LastName.Click += new System.EventHandler(this.lbl_LastName_Click);
            // 
            // lbl_Firstname
            // 
            this.lbl_Firstname.AutoSize = true;
            this.lbl_Firstname.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Firstname.Location = new System.Drawing.Point(230, 108);
            this.lbl_Firstname.Name = "lbl_Firstname";
            this.lbl_Firstname.Size = new System.Drawing.Size(103, 22);
            this.lbl_Firstname.TabIndex = 11;
            this.lbl_Firstname.Text = "Firstname";
            this.lbl_Firstname.Click += new System.EventHandler(this.lbl_Firstname_Click);
            // 
            // tb_ChangeFirstname
            // 
            this.tb_ChangeFirstname.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_ChangeFirstname.Location = new System.Drawing.Point(339, 97);
            this.tb_ChangeFirstname.Multiline = true;
            this.tb_ChangeFirstname.Name = "tb_ChangeFirstname";
            this.tb_ChangeFirstname.Size = new System.Drawing.Size(179, 33);
            this.tb_ChangeFirstname.TabIndex = 14;
            this.tb_ChangeFirstname.TextChanged += new System.EventHandler(this.tb_ChangeFirstname_TextChanged);
            // 
            // panel_UpperDesign
            // 
            this.panel_UpperDesign.BackgroundImage = global::MyProject.Properties.Resources.BackroundTest;
            this.panel_UpperDesign.Controls.Add(this.label1);
            this.panel_UpperDesign.Location = new System.Drawing.Point(201, 2);
            this.panel_UpperDesign.Name = "panel_UpperDesign";
            this.panel_UpperDesign.Size = new System.Drawing.Size(736, 75);
            this.panel_UpperDesign.TabIndex = 13;
            this.panel_UpperDesign.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_UpperDesign_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Image = global::MyProject.Properties.Resources.BackroundTest;
            this.label1.Location = new System.Drawing.Point(294, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "MY PROFILE";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel_Slide
            // 
            this.panel_Slide.BackgroundImage = global::MyProject.Properties.Resources.BackroundTest;
            this.panel_Slide.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel_Slide.Controls.Add(this.btn_Security);
            this.panel_Slide.Controls.Add(this.btn_booking);
            this.panel_Slide.Controls.Add(this.btn_Reservation);
            this.panel_Slide.Controls.Add(this.btn_LogOut);
            this.panel_Slide.Controls.Add(this.btn_Profile);
            this.panel_Slide.Controls.Add(this.pictureBox1);
            this.panel_Slide.Location = new System.Drawing.Point(3, 2);
            this.panel_Slide.Name = "panel_Slide";
            this.panel_Slide.Size = new System.Drawing.Size(192, 741);
            this.panel_Slide.TabIndex = 19;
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
            this.btn_Security.TabIndex = 10;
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
            this.btn_booking.Click += new System.EventHandler(this.button1_Click);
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
            this.btn_Reservation.TabIndex = 8;
            this.btn_Reservation.Text = "Reserve Now";
            this.btn_Reservation.UseVisualStyleBackColor = false;
            this.btn_Reservation.Click += new System.EventHandler(this.btn_Reservation_Click);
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
            this.btn_LogOut.TabIndex = 7;
            this.btn_LogOut.Text = "LOG OUT";
            this.btn_LogOut.UseVisualStyleBackColor = false;
            this.btn_LogOut.Click += new System.EventHandler(this.btn_LogOut_Click);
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
            // btn_update
            // 
            this.btn_update.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_update.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_update.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_update.Location = new System.Drawing.Point(430, 440);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(192, 63);
            this.btn_update.TabIndex = 10;
            this.btn_update.Text = "Update";
            this.btn_update.UseVisualStyleBackColor = false;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // USerMyProfile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 755);
            this.Controls.Add(this.btn_update);
            this.Controls.Add(this.panel_Slide);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.lbl_Birthdate);
            this.Controls.Add(this.tb_ChangeLastname);
            this.Controls.Add(this.panel_UpperDesign);
            this.Controls.Add(this.lbl_LastName);
            this.Controls.Add(this.lbl_Firstname);
            this.Controls.Add(this.tb_ChangeFirstname);
            this.Name = "USerMyProfile";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MyProfile";
            this.Load += new System.EventHandler(this.MyProfile_Load);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.panel_UpperDesign.ResumeLayout(false);
            this.panel_UpperDesign.PerformLayout();
            this.panel_Slide.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox tb_Email;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cb_selectYear;
        private System.Windows.Forms.ComboBox cb_InputCourse;
        private System.Windows.Forms.TextBox tb_InputID;
        private System.Windows.Forms.Label lbl_year;
        private System.Windows.Forms.Label lbl_Course;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lbl_IDNumber;
        private System.Windows.Forms.Label lbl_Birthdate;
        private System.Windows.Forms.TextBox tb_ChangeLastname;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel_UpperDesign;
        private System.Windows.Forms.Label lbl_LastName;
        private System.Windows.Forms.Label lbl_Firstname;
        private System.Windows.Forms.TextBox tb_ChangeFirstname;
        private System.Windows.Forms.Panel panel_Slide;
        private System.Windows.Forms.Button btn_Profile;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_LogOut;
        private System.Windows.Forms.Button btn_Reservation;
        private System.Windows.Forms.Button btn_booking;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Button btn_Security;
    }
}