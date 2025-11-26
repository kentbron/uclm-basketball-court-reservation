namespace MyProject
{
    partial class EventTransactionLogManager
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
            this.dgv_Event = new System.Windows.Forms.DataGridView();
            this.btn_Dashboard = new System.Windows.Forms.Button();
            this.tb_Search = new System.Windows.Forms.TextBox();
            this.lbl_Search = new System.Windows.Forms.Label();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.tb_SearchbyDate = new System.Windows.Forms.TextBox();
            this.lbl_Dateformat = new System.Windows.Forms.Label();
            this.btn_Print = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Event)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Event
            // 
            this.dgv_Event.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Event.Location = new System.Drawing.Point(97, 236);
            this.dgv_Event.Name = "dgv_Event";
            this.dgv_Event.Size = new System.Drawing.Size(922, 545);
            this.dgv_Event.TabIndex = 0;
            this.dgv_Event.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btn_Dashboard
            // 
            this.btn_Dashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Dashboard.Location = new System.Drawing.Point(419, 796);
            this.btn_Dashboard.Name = "btn_Dashboard";
            this.btn_Dashboard.Size = new System.Drawing.Size(206, 45);
            this.btn_Dashboard.TabIndex = 70;
            this.btn_Dashboard.Text = "DASHBOARD";
            this.btn_Dashboard.UseVisualStyleBackColor = true;
            this.btn_Dashboard.Click += new System.EventHandler(this.btn_Dashboard_Click);
            // 
            // tb_Search
            // 
            this.tb_Search.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Search.Location = new System.Drawing.Point(328, 76);
            this.tb_Search.Multiline = true;
            this.tb_Search.Name = "tb_Search";
            this.tb_Search.Size = new System.Drawing.Size(444, 45);
            this.tb_Search.TabIndex = 71;
            this.tb_Search.TextChanged += new System.EventHandler(this.tb_Search_TextChanged);
            // 
            // lbl_Search
            // 
            this.lbl_Search.AutoSize = true;
            this.lbl_Search.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Search.Location = new System.Drawing.Point(240, 96);
            this.lbl_Search.Name = "lbl_Search";
            this.lbl_Search.Size = new System.Drawing.Size(68, 25);
            this.lbl_Search.TabIndex = 72;
            this.lbl_Search.Text = "Search";
            // 
            // lbl_Date
            // 
            this.lbl_Date.AutoSize = true;
            this.lbl_Date.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.Location = new System.Drawing.Point(174, 137);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(134, 25);
            this.lbl_Date.TabIndex = 74;
            this.lbl_Date.Text = "Search by Date";
            // 
            // tb_SearchbyDate
            // 
            this.tb_SearchbyDate.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_SearchbyDate.Location = new System.Drawing.Point(328, 127);
            this.tb_SearchbyDate.Multiline = true;
            this.tb_SearchbyDate.Name = "tb_SearchbyDate";
            this.tb_SearchbyDate.Size = new System.Drawing.Size(444, 45);
            this.tb_SearchbyDate.TabIndex = 73;
            this.tb_SearchbyDate.TextChanged += new System.EventHandler(this.tb_SearchbyDate_TextChanged);
            // 
            // lbl_Dateformat
            // 
            this.lbl_Dateformat.AutoSize = true;
            this.lbl_Dateformat.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Dateformat.Location = new System.Drawing.Point(492, 185);
            this.lbl_Dateformat.Name = "lbl_Dateformat";
            this.lbl_Dateformat.Size = new System.Drawing.Size(124, 25);
            this.lbl_Dateformat.TabIndex = 75;
            this.lbl_Dateformat.Text = "DD/MM/YYYY";
            // 
            // btn_Print
            // 
            this.btn_Print.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Print.Location = new System.Drawing.Point(872, 796);
            this.btn_Print.Name = "btn_Print";
            this.btn_Print.Size = new System.Drawing.Size(147, 45);
            this.btn_Print.TabIndex = 76;
            this.btn_Print.Text = "Print";
            this.btn_Print.UseVisualStyleBackColor = true;
            this.btn_Print.Click += new System.EventHandler(this.btn_Print_Click);
            // 
            // EventTransactionLogManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1141, 934);
            this.Controls.Add(this.btn_Print);
            this.Controls.Add(this.lbl_Dateformat);
            this.Controls.Add(this.lbl_Date);
            this.Controls.Add(this.tb_SearchbyDate);
            this.Controls.Add(this.lbl_Search);
            this.Controls.Add(this.tb_Search);
            this.Controls.Add(this.btn_Dashboard);
            this.Controls.Add(this.dgv_Event);
            this.Name = "EventTransactionLogManager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EventTransactionLogManager";
            this.Load += new System.EventHandler(this.EventTransactionLogManager_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Event)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Event;
        private System.Windows.Forms.Button btn_Dashboard;
        private System.Windows.Forms.TextBox tb_Search;
        private System.Windows.Forms.Label lbl_Search;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.TextBox tb_SearchbyDate;
        private System.Windows.Forms.Label lbl_Dateformat;
        private System.Windows.Forms.Button btn_Print;
    }
}