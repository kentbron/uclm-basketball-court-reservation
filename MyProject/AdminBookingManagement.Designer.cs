namespace MyProject
{
    partial class AdminBookingManagement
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lbl_StatusApproval = new System.Windows.Forms.Label();
            this.cb_Start = new System.Windows.Forms.ComboBox();
            this.btn_Dashboard = new System.Windows.Forms.Button();
            this.btn_Update = new System.Windows.Forms.Button();
            this.btn_DELETE = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(47, 243);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(841, 377);
            this.dataGridView1.TabIndex = 33;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // lbl_StatusApproval
            // 
            this.lbl_StatusApproval.AutoSize = true;
            this.lbl_StatusApproval.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_StatusApproval.Location = new System.Drawing.Point(56, 77);
            this.lbl_StatusApproval.Name = "lbl_StatusApproval";
            this.lbl_StatusApproval.Size = new System.Drawing.Size(127, 19);
            this.lbl_StatusApproval.TabIndex = 52;
            this.lbl_StatusApproval.Text = "StatusApproval";
            this.lbl_StatusApproval.Click += new System.EventHandler(this.label1_Click);
            // 
            // cb_Start
            // 
            this.cb_Start.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_Start.FormattingEnabled = true;
            this.cb_Start.Items.AddRange(new object[] {
            "Approved",
            "Declined"});
            this.cb_Start.Location = new System.Drawing.Point(189, 68);
            this.cb_Start.Name = "cb_Start";
            this.cb_Start.Size = new System.Drawing.Size(174, 28);
            this.cb_Start.TabIndex = 53;
            this.cb_Start.Text = "Waiting for Approval";
            // 
            // btn_Dashboard
            // 
            this.btn_Dashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Dashboard.Location = new System.Drawing.Point(364, 686);
            this.btn_Dashboard.Name = "btn_Dashboard";
            this.btn_Dashboard.Size = new System.Drawing.Size(206, 45);
            this.btn_Dashboard.TabIndex = 54;
            this.btn_Dashboard.Text = "DASHBOARD";
            this.btn_Dashboard.UseVisualStyleBackColor = true;
            this.btn_Dashboard.Click += new System.EventHandler(this.btn_Dashboard_Click);
            // 
            // btn_Update
            // 
            this.btn_Update.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Update.Location = new System.Drawing.Point(245, 16);
            this.btn_Update.Name = "btn_Update";
            this.btn_Update.Size = new System.Drawing.Size(121, 35);
            this.btn_Update.TabIndex = 2;
            this.btn_Update.Text = "UPDATE";
            this.btn_Update.UseVisualStyleBackColor = true;
            this.btn_Update.Click += new System.EventHandler(this.btn_Update_Click);
            // 
            // btn_DELETE
            // 
            this.btn_DELETE.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DELETE.Location = new System.Drawing.Point(440, 16);
            this.btn_DELETE.Name = "btn_DELETE";
            this.btn_DELETE.Size = new System.Drawing.Size(121, 35);
            this.btn_DELETE.TabIndex = 3;
            this.btn_DELETE.Text = "DELETE";
            this.btn_DELETE.UseVisualStyleBackColor = true;
            this.btn_DELETE.Click += new System.EventHandler(this.btn_DELETE_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImage = global::MyProject.Properties.Resources.Screenshot_2024_05_05_193022;
            this.groupBox1.Controls.Add(this.btn_DELETE);
            this.groupBox1.Controls.Add(this.btn_Update);
            this.groupBox1.Location = new System.Drawing.Point(48, 123);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(0);
            this.groupBox1.Size = new System.Drawing.Size(840, 67);
            this.groupBox1.TabIndex = 41;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // AdminBookingManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(960, 776);
            this.Controls.Add(this.btn_Dashboard);
            this.Controls.Add(this.cb_Start);
            this.Controls.Add(this.lbl_StatusApproval);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "AdminBookingManagement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminBookingManagement";
            this.Load += new System.EventHandler(this.AdminBookingManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lbl_StatusApproval;
        private System.Windows.Forms.ComboBox cb_Start;
        private System.Windows.Forms.Button btn_Dashboard;
        private System.Windows.Forms.Button btn_Update;
        private System.Windows.Forms.Button btn_DELETE;
        private System.Windows.Forms.GroupBox groupBox1;
        // private AccountDataSet1TableAdapters.AccountTableAdapter accountTableAdapter1;
    }
}