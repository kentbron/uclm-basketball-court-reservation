namespace MyProject
{
    partial class UserDashboard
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
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tb_Welcome = new System.Windows.Forms.TextBox();
            this.gb_Design = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel_Slide = new System.Windows.Forms.Panel();
            this.btn_Security = new System.Windows.Forms.Button();
            this.btn_booking = new System.Windows.Forms.Button();
            this.btn_LogOut = new System.Windows.Forms.Button();
            this.btn_Reservation = new System.Windows.Forms.Button();
            this.btn_Profile = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.gb_Design.SuspendLayout();
            this.panel_Slide.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::MyProject.Properties.Resources.images__4_;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(194, 107);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(604, 529);
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.groupBox1.Controls.Add(this.tb_Welcome);
            this.groupBox1.Location = new System.Drawing.Point(194, 642);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(604, 100);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // tb_Welcome
            // 
            this.tb_Welcome.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.tb_Welcome.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tb_Welcome.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Welcome.Location = new System.Drawing.Point(195, 19);
            this.tb_Welcome.Multiline = true;
            this.tb_Welcome.Name = "tb_Welcome";
            this.tb_Welcome.Size = new System.Drawing.Size(309, 41);
            this.tb_Welcome.TabIndex = 0;
            this.tb_Welcome.Text = "My Name ";
            this.tb_Welcome.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tb_Welcome.TextChanged += new System.EventHandler(this.tb_Welcome_TextChanged);
            // 
            // gb_Design
            // 
            this.gb_Design.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.gb_Design.Controls.Add(this.label1);
            this.gb_Design.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Design.Location = new System.Drawing.Point(194, 1);
            this.gb_Design.Name = "gb_Design";
            this.gb_Design.Size = new System.Drawing.Size(604, 100);
            this.gb_Design.TabIndex = 1;
            this.gb_Design.TabStop = false;
            this.gb_Design.Enter += new System.EventHandler(this.gb_Design_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(6, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(483, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "WELCOME! To UCLM Basketballcourt Reservation";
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
            this.panel_Slide.Location = new System.Drawing.Point(2, 1);
            this.panel_Slide.Name = "panel_Slide";
            this.panel_Slide.Size = new System.Drawing.Size(192, 741);
            this.panel_Slide.TabIndex = 0;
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
            this.btn_Security.TabIndex = 9;
            this.btn_Security.Text = "Change Password";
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
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // UserDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 742);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gb_Design);
            this.Controls.Add(this.panel_Slide);
            this.Name = "UserDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UserDashboard";
            this.Load += new System.EventHandler(this.UserDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gb_Design.ResumeLayout(false);
            this.gb_Design.PerformLayout();
            this.panel_Slide.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_Slide;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox gb_Design;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_Profile;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.TextBox tb_Welcome;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Reservation;
        private System.Windows.Forms.Button btn_LogOut;
        private System.Windows.Forms.Button btn_booking;
        private System.Windows.Forms.Button btn_Security;
    }
}