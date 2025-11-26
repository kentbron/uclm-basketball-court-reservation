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
    public partial class AdminLogin : Form
    {
        private string name;
        public static string sendtext = "";
        public AdminLogin()
        {
            InitializeComponent();
            TB_InputPassword.PasswordChar = '*';
        }

      

        private void cb_showpassword_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_showpassword.Checked)
            {
                TB_InputPassword.UseSystemPasswordChar = true;
            }
            else
            {
                TB_InputPassword.UseSystemPasswordChar = false;
            }
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            //retrieving username and password from the database
            try
            {
               Connection.Connection.DB();
                DBHelper.DBHelper.gen = "Select * from Account where [Username] = '" + tb_UserInput.Text + "' and [Password] = '" + TB_InputPassword.Text + "'";
                DBHelper.DBHelper.command = new OleDbCommand(DBHelper.DBHelper.gen, Connection.Connection.conn);
                DBHelper.DBHelper.reader = DBHelper.DBHelper.command.ExecuteReader();

                if (DBHelper.DBHelper.reader.HasRows)
                {
                    DBHelper.DBHelper.reader.Read();
                    name = DBHelper.DBHelper.reader["Username"].ToString();
                    //database  
                    tb_UserInput.Text = (DBHelper.DBHelper.reader["Username"].ToString());
                    TB_InputPassword.Text = (DBHelper.DBHelper.reader["Password"].ToString());

                    // open a next form  
                    //  Stocks s = new Stocks ();
                    //  s.Show();
                    //   this.Visible =false;//cosing the form
                    //   sale.Show();

                    timer1.Enabled = true;
                    timer1.Start();
                    timer1.Interval = 1;
                    progressBar1.Maximum = 200;
                    timer1.Tick += new EventHandler(timer1_Tick);


                }
                else
                {
                    MessageBox.Show("Invalid Username and Password");

                }
                Connection.Connection.conn.Close();
            }
            catch (Exception ex)
            {
                Connection.Connection.conn.Close();
                MessageBox.Show(ex.Message);


            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value != 200)
            {
                progressBar1.Value++;
            }
            else
            {
                timer1.Stop();
                this.Hide();
               AdminDashboard adminDashboard = new AdminDashboard(name);
                adminDashboard.Show();
                this.Hide();

                progressBar1.Value = 0;
                sendtext = tb_UserInput.Text;

            }
        }

        private void AdminLogin_Load(object sender, EventArgs e)
        {

        }
        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void tb_UserInput_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void TB_InputPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
