namespace MyProject
{
    partial class AdminDataUpdate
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
            this.lbl_Welcome = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lbl_Username = new System.Windows.Forms.Label();
            this.lbl_Password = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_MessageWelcome = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_DELETE = new System.Windows.Forms.Button();
            this.btn_Update = new System.Windows.Forms.Button();
            this.btn_SAVE = new System.Windows.Forms.Button();
            this.btn_New = new System.Windows.Forms.Button();
            this.tb_Search = new System.Windows.Forms.TextBox();
            this.lbl_Firstname = new System.Windows.Forms.Label();
            this.lbl_Birthdate = new System.Windows.Forms.Label();
            this.lbl_Lastname = new System.Windows.Forms.Label();
            this.tb_InputFirstname = new System.Windows.Forms.TextBox();
            this.tb_InputLastname = new System.Windows.Forms.TextBox();
            this.dtp_ChangeBDay = new System.Windows.Forms.DateTimePicker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cb_Gender = new System.Windows.Forms.ComboBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tb_Email = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cb_selectYear = new System.Windows.Forms.ComboBox();
            this.cb_InputCourse = new System.Windows.Forms.ComboBox();
            this.tb_InputID = new System.Windows.Forms.TextBox();
            this.lbl_year = new System.Windows.Forms.Label();
            this.lbl_Course = new System.Windows.Forms.Label();
            this.lbl_IDNumber = new System.Windows.Forms.Label();
            this.btn_Dashboard = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Welcome
            // 
            this.lbl_Welcome.AutoSize = true;
            this.lbl_Welcome.Font = new System.Drawing.Font("Arial Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Welcome.Location = new System.Drawing.Point(265, 74);
            this.lbl_Welcome.Name = "lbl_Welcome";
            this.lbl_Welcome.Size = new System.Drawing.Size(0, 38);
            this.lbl_Welcome.TabIndex = 0;
            this.lbl_Welcome.Click += new System.EventHandler(this.lbl_Welcome_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(118, 592);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(841, 377);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // lbl_Username
            // 
            this.lbl_Username.AutoSize = true;
            this.lbl_Username.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Username.Image = global::MyProject.Properties.Resources.Screenshot_2024_05_05_1930221;
            this.lbl_Username.Location = new System.Drawing.Point(129, 375);
            this.lbl_Username.Name = "lbl_Username";
            this.lbl_Username.Size = new System.Drawing.Size(87, 19);
            this.lbl_Username.TabIndex = 3;
            this.lbl_Username.Text = "Username";
            this.lbl_Username.Click += new System.EventHandler(this.lbl_firstname_Click);
            // 
            // lbl_Password
            // 
            this.lbl_Password.AutoSize = true;
            this.lbl_Password.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Password.Image = global::MyProject.Properties.Resources.Screenshot_2024_05_05_1930221;
            this.lbl_Password.Location = new System.Drawing.Point(129, 427);
            this.lbl_Password.Name = "lbl_Password";
            this.lbl_Password.Size = new System.Drawing.Size(86, 19);
            this.lbl_Password.TabIndex = 4;
            this.lbl_Password.Text = "Password";
            this.lbl_Password.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.Location = new System.Drawing.Point(222, 372);
            this.txtUsername.Multiline = true;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(265, 36);
            this.txtUsername.TabIndex = 15;
            this.txtUsername.TextChanged += new System.EventHandler(this.tb_InputFirstName_TextChanged);
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(222, 424);
            this.txtPassword.Multiline = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(265, 36);
            this.txtPassword.TabIndex = 16;
            this.txtPassword.TextChanged += new System.EventHandler(this.tb_InputLastName_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Image = global::MyProject.Properties.Resources.Screenshot_2024_05_05_1930221;
            this.label1.Location = new System.Drawing.Point(34, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 19);
            this.label1.TabIndex = 19;
            this.label1.Text = "Search";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbl_MessageWelcome
            // 
            this.lbl_MessageWelcome.AutoSize = true;
            this.lbl_MessageWelcome.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lbl_MessageWelcome.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_MessageWelcome.Location = new System.Drawing.Point(47, 9);
            this.lbl_MessageWelcome.Name = "lbl_MessageWelcome";
            this.lbl_MessageWelcome.Size = new System.Drawing.Size(0, 34);
            this.lbl_MessageWelcome.TabIndex = 20;
            this.lbl_MessageWelcome.Click += new System.EventHandler(this.lbl_MessageWelcome_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.groupBox1.Controls.Add(this.btn_DELETE);
            this.groupBox1.Controls.Add(this.btn_Update);
            this.groupBox1.Controls.Add(this.btn_SAVE);
            this.groupBox1.Controls.Add(this.btn_New);
            this.groupBox1.Location = new System.Drawing.Point(119, 498);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(0);
            this.groupBox1.Size = new System.Drawing.Size(840, 67);
            this.groupBox1.TabIndex = 22;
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
            // tb_Search
            // 
            this.tb_Search.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Search.Location = new System.Drawing.Point(103, 32);
            this.tb_Search.Multiline = true;
            this.tb_Search.Name = "tb_Search";
            this.tb_Search.Size = new System.Drawing.Size(856, 36);
            this.tb_Search.TabIndex = 21;
            this.tb_Search.TextChanged += new System.EventHandler(this.tb_Search_TextChanged);
            // 
            // lbl_Firstname
            // 
            this.lbl_Firstname.AutoSize = true;
            this.lbl_Firstname.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Firstname.Image = global::MyProject.Properties.Resources.Screenshot_2024_05_05_1930221;
            this.lbl_Firstname.Location = new System.Drawing.Point(115, 113);
            this.lbl_Firstname.Name = "lbl_Firstname";
            this.lbl_Firstname.Size = new System.Drawing.Size(85, 19);
            this.lbl_Firstname.TabIndex = 23;
            this.lbl_Firstname.Text = "Firstname";
            // 
            // lbl_Birthdate
            // 
            this.lbl_Birthdate.AutoSize = true;
            this.lbl_Birthdate.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Birthdate.Image = global::MyProject.Properties.Resources.Screenshot_2024_05_05_1930221;
            this.lbl_Birthdate.Location = new System.Drawing.Point(114, 193);
            this.lbl_Birthdate.Name = "lbl_Birthdate";
            this.lbl_Birthdate.Size = new System.Drawing.Size(79, 19);
            this.lbl_Birthdate.TabIndex = 24;
            this.lbl_Birthdate.Text = "Birthdate";
            // 
            // lbl_Lastname
            // 
            this.lbl_Lastname.AutoSize = true;
            this.lbl_Lastname.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Lastname.Image = global::MyProject.Properties.Resources.Screenshot_2024_05_05_1930221;
            this.lbl_Lastname.Location = new System.Drawing.Point(115, 153);
            this.lbl_Lastname.Name = "lbl_Lastname";
            this.lbl_Lastname.Size = new System.Drawing.Size(84, 19);
            this.lbl_Lastname.TabIndex = 25;
            this.lbl_Lastname.Text = "Lastname";
            // 
            // tb_InputFirstname
            // 
            this.tb_InputFirstname.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_InputFirstname.Location = new System.Drawing.Point(205, 96);
            this.tb_InputFirstname.Multiline = true;
            this.tb_InputFirstname.Name = "tb_InputFirstname";
            this.tb_InputFirstname.Size = new System.Drawing.Size(282, 36);
            this.tb_InputFirstname.TabIndex = 26;
            // 
            // tb_InputLastname
            // 
            this.tb_InputLastname.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_InputLastname.Location = new System.Drawing.Point(205, 136);
            this.tb_InputLastname.Multiline = true;
            this.tb_InputLastname.Name = "tb_InputLastname";
            this.tb_InputLastname.Size = new System.Drawing.Size(282, 36);
            this.tb_InputLastname.TabIndex = 27;
            // 
            // dtp_ChangeBDay
            // 
            this.dtp_ChangeBDay.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_ChangeBDay.Location = new System.Drawing.Point(205, 187);
            this.dtp_ChangeBDay.Name = "dtp_ChangeBDay";
            this.dtp_ChangeBDay.Size = new System.Drawing.Size(282, 26);
            this.dtp_ChangeBDay.TabIndex = 29;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cb_Gender);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(133, 233);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(354, 118);
            this.groupBox2.TabIndex = 30;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "GENDER";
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
            this.cb_Gender.Size = new System.Drawing.Size(211, 27);
            this.cb_Gender.TabIndex = 0;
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
            this.groupBox3.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(525, 96);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(434, 255);
            this.groupBox3.TabIndex = 31;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Student Info";
            // 
            // tb_Email
            // 
            this.tb_Email.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Email.Location = new System.Drawing.Point(207, 131);
            this.tb_Email.Multiline = true;
            this.tb_Email.Name = "tb_Email";
            this.tb_Email.Size = new System.Drawing.Size(207, 33);
            this.tb_Email.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 20);
            this.label2.TabIndex = 12;
            this.label2.Text = "Email";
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
            // 
            // cb_InputCourse
            // 
            this.cb_InputCourse.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_InputCourse.FormattingEnabled = true;
            this.cb_InputCourse.Items.AddRange(new object[] {
            "BACHELOR  OF  CUSTOMS ADMINISTATION",
            "BACHELOR OF  INFORMATION TECHNOLOGY"});
            this.cb_InputCourse.Location = new System.Drawing.Point(207, 68);
            this.cb_InputCourse.Name = "cb_InputCourse";
            this.cb_InputCourse.Size = new System.Drawing.Size(207, 22);
            this.cb_InputCourse.TabIndex = 10;
            this.cb_InputCourse.Text = "Select Course  ";
            // 
            // tb_InputID
            // 
            this.tb_InputID.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_InputID.Location = new System.Drawing.Point(207, 28);
            this.tb_InputID.Multiline = true;
            this.tb_InputID.Name = "tb_InputID";
            this.tb_InputID.Size = new System.Drawing.Size(207, 33);
            this.tb_InputID.TabIndex = 8;
            // 
            // lbl_year
            // 
            this.lbl_year.AutoSize = true;
            this.lbl_year.Location = new System.Drawing.Point(30, 103);
            this.lbl_year.Name = "lbl_year";
            this.lbl_year.Size = new System.Drawing.Size(78, 20);
            this.lbl_year.TabIndex = 9;
            this.lbl_year.Text = "Year  Level";
            // 
            // lbl_Course
            // 
            this.lbl_Course.AutoSize = true;
            this.lbl_Course.Location = new System.Drawing.Point(30, 71);
            this.lbl_Course.Name = "lbl_Course";
            this.lbl_Course.Size = new System.Drawing.Size(52, 20);
            this.lbl_Course.TabIndex = 8;
            this.lbl_Course.Text = "Course";
            // 
            // lbl_IDNumber
            // 
            this.lbl_IDNumber.AutoSize = true;
            this.lbl_IDNumber.Location = new System.Drawing.Point(30, 40);
            this.lbl_IDNumber.Name = "lbl_IDNumber";
            this.lbl_IDNumber.Size = new System.Drawing.Size(72, 20);
            this.lbl_IDNumber.TabIndex = 8;
            this.lbl_IDNumber.Text = "ID Number";
            // 
            // btn_Dashboard
            // 
            this.btn_Dashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Dashboard.Location = new System.Drawing.Point(391, 989);
            this.btn_Dashboard.Name = "btn_Dashboard";
            this.btn_Dashboard.Size = new System.Drawing.Size(206, 45);
            this.btn_Dashboard.TabIndex = 55;
            this.btn_Dashboard.Text = "DASHBOARD";
            this.btn_Dashboard.UseVisualStyleBackColor = true;
            this.btn_Dashboard.Click += new System.EventHandler(this.btn_Dashboard_Click);
            // 
            // AdminDataUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1077, 1060);
            this.Controls.Add(this.btn_Dashboard);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dtp_ChangeBDay);
            this.Controls.Add(this.tb_InputLastname);
            this.Controls.Add(this.tb_InputFirstname);
            this.Controls.Add(this.lbl_Lastname);
            this.Controls.Add(this.lbl_Birthdate);
            this.Controls.Add(this.lbl_Firstname);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tb_Search);
            this.Controls.Add(this.lbl_MessageWelcome);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lbl_Password);
            this.Controls.Add(this.lbl_Username);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lbl_Welcome);
            this.DoubleBuffered = true;
            this.Name = "AdminDataUpdate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Displaycs";
            this.Load += new System.EventHandler(this.AdminDataUpdate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Welcome;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lbl_Username;
        private System.Windows.Forms.Label lbl_Password;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_MessageWelcome;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_DELETE;
        private System.Windows.Forms.Button btn_Update;
        private System.Windows.Forms.Button btn_SAVE;
        private System.Windows.Forms.Button btn_New;
        private System.Windows.Forms.TextBox tb_Search;
        private System.Windows.Forms.Label lbl_Firstname;
        private System.Windows.Forms.Label lbl_Birthdate;
        private System.Windows.Forms.Label lbl_Lastname;
        private System.Windows.Forms.TextBox tb_InputFirstname;
        private System.Windows.Forms.TextBox tb_InputLastname;
        private System.Windows.Forms.DateTimePicker dtp_ChangeBDay;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cb_Gender;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox tb_Email;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cb_selectYear;
        private System.Windows.Forms.ComboBox cb_InputCourse;
        private System.Windows.Forms.TextBox tb_InputID;
        private System.Windows.Forms.Label lbl_year;
        private System.Windows.Forms.Label lbl_Course;
        private System.Windows.Forms.Label lbl_IDNumber;
        private System.Windows.Forms.Button btn_Dashboard;
    }
}