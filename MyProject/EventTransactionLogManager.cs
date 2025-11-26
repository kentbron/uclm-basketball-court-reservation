using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProject
{
    public partial class EventTransactionLogManager : Form
    {
        string name = "";
        public EventTransactionLogManager(string name)
        {
            InitializeComponent();
            this.name = name;
            LoadDataEvent();
            FillDataGridView();
        }
        private void FillDataGridView(string searchKeyword = "")
        {
            string query = "SELECT * FROM EventTransactionLog";
            if (!string.IsNullOrEmpty(searchKeyword))
            {
                query += " WHERE [EventTitle] LIKE '%" + searchKeyword + "%' OR [DateOfEvent] LIKE '%" + searchKeyword + "%'";
            }

            //para ma fill og gawas ang dataGrid sa form
            DBHelper.DBHelper.fill(query, dgv_Event);

        }
        private void LoadDataEvent()
        {
            try
            {
                // to connect
                OleDbConnection conn = Connection.Connection.conn;
                conn.Open();

                //to Select ang query
                string query = "SELECT * FROM EventTransactionLog";

                // to execute ang  query
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                // Display datagrid
                 dgv_Event.DataSource = dataTable;

                //Close ang connection
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }
        private void tb_Search_TextChanged(object sender, EventArgs e)
        {
            FillDataGridView(tb_Search.Text);
        }
        private void EventTransactionLogManager_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_Event.Rows[e.RowIndex];
                tb_Search.Text = row.Cells["EventTitle"].Value.ToString();
            }

        }

        private void btn_Dashboard_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard(name);
            adminDashboard.Show();
            this.Hide();
        }

        private void tb_SearchbyDate_TextChanged(object sender, EventArgs e)
        {
            FillDataGridView(tb_SearchbyDate.Text);
        }

        private void btn_Print_Click(object sender, EventArgs e)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.Show();
            this.Hide();
        }
    }
}
