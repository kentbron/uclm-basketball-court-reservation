namespace MyProject
{
    partial class UserReservationUpdateCheckData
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
            this.panel_Slide = new System.Windows.Forms.Panel();
            this.btn_Security = new System.Windows.Forms.Button();
            this.btn_booking = new System.Windows.Forms.Button();
            this.btn_LogOut = new System.Windows.Forms.Button();
            this.btn_Reservation = new System.Windows.Forms.Button();
            this.btn_Profile = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.gb_Design = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dgv_Event = new System.Windows.Forms.DataGridView();
            this.lbl_MyBookReservation = new System.Windows.Forms.Label();
            this.lbl_Event = new System.Windows.Forms.Label();
            this.lbl_Search = new System.Windows.Forms.Label();
            this.tb_Idnumber = new System.Windows.Forms.TextBox();
            this.panel_Slide.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gb_Design.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Event)).BeginInit();
            this.SuspendLayout();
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
            this.panel_Slide.Location = new System.Drawing.Point(-4, 12);
            this.panel_Slide.Name = "panel_Slide";
            this.panel_Slide.Size = new System.Drawing.Size(192, 863);
            this.panel_Slide.TabIndex = 9;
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
            this.btn_booking.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_LogOut
            // 
            this.btn_LogOut.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_LogOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_LogOut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_LogOut.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LogOut.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_LogOut.Location = new System.Drawing.Point(0, 800);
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
            // gb_Design
            // 
            this.gb_Design.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.gb_Design.Controls.Add(this.label1);
            this.gb_Design.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Design.Location = new System.Drawing.Point(194, 12);
            this.gb_Design.Name = "gb_Design";
            this.gb_Design.Size = new System.Drawing.Size(742, 100);
            this.gb_Design.TabIndex = 10;
            this.gb_Design.TabStop = false;
            this.gb_Design.Enter += new System.EventHandler(this.gb_Design_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(153, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(343, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Book Approval and Event Schedule";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(251, 226);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(572, 302);
            this.dataGridView1.TabIndex = 12;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // dgv_Event
            // 
            this.dgv_Event.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Event.Location = new System.Drawing.Point(251, 573);
            this.dgv_Event.Name = "dgv_Event";
            this.dgv_Event.Size = new System.Drawing.Size(572, 302);
            this.dgv_Event.TabIndex = 13;
            this.dgv_Event.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Event_CellContentClick);
            // 
            // lbl_MyBookReservation
            // 
            this.lbl_MyBookReservation.AutoSize = true;
            this.lbl_MyBookReservation.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.lbl_MyBookReservation.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_MyBookReservation.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_MyBookReservation.Location = new System.Drawing.Point(256, 131);
            this.lbl_MyBookReservation.Name = "lbl_MyBookReservation";
            this.lbl_MyBookReservation.Size = new System.Drawing.Size(212, 29);
            this.lbl_MyBookReservation.TabIndex = 1;
            this.lbl_MyBookReservation.Text = "My Book Reservation";
            this.lbl_MyBookReservation.Click += new System.EventHandler(this.lbl_MyBookReservation_Click);
            // 
            // lbl_Event
            // 
            this.lbl_Event.AutoSize = true;
            this.lbl_Event.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.lbl_Event.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Event.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_Event.Location = new System.Drawing.Point(246, 541);
            this.lbl_Event.Name = "lbl_Event";
            this.lbl_Event.Size = new System.Drawing.Size(270, 29);
            this.lbl_Event.TabIndex = 14;
            this.lbl_Event.Text = "UCLM Field Event Schedule";
            this.lbl_Event.Click += new System.EventHandler(this.lbl_Event_Click);
            // 
            // lbl_Search
            // 
            this.lbl_Search.AutoSize = true;
            this.lbl_Search.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Search.Location = new System.Drawing.Point(257, 194);
            this.lbl_Search.Name = "lbl_Search";
            this.lbl_Search.Size = new System.Drawing.Size(227, 19);
            this.lbl_Search.TabIndex = 15;
            this.lbl_Search.Text = "Search Your ID Number Here";
            // 
            // tb_Idnumber
            // 
            this.tb_Idnumber.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Idnumber.Location = new System.Drawing.Point(492, 191);
            this.tb_Idnumber.Name = "tb_Idnumber";
            this.tb_Idnumber.Size = new System.Drawing.Size(331, 26);
            this.tb_Idnumber.TabIndex = 16;
            this.tb_Idnumber.TextChanged += new System.EventHandler(this.tb_Idnumber_TextChanged);
            // 
            // UserReservationUpdateCheckData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(933, 887);
            this.Controls.Add(this.tb_Idnumber);
            this.Controls.Add(this.lbl_Search);
            this.Controls.Add(this.lbl_Event);
            this.Controls.Add(this.lbl_MyBookReservation);
            this.Controls.Add(this.dgv_Event);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel_Slide);
            this.Controls.Add(this.gb_Design);
            this.Name = "UserReservationUpdateCheckData";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UserReservationUpdateCheckData";
            this.Load += new System.EventHandler(this.UserReservationUpdateCheckData_Load);
            this.panel_Slide.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gb_Design.ResumeLayout(false);
            this.gb_Design.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Event)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Security;
        private System.Windows.Forms.Button btn_Profile;
        private System.Windows.Forms.Button btn_LogOut;
        private System.Windows.Forms.Button btn_Reservation;
        private System.Windows.Forms.Panel panel_Slide;
        private System.Windows.Forms.Button btn_booking;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gb_Design;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dgv_Event;
        private System.Windows.Forms.Label lbl_MyBookReservation;
        private System.Windows.Forms.Label lbl_Event;
        private System.Windows.Forms.Label lbl_Search;
        private System.Windows.Forms.TextBox tb_Idnumber;
    }
}