namespace MyProject
{
    partial class SecurityPassword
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
            this.panel_Slide = new System.Windows.Forms.Panel();
            this.btn_Security = new System.Windows.Forms.Button();
            this.btn_booking = new System.Windows.Forms.Button();
            this.btn_LogOut = new System.Windows.Forms.Button();
            this.btn_Reservation = new System.Windows.Forms.Button();
            this.btn_Profile = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.gb_Design = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_Username = new System.Windows.Forms.TextBox();
            this.tb_Password = new System.Windows.Forms.TextBox();
            this.btn_save = new System.Windows.Forms.Button();
            this.cb_showpassword = new System.Windows.Forms.CheckBox();
            this.panel_Slide.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gb_Design.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.groupBox1.Location = new System.Drawing.Point(194, 644);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(604, 100);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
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
            this.panel_Slide.Location = new System.Drawing.Point(2, 3);
            this.panel_Slide.Name = "panel_Slide";
            this.panel_Slide.Size = new System.Drawing.Size(192, 741);
            this.panel_Slide.TabIndex = 4;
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
            this.btn_Security.TabIndex = 9;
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
            this.btn_booking.TabIndex = 8;
            this.btn_booking.Text = "MyBooking And Event";
            this.btn_booking.UseVisualStyleBackColor = false;
            this.btn_booking.Click += new System.EventHandler(this.button1_Click);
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
            this.btn_Reservation.TabIndex = 4;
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
            // 
            // gb_Design
            // 
            this.gb_Design.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.gb_Design.Controls.Add(this.label1);
            this.gb_Design.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Design.Location = new System.Drawing.Point(194, 3);
            this.gb_Design.Name = "gb_Design";
            this.gb_Design.Size = new System.Drawing.Size(604, 100);
            this.gb_Design.TabIndex = 5;
            this.gb_Design.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(104, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(319, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Update Username and Password";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(308, 162);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 22);
            this.label2.TabIndex = 7;
            this.label2.Text = "Username";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(309, 206);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 22);
            this.label3.TabIndex = 8;
            this.label3.Text = "Password";
            // 
            // tb_Username
            // 
            this.tb_Username.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Username.Location = new System.Drawing.Point(443, 146);
            this.tb_Username.Multiline = true;
            this.tb_Username.Name = "tb_Username";
            this.tb_Username.Size = new System.Drawing.Size(196, 38);
            this.tb_Username.TabIndex = 9;
            // 
            // tb_Password
            // 
            this.tb_Password.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Password.Location = new System.Drawing.Point(443, 193);
            this.tb_Password.Multiline = true;
            this.tb_Password.Name = "tb_Password";
            this.tb_Password.Size = new System.Drawing.Size(196, 38);
            this.tb_Password.TabIndex = 10;
            // 
            // btn_save
            // 
            this.btn_save.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.Location = new System.Drawing.Point(531, 281);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(108, 34);
            this.btn_save.TabIndex = 11;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // cb_showpassword
            // 
            this.cb_showpassword.AutoSize = true;
            this.cb_showpassword.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_showpassword.Location = new System.Drawing.Point(471, 244);
            this.cb_showpassword.Name = "cb_showpassword";
            this.cb_showpassword.Size = new System.Drawing.Size(157, 23);
            this.cb_showpassword.TabIndex = 12;
            this.cb_showpassword.Text = "Show  Password";
            this.cb_showpassword.UseVisualStyleBackColor = true;
            this.cb_showpassword.CheckedChanged += new System.EventHandler(this.cb_showpassword_CheckedChanged);
            // 
            // SecurityPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(812, 749);
            this.Controls.Add(this.cb_showpassword);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.tb_Password);
            this.Controls.Add(this.tb_Username);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel_Slide);
            this.Controls.Add(this.gb_Design);
            this.Name = "SecurityPassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SecurityPassword";
            this.Load += new System.EventHandler(this.SecurityPassword_Load);
            this.panel_Slide.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gb_Design.ResumeLayout(false);
            this.gb_Design.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panel_Slide;
        private System.Windows.Forms.Button btn_Security;
        private System.Windows.Forms.Button btn_booking;
        private System.Windows.Forms.Button btn_LogOut;
        private System.Windows.Forms.Button btn_Reservation;
        private System.Windows.Forms.Button btn_Profile;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox gb_Design;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_Username;
        private System.Windows.Forms.TextBox tb_Password;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.CheckBox cb_showpassword;
    }
}