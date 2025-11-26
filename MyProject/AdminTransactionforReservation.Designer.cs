namespace MyProject
{
    partial class AdminTransactionforReservation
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
            this.lbl_Search = new System.Windows.Forms.Label();
            this.tb_SearchNameofCustomer = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.tb_NumberofReservationTotal = new System.Windows.Forms.TextBox();
            this.lbl_SearchbyDate = new System.Windows.Forms.Label();
            this.tb_SearchbyDate = new System.Windows.Forms.TextBox();
            this.lbl_Dateformat = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Dashboard = new System.Windows.Forms.Button();
            this.tb_DeclineCount = new System.Windows.Forms.TextBox();
            this.lbl_NumberofApproved = new System.Windows.Forms.Label();
            this.tb_ApprovedCount = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_Search
            // 
            this.lbl_Search.AutoSize = true;
            this.lbl_Search.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Search.Location = new System.Drawing.Point(35, 101);
            this.lbl_Search.Name = "lbl_Search";
            this.lbl_Search.Size = new System.Drawing.Size(68, 25);
            this.lbl_Search.TabIndex = 0;
            this.lbl_Search.Text = "Search";
            this.lbl_Search.Click += new System.EventHandler(this.lbl_Search_Click);
            // 
            // tb_SearchNameofCustomer
            // 
            this.tb_SearchNameofCustomer.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_SearchNameofCustomer.Location = new System.Drawing.Point(217, 86);
            this.tb_SearchNameofCustomer.Multiline = true;
            this.tb_SearchNameofCustomer.Name = "tb_SearchNameofCustomer";
            this.tb_SearchNameofCustomer.Size = new System.Drawing.Size(184, 40);
            this.tb_SearchNameofCustomer.TabIndex = 1;
            this.tb_SearchNameofCustomer.TextChanged += new System.EventHandler(this.tb_SearchNameofCustomer_TextChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(90, 261);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(724, 459);
            this.dataGridView1.TabIndex = 3;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(438, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(194, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "Number of Reservation";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // tb_NumberofReservationTotal
            // 
            this.tb_NumberofReservationTotal.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_NumberofReservationTotal.Location = new System.Drawing.Point(638, 86);
            this.tb_NumberofReservationTotal.Multiline = true;
            this.tb_NumberofReservationTotal.Name = "tb_NumberofReservationTotal";
            this.tb_NumberofReservationTotal.ReadOnly = true;
            this.tb_NumberofReservationTotal.Size = new System.Drawing.Size(184, 40);
            this.tb_NumberofReservationTotal.TabIndex = 5;
            this.tb_NumberofReservationTotal.TextChanged += new System.EventHandler(this.tb_NumberofReservationTotal_TextChanged);
            // 
            // lbl_SearchbyDate
            // 
            this.lbl_SearchbyDate.AutoSize = true;
            this.lbl_SearchbyDate.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_SearchbyDate.Location = new System.Drawing.Point(35, 154);
            this.lbl_SearchbyDate.Name = "lbl_SearchbyDate";
            this.lbl_SearchbyDate.Size = new System.Drawing.Size(134, 25);
            this.lbl_SearchbyDate.TabIndex = 6;
            this.lbl_SearchbyDate.Text = "Search by Date";
            // 
            // tb_SearchbyDate
            // 
            this.tb_SearchbyDate.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_SearchbyDate.Location = new System.Drawing.Point(217, 139);
            this.tb_SearchbyDate.Multiline = true;
            this.tb_SearchbyDate.Name = "tb_SearchbyDate";
            this.tb_SearchbyDate.Size = new System.Drawing.Size(184, 40);
            this.tb_SearchbyDate.TabIndex = 7;
            this.tb_SearchbyDate.TextChanged += new System.EventHandler(this.tb_SearchbyDate_TextChanged);
            // 
            // lbl_Dateformat
            // 
            this.lbl_Dateformat.AutoSize = true;
            this.lbl_Dateformat.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Dateformat.Location = new System.Drawing.Point(248, 182);
            this.lbl_Dateformat.Name = "lbl_Dateformat";
            this.lbl_Dateformat.Size = new System.Drawing.Size(124, 25);
            this.lbl_Dateformat.TabIndex = 8;
            this.lbl_Dateformat.Text = "DD/MM/YYYY";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(438, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(158, 25);
            this.label2.TabIndex = 9;
            this.label2.Text = "Number of Decline";
            // 
            // btn_Dashboard
            // 
            this.btn_Dashboard.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Dashboard.Location = new System.Drawing.Point(391, 742);
            this.btn_Dashboard.Name = "btn_Dashboard";
            this.btn_Dashboard.Size = new System.Drawing.Size(172, 41);
            this.btn_Dashboard.TabIndex = 10;
            this.btn_Dashboard.Text = "DashBoard";
            this.btn_Dashboard.UseVisualStyleBackColor = true;
            this.btn_Dashboard.Click += new System.EventHandler(this.btn_Dashboard_Click);
            // 
            // tb_DeclineCount
            // 
            this.tb_DeclineCount.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_DeclineCount.Location = new System.Drawing.Point(638, 151);
            this.tb_DeclineCount.Multiline = true;
            this.tb_DeclineCount.Name = "tb_DeclineCount";
            this.tb_DeclineCount.ReadOnly = true;
            this.tb_DeclineCount.Size = new System.Drawing.Size(184, 37);
            this.tb_DeclineCount.TabIndex = 11;
            // 
            // lbl_NumberofApproved
            // 
            this.lbl_NumberofApproved.AutoSize = true;
            this.lbl_NumberofApproved.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NumberofApproved.Location = new System.Drawing.Point(438, 212);
            this.lbl_NumberofApproved.Name = "lbl_NumberofApproved";
            this.lbl_NumberofApproved.Size = new System.Drawing.Size(175, 25);
            this.lbl_NumberofApproved.TabIndex = 12;
            this.lbl_NumberofApproved.Text = "Number of Approved";
            // 
            // tb_ApprovedCount
            // 
            this.tb_ApprovedCount.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_ApprovedCount.Location = new System.Drawing.Point(638, 209);
            this.tb_ApprovedCount.Multiline = true;
            this.tb_ApprovedCount.Name = "tb_ApprovedCount";
            this.tb_ApprovedCount.ReadOnly = true;
            this.tb_ApprovedCount.Size = new System.Drawing.Size(184, 37);
            this.tb_ApprovedCount.TabIndex = 13;
            // 
            // AdminTransactionforReservation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(965, 795);
            this.Controls.Add(this.tb_ApprovedCount);
            this.Controls.Add(this.lbl_NumberofApproved);
            this.Controls.Add(this.tb_DeclineCount);
            this.Controls.Add(this.btn_Dashboard);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl_Dateformat);
            this.Controls.Add(this.tb_SearchbyDate);
            this.Controls.Add(this.lbl_SearchbyDate);
            this.Controls.Add(this.tb_NumberofReservationTotal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.tb_SearchNameofCustomer);
            this.Controls.Add(this.lbl_Search);
            this.Name = "AdminTransactionforReservation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminTransactionforReservation";
            this.Load += new System.EventHandler(this.AdminTransactionforReservation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Search;
        private System.Windows.Forms.TextBox tb_SearchNameofCustomer;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tb_NumberofReservationTotal;
        private System.Windows.Forms.Label lbl_SearchbyDate;
        private System.Windows.Forms.TextBox tb_SearchbyDate;
        private System.Windows.Forms.Label lbl_Dateformat;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_Dashboard;
        private System.Windows.Forms.TextBox tb_DeclineCount;
        private System.Windows.Forms.Label lbl_NumberofApproved;
        private System.Windows.Forms.TextBox tb_ApprovedCount;
    }
}