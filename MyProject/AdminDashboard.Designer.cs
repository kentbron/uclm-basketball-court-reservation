namespace MyProject
{
    partial class AdminDashboard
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
            this.btn_TransactionofBooking = new System.Windows.Forms.Button();
            this.btn_ManageEvent = new System.Windows.Forms.Button();
            this.btn_LogOut = new System.Windows.Forms.Button();
            this.btn_Booking = new System.Windows.Forms.Button();
            this.btn_Profile = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_TransactionLog = new System.Windows.Forms.Button();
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
            this.pictureBox2.Location = new System.Drawing.Point(195, 108);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(604, 529);
            this.pictureBox2.TabIndex = 7;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.groupBox1.Controls.Add(this.tb_Welcome);
            this.groupBox1.Location = new System.Drawing.Point(195, 643);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(604, 100);
            this.groupBox1.TabIndex = 6;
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
            this.gb_Design.Location = new System.Drawing.Point(195, 2);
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
            this.panel_Slide.Controls.Add(this.btn_TransactionLog);
            this.panel_Slide.Controls.Add(this.btn_TransactionofBooking);
            this.panel_Slide.Controls.Add(this.btn_ManageEvent);
            this.panel_Slide.Controls.Add(this.btn_LogOut);
            this.panel_Slide.Controls.Add(this.btn_Booking);
            this.panel_Slide.Controls.Add(this.btn_Profile);
            this.panel_Slide.Controls.Add(this.pictureBox1);
            this.panel_Slide.Location = new System.Drawing.Point(3, 2);
            this.panel_Slide.Name = "panel_Slide";
            this.panel_Slide.Size = new System.Drawing.Size(192, 741);
            this.panel_Slide.TabIndex = 4;
            this.panel_Slide.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_Slide_Paint);
            // 
            // btn_TransactionofBooking
            // 
            this.btn_TransactionofBooking.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_TransactionofBooking.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_TransactionofBooking.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_TransactionofBooking.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TransactionofBooking.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TransactionofBooking.Location = new System.Drawing.Point(0, 278);
            this.btn_TransactionofBooking.Name = "btn_TransactionofBooking";
            this.btn_TransactionofBooking.Size = new System.Drawing.Size(192, 53);
            this.btn_TransactionofBooking.TabIndex = 9;
            this.btn_TransactionofBooking.Text = "Transaction of Booking";
            this.btn_TransactionofBooking.UseVisualStyleBackColor = false;
            this.btn_TransactionofBooking.Click += new System.EventHandler(this.btn_TransactionofBooking_Click);
            // 
            // btn_ManageEvent
            // 
            this.btn_ManageEvent.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_ManageEvent.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_ManageEvent.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_ManageEvent.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ManageEvent.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ManageEvent.Location = new System.Drawing.Point(0, 225);
            this.btn_ManageEvent.Name = "btn_ManageEvent";
            this.btn_ManageEvent.Size = new System.Drawing.Size(192, 53);
            this.btn_ManageEvent.TabIndex = 8;
            this.btn_ManageEvent.Text = "Event";
            this.btn_ManageEvent.UseVisualStyleBackColor = false;
            this.btn_ManageEvent.Click += new System.EventHandler(this.btn_ManageEvent_Click);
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
            // btn_Booking
            // 
            this.btn_Booking.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Booking.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_Booking.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_Booking.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Booking.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Booking.Location = new System.Drawing.Point(0, 172);
            this.btn_Booking.Name = "btn_Booking";
            this.btn_Booking.Size = new System.Drawing.Size(192, 53);
            this.btn_Booking.TabIndex = 4;
            this.btn_Booking.Text = "ManageBooking";
            this.btn_Booking.UseVisualStyleBackColor = false;
            this.btn_Booking.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_Profile
            // 
            this.btn_Profile.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Profile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_Profile.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_Profile.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Profile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Profile.Location = new System.Drawing.Point(0, 119);
            this.btn_Profile.Name = "btn_Profile";
            this.btn_Profile.Size = new System.Drawing.Size(192, 53);
            this.btn_Profile.TabIndex = 3;
            this.btn_Profile.Text = "ManageAccount";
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
            // btn_TransactionLog
            // 
            this.btn_TransactionLog.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_TransactionLog.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_TransactionLog.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_TransactionLog.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TransactionLog.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TransactionLog.Location = new System.Drawing.Point(0, 331);
            this.btn_TransactionLog.Name = "btn_TransactionLog";
            this.btn_TransactionLog.Size = new System.Drawing.Size(192, 53);
            this.btn_TransactionLog.TabIndex = 10;
            this.btn_TransactionLog.Text = "TransactionLog";
            this.btn_TransactionLog.UseVisualStyleBackColor = false;
            this.btn_TransactionLog.Click += new System.EventHandler(this.btn_TransactionLog_Click);
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(802, 751);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gb_Design);
            this.Controls.Add(this.panel_Slide);
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminDashboard";
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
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

        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tb_Welcome;
        private System.Windows.Forms.GroupBox gb_Design;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel_Slide;
        private System.Windows.Forms.Button btn_Profile;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_Booking;
        private System.Windows.Forms.Button btn_LogOut;
        private System.Windows.Forms.Button btn_ManageEvent;
        private System.Windows.Forms.Button btn_TransactionofBooking;
        private System.Windows.Forms.Button btn_TransactionLog;
    }
}