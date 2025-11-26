using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.OleDb;
using System.Net.NetworkInformation;

namespace MyProject
{
    public partial class AdminDataUpdate : Form
    {
        private string name = "";       
        private string username; 
        private string password; 
        private string firstname;
        private string lastname;
        private DateTime birthdate;
        private string gender;
        private string idNumber;
        private string course;
        private string year;
        private string email;
        public AdminDataUpdate(string name)
        {
            InitializeComponent();
            FillDataGridView();
            this.name = name;
        }

        private void FillDataGridView(string searchKeyword="")
        {
           //To select Table Registration
            string query = "SELECT * FROM Registration";
            
            //Search
            if (!string.IsNullOrEmpty(searchKeyword))
            {
                query += " WHERE [Username] LIKE '%" + searchKeyword + "%' OR [Password] LIKE '%" + searchKeyword + "%'";
            }

            //para ma fill og gawas ang dataGrid sa form
            DBHelper.DBHelper.fill(query, dataGridView1);
        }
       

        private void btn_DELETE_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (dataGridView1.SelectedRows.Count > 0)
                {
                   
                    int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

                    
                    string query = "DELETE FROM Registration WHERE [Id] = " + selectedId;

                   //para masave ang gi delete na record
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

        private void btn_Update_Click(object sender, EventArgs e)
        {
            username = txtUsername.Text;
            password = txtPassword.Text;
            firstname = tb_InputFirstname.Text;
            lastname = tb_InputLastname.Text;
            birthdate = dtp_ChangeBDay.Value;
            gender = cb_Gender.Text;
            idNumber = tb_InputID.Text;
            course = cb_InputCourse.Text;
            year = cb_selectYear.Text;
            email = tb_Email.Text;

            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

                    string query = $"UPDATE Registration SET [Username] = '{username}', [Password] = '{password}', [Firstname] = '{firstname}', [Lastname] = '{lastname}', [Birthdate] = '{birthdate}', [Gender] = '{gender}', [IDNumber] = '{idNumber}', [Course] = '{course}', [Year] = '{year}', [Email] = '{email}' WHERE [Id] = {selectedId}";

                    //para ma save ang updated Registration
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

        private void btn_SAVE_Click(object sender, EventArgs e)
        {
            username = txtUsername.Text;
            password = txtPassword.Text;
            firstname = tb_InputFirstname.Text;
            lastname = tb_InputLastname.Text;
            birthdate = dtp_ChangeBDay.Value;
            gender = cb_Gender.Text;
            idNumber = tb_InputID.Text;
            course = cb_InputCourse.Text;
            year = cb_selectYear.Text;
            email = tb_Email.Text;

            try
            {
                string query = $"INSERT INTO Registration([Username], [Password], [Firstname], [Lastname], [Birthdate], [Gender], [IDNumber], [Course], [Year], [Email]) VALUES ('{username}', '{password}', '{firstname}', '{lastname}', '{birthdate}', '{gender}', '{idNumber}', '{course}', '{year}', '{email}')";

                //para ma save ang gi insert na form
                DBHelper.DBHelper.ModifyRecord(query);

                MessageBox.Show("Data has been added.", "Save new user", MessageBoxButtons.OK, MessageBoxIcon.Information);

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


        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            tb_InputFirstname.Clear();
            tb_InputLastname.Clear();
            cb_Gender.SelectedIndex = -1;
            tb_InputID.Clear();
            cb_InputCourse.SelectedIndex = -1;
            cb_selectYear.SelectedIndex = -1;
            tb_Email.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtPassword.Text = row.Cells["Password"].Value.ToString();
            }

        }
        private void AdminDataUpdate_Load(object sender, EventArgs e)
        {
            FillDataGridView();
        }
        private void tb_Search_TextChanged(object sender, EventArgs e)
        {
            FillDataGridView(tb_Search.Text);
        }
        private void btn_Dashboard_Click(object sender, EventArgs e)
        {
            AdminDashboard a = new AdminDashboard(name);
            a.Show();
            this.Hide();
        }
        private void lbl_firstname_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbl_MessageWelcome_Click(object sender, EventArgs e)
        {

        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void lbl_Welcome_Click(object sender, EventArgs e)
        {

        }
     

        private void tb_InputLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_InputFirstName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }

        
    }
}
