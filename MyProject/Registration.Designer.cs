namespace MyProject
{
    partial class Registration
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btn_NEXT = new System.Windows.Forms.Button();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tb_Email = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cb_selectYear = new System.Windows.Forms.ComboBox();
            this.cb_InputCourse = new System.Windows.Forms.ComboBox();
            this.tb_InputID = new System.Windows.Forms.TextBox();
            this.lbl_year = new System.Windows.Forms.Label();
            this.lbl_Course = new System.Windows.Forms.Label();
            this.lbl_IDNumber = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cb_Gender = new System.Windows.Forms.ComboBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lbl_Birthdate = new System.Windows.Forms.Label();
            this.tb_InputLastname = new System.Windows.Forms.TextBox();
            this.lbl_Lastname = new System.Windows.Forms.Label();
            this.tb_InputUserName = new System.Windows.Forms.TextBox();
            this.lbl_Firstname = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.dateTimePicker1);
            this.groupBox1.Controls.Add(this.lbl_Birthdate);
            this.groupBox1.Controls.Add(this.tb_InputLastname);
            this.groupBox1.Controls.Add(this.lbl_Lastname);
            this.groupBox1.Controls.Add(this.tb_InputUserName);
            this.groupBox1.Controls.Add(this.lbl_Firstname);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(91, 126);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(551, 647);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "REGISTRATION";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btn_NEXT);
            this.groupBox4.Controls.Add(this.btn_Cancel);
            this.groupBox4.Location = new System.Drawing.Point(215, 559);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(270, 52);
            this.groupBox4.TabIndex = 7;
            this.groupBox4.TabStop = false;
            this.groupBox4.Enter += new System.EventHandler(this.groupBox4_Enter);
            // 
            // btn_NEXT
            // 
            this.btn_NEXT.Location = new System.Drawing.Point(144, 17);
            this.btn_NEXT.Name = "btn_NEXT";
            this.btn_NEXT.Size = new System.Drawing.Size(108, 29);
            this.btn_NEXT.TabIndex = 9;
            this.btn_NEXT.Text = "NEXT";
            this.btn_NEXT.UseVisualStyleBackColor = true;
            this.btn_NEXT.Click += new System.EventHandler(this.btn_NEXT_Click);
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.Location = new System.Drawing.Point(30, 17);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(108, 29);
            this.btn_Cancel.TabIndex = 8;
            this.btn_Cancel.Text = "CANCEL";
            this.btn_Cancel.UseVisualStyleBackColor = true;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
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
            this.groupBox3.Location = new System.Drawing.Point(67, 367);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(434, 165);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Student Info";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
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
            this.label2.Size = new System.Drawing.Size(61, 22);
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
            this.lbl_year.Size = new System.Drawing.Size(112, 22);
            this.lbl_year.TabIndex = 9;
            this.lbl_year.Text = "Year  Level";
            this.lbl_year.Click += new System.EventHandler(this.lbl_year_Click);
            // 
            // lbl_Course
            // 
            this.lbl_Course.AutoSize = true;
            this.lbl_Course.Location = new System.Drawing.Point(30, 71);
            this.lbl_Course.Name = "lbl_Course";
            this.lbl_Course.Size = new System.Drawing.Size(78, 22);
            this.lbl_Course.TabIndex = 8;
            this.lbl_Course.Text = "Course";
            this.lbl_Course.Click += new System.EventHandler(this.lbl_Course_Click);
            // 
            // lbl_IDNumber
            // 
            this.lbl_IDNumber.AutoSize = true;
            this.lbl_IDNumber.Location = new System.Drawing.Point(30, 40);
            this.lbl_IDNumber.Name = "lbl_IDNumber";
            this.lbl_IDNumber.Size = new System.Drawing.Size(107, 22);
            this.lbl_IDNumber.TabIndex = 8;
            this.lbl_IDNumber.Text = "ID Number";
            this.lbl_IDNumber.Click += new System.EventHandler(this.lbl_IDNumber_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cb_Gender);
            this.groupBox2.Location = new System.Drawing.Point(139, 233);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(354, 118);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "GENDER";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // cb_Gender
            // 
            this.cb_Gender.FormattingEnabled = true;
            this.cb_Gender.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Other"});
            this.cb_Gender.Location = new System.Drawing.Point(131, 52);
            this.cb_Gender.Name = "cb_Gender";
            this.cb_Gender.Size = new System.Drawing.Size(211, 30);
            this.cb_Gender.TabIndex = 0;
            this.cb_Gender.SelectedIndexChanged += new System.EventHandler(this.cb_Gender_SelectedIndexChanged);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Location = new System.Drawing.Point(203, 182);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(282, 26);
            this.dateTimePicker1.TabIndex = 5;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // lbl_Birthdate
            // 
            this.lbl_Birthdate.AutoSize = true;
            this.lbl_Birthdate.Location = new System.Drawing.Point(63, 187);
            this.lbl_Birthdate.Name = "lbl_Birthdate";
            this.lbl_Birthdate.Size = new System.Drawing.Size(120, 22);
            this.lbl_Birthdate.TabIndex = 4;
            this.lbl_Birthdate.Text = "BIRTHDATE";
            this.lbl_Birthdate.Click += new System.EventHandler(this.lbl_Birthdate_Click);
            // 
            // tb_InputLastname
            // 
            this.tb_InputLastname.Location = new System.Drawing.Point(203, 129);
            this.tb_InputLastname.Multiline = true;
            this.tb_InputLastname.Name = "tb_InputLastname";
            this.tb_InputLastname.Size = new System.Drawing.Size(282, 32);
            this.tb_InputLastname.TabIndex = 3;
            this.tb_InputLastname.TextChanged += new System.EventHandler(this.tb_InputLastname_TextChanged);
            // 
            // lbl_Lastname
            // 
            this.lbl_Lastname.AutoSize = true;
            this.lbl_Lastname.Location = new System.Drawing.Point(63, 139);
            this.lbl_Lastname.Name = "lbl_Lastname";
            this.lbl_Lastname.Size = new System.Drawing.Size(117, 22);
            this.lbl_Lastname.TabIndex = 2;
            this.lbl_Lastname.Text = "LASTNAME";
            this.lbl_Lastname.Click += new System.EventHandler(this.lbl_Lastname_Click);
            // 
            // tb_InputUserName
            // 
            this.tb_InputUserName.Location = new System.Drawing.Point(203, 77);
            this.tb_InputUserName.Multiline = true;
            this.tb_InputUserName.Name = "tb_InputUserName";
            this.tb_InputUserName.Size = new System.Drawing.Size(282, 32);
            this.tb_InputUserName.TabIndex = 1;
            this.tb_InputUserName.TextChanged += new System.EventHandler(this.tb_InputUserName_TextChanged);
            // 
            // lbl_Firstname
            // 
            this.lbl_Firstname.AutoSize = true;
            this.lbl_Firstname.Location = new System.Drawing.Point(63, 87);
            this.lbl_Firstname.Name = "lbl_Firstname";
            this.lbl_Firstname.Size = new System.Drawing.Size(122, 22);
            this.lbl_Firstname.TabIndex = 0;
            this.lbl_Firstname.Text = "FIRSTNAME";
            this.lbl_Firstname.Click += new System.EventHandler(this.lbl_Firstname_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(201, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(464, 60);
            this.label1.TabIndex = 2;
            this.label1.Text = "WELCOME  UCNIAN";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_135614;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Image = global::MyProject.Properties.Resources.UCLM_LOGO_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(2, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(730, 843);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Registration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(731, 841);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Registration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "REGISTRATION";
            this.Load += new System.EventHandler(this.Registration_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tb_InputLastname;
        private System.Windows.Forms.Label lbl_Lastname;
        private System.Windows.Forms.TextBox tb_InputUserName;
        private System.Windows.Forms.Label lbl_Firstname;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label lbl_Birthdate;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lbl_Course;
        private System.Windows.Forms.Label lbl_IDNumber;
        private System.Windows.Forms.ComboBox cb_InputCourse;
        private System.Windows.Forms.TextBox tb_InputID;
        private System.Windows.Forms.Label lbl_year;
        private System.Windows.Forms.ComboBox cb_selectYear;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btn_NEXT;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.TextBox tb_Email;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cb_Gender;
    }
}