using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProject
{
    public partial class AdminEvent : Form
    {
        string name = "";
        private string EventTitle = "";
        private DateTime EventSchedule;
        private string timestart = "";
        private string timeend = "";
        private string Status = "";
        public AdminEvent(string name)

        {
            InitializeComponent();
            FillDataGridView();
            this.name = name;

            dataGridView1.CellClick += DataGridView1_CellClick;
        }
        private void FillDataGridView()
        {
            //Select table
            string query = "SELECT * FROM Event";

            //to view data sa Table Event
            DBHelper.DBHelper.fill(query, dataGridView1);
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                // Populate the mga textboxes in certain data na gi click nako na row
                tb_inputEvent.Text = selectedRow.Cells["EventTitle"].Value.ToString();
                dtp_ReserveDay.Value = Convert.ToDateTime(selectedRow.Cells["DateOfEvent"].Value);
                cb_TimeStart.Text = selectedRow.Cells["TimeStart"].Value.ToString();
                cb_TimeEnd.Text = selectedRow.Cells["TimeEnd"].Value.ToString();
                cb_Start.Text = selectedRow.Cells["Status"].Value.ToString();
            }
        }
        private void ClearFields()
        {
            tb_inputEvent.Clear();
            cb_TimeStart.SelectedIndex = -1;
            cb_TimeEnd.SelectedIndex = -1;
            cb_Start.SelectedIndex = -1;


        }
        private void btn_DELETE_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);
                    EventTitle = dataGridView1.SelectedRows[0].Cells["EventTitle"].Value.ToString();
                    EventSchedule = Convert.ToDateTime(dataGridView1.SelectedRows[0].Cells["DateOfEvent"].Value);
                    timestart = dataGridView1.SelectedRows[0].Cells["TimeStart"].Value.ToString();
                    timeend = dataGridView1.SelectedRows[0].Cells["TimeEnd"].Value.ToString();
                    Status = dataGridView1.SelectedRows[0].Cells["Status"].Value.ToString();

                    string query = "DELETE FROM Event WHERE [ID] = " + selectedId;
                    
                    DBHelper.DBHelper.ModifyRecord(query);

                    MessageBox.Show("Record deleted successfully!", "Delete user", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    //transaction Log
                    TransactionLogManager.LogTransaction("DELETE", EventTitle, EventSchedule, timestart, timeend, Status);

                    FillDataGridView();
                }
                else
                {
                    MessageBox.Show("Please select a record to delete.", "Delete user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            EventTitle = tb_inputEvent.Text;
            EventSchedule = dtp_ReserveDay.Value;
            timestart = cb_TimeStart.Text;
            timeend = cb_TimeEnd.Text;
            Status = cb_Start.Text;

            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);

                    string query = $"UPDATE Event SET [EventTitle] = '{EventTitle}', [DateOfEvent] = '{EventSchedule}', [TimeStart] = '{timestart}', [TimeEnd] = '{timeend}', [Status] = '{Status}' WHERE [ID] = {selectedId}";

                    DBHelper.DBHelper.ModifyRecord(query);

                    MessageBox.Show("Record updated successfully!", "Update user", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    //transaction Log
                    TransactionLogManager.LogTransaction("UPDATE", EventTitle, EventSchedule, timestart, timeend, Status);

                    FillDataGridView();
                }
                else
                {
                    MessageBox.Show("Please select a record to update.", "Update user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btn_SAVE_Click(object sender, EventArgs e)
        {
            EventTitle = tb_inputEvent.Text;
            EventSchedule = dtp_ReserveDay.Value;
            timestart = cb_TimeStart.Text;
            timeend = cb_TimeEnd.Text;
            Status = cb_Start.Text;

            try
            {
                string query = $"INSERT INTO Event([EventTitle], [DateOfEvent], [TimeStart], [TimeEnd], [Status]) VALUES ('{EventTitle}', '{EventSchedule}', '{timestart}', '{timeend}', '{Status}')";

                DBHelper.DBHelper.ModifyRecord(query);

                MessageBox.Show("Data has been added.", "Save new user", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //transaction Log
                TransactionLogManager.LogTransaction("NEW", EventTitle, EventSchedule, timestart, timeend, Status);

                FillDataGridView();

                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btn_New_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void tb_Fullname_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_fullname_Click(object sender, EventArgs e)
        {

        }

        private void btn_Dashboard_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard(name);
            adminDashboard.Show();
            this.Hide();
        }

        private void cb_Start_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lbl_StatusApproval_Click(object sender, EventArgs e)
        {

        }

        private void tb_TimeEnded_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_Timeended_Click(object sender, EventArgs e)
        {

        }

        

        private void lbl_timeStart_Click(object sender, EventArgs e)
        {

        }

        private void dtp_ReserveDay_ValueChanged(object sender, EventArgs e)
        {

        }

        private void tb_InputPurpose_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_PurposeofBooking_Click(object sender, EventArgs e)
        {

        }

        private void lbl_dateofBooking_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void AdminEvent_Load(object sender, EventArgs e)
        {

        }
    }
}
