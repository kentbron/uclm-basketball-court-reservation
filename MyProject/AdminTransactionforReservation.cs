using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MyProject
{
    public partial class AdminTransactionforReservation : Form
    {
        
        private string name;
        public AdminTransactionforReservation( string name)
        {
            InitializeComponent();
            FillDataGridView();
            UpdateDeclinedCount();
            UpdateApprovedCount();
            this.name = name;
           
        }
        private void FillDataGridView(string searchKeyword = "")
        {
            string query = "SELECT * FROM Reservation";

            if (!string.IsNullOrEmpty(searchKeyword))
            {
                query += " WHERE [Fullname] LIKE '%" + searchKeyword + "%' OR [Date of Reservation] LIKE '%" + searchKeyword + "%'";
            }

            // Fill the DataGridView with the data based on the constructed query
            DBHelper.DBHelper.fill(query, dataGridView1);

            // Calculate total reservations
            int totalReservations = dataGridView1.RowCount - 1; // Exclude ang header row

            // Update the total reservations count
            tb_NumberofReservationTotal.Text = totalReservations.ToString();
            UpdateDeclinedCount();
            UpdateApprovedCount();
        }
        private void UpdateDeclinedCount()
        {
            string query = "SELECT COUNT(*) FROM Reservation WHERE [Status] = 'Declined'";
            int declinedCount = DBHelper.DBHelper.ExecuteDecline(query);
            tb_DeclineCount.Text = declinedCount.ToString();
        }
        private void UpdateApprovedCount()
        {
            string query = "SELECT COUNT(*) FROM Reservation WHERE [Status] = 'Approved'";
            int approvedcount = DBHelper.DBHelper.ExecuteApprove(query);
            tb_ApprovedCount.Text = approvedcount.ToString();
        }

        private void lbl_Search_Click(object sender, EventArgs e)
        {

        }

        private void tb_SearchNameofCustomer_TextChanged(object sender, EventArgs e)
        {
            FillDataGridView(tb_SearchNameofCustomer.Text);
        }

        private void tb_SearchbyDate_TextChanged(object sender, EventArgs e)
        {
            FillDataGridView(tb_SearchbyDate.Text);
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tb_NumberofReservationTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void AdminTransactionforReservation_Load(object sender, EventArgs e)
        {
            FillDataGridView();
        }

        private void btn_Dashboard_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard(name);
            adminDashboard.Show();
            this.Hide();
        }
    }
}
