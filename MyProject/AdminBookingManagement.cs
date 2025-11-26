using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MyProject
{
    public partial class AdminBookingManagement : Form
    {
        string name = "";
        private string StatusApproval = "";
        
        public AdminBookingManagement( string name)

        {
            InitializeComponent();
           FillDataGridView();
          
            this.name= name;
        }

       
        private void FillDataGridView()
        {
            //To Select Reservation Table
            string query = "SELECT * FROM Reservation";

            //To View Data 
            DBHelper.DBHelper.fill(query, dataGridView1);
        }

       

        private void btn_Update_Click(object sender, EventArgs e)
        {
     
            //Para approval combo box (Declined, Approved)
            StatusApproval = cb_Start.Text;
          
            //Update Reservation Table 
            try
            {   
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);
                    string query = $"UPDATE Reservation SET [Status] = '{StatusApproval}' WHERE [ID] = {selectedId}";
                   
                    //To modify Update Reservation na gi Set Para Approval
                    DBHelper.DBHelper.ModifyRecord(query);  

                    MessageBox.Show("Record updated successfully!", "Update user", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
        private void btn_DELETE_Click(object sender, EventArgs e)
        {
            try
            {

                if (dataGridView1.SelectedRows.Count > 0)
                {

                    int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);


                    string query = "DELETE FROM Reservation WHERE [ID] = " + selectedId;

                    // ma modify after deleting nmo Registration
                    DBHelper.DBHelper.ModifyRecord(query);


                    MessageBox.Show("Record deleted successfully!", "Delete user", MessageBoxButtons.OK, MessageBoxIcon.Information);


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



        private void btn_Dashboard_Click(object sender, EventArgs e)
        {
            AdminDashboard a = new AdminDashboard(name);
            a.Show();
            this.Hide();
        }

        private void AdminBookingManagement_Load(object sender, EventArgs e)
        {

        }


        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        
    }
}
