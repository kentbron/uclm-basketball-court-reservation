using MyProject.Connection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MyProject
{
    public partial class SecurityPassword : Form
    {
        private string username = "";
        private string fullname = "";
        private string IDnumber = "";
        private string PurposeofReservation = "";
        private DateTime Reservation= DateTime.Now;
        private string timestart = "";
        private string timeend = "";
        
      
        public SecurityPassword(string username)
        {
            InitializeComponent();
            this.username = username;
            tb_Password.PasswordChar = '*';
            this.LoadCurrentUserData();
        }

      

        private void SecurityPassword_Load(object sender, EventArgs e)
        {
            
        }
        private void LoadCurrentUserData()
        {
            try
            {
                Connection.Connection.DB();
                string query = "SELECT [Username], [Password] FROM Registration WHERE [Username] = @Username";
                OleDbCommand command = new OleDbCommand(query, Connection.Connection.conn);
                command.Parameters.AddWithValue("@Username", username);

                OleDbDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    tb_Username.Text = reader["Username"].ToString();
                    tb_Password.Text = reader["Password"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading user data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Connection.Connection.conn.Close();
            }
        }

       

        private void btn_save_Click(object sender, EventArgs e)
        {
            string newPassword = tb_Password.Text;
            string newUsername = tb_Username.Text;

            // Check if input is empty or null
            if (string.IsNullOrWhiteSpace(newUsername) || string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Please enter both a new username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Connection.Connection.DB();
                string query = "UPDATE Registration SET [Username] = @NewUsername, [Password] = @NewPassword WHERE [Username] = @Username";
                OleDbCommand command = new OleDbCommand(query, Connection.Connection.conn);
                command.Parameters.AddWithValue("@NewUsername", newUsername);
                command.Parameters.AddWithValue("@NewPassword", newPassword);
                command.Parameters.AddWithValue("@Username", username);

                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Username and password updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    username = newUsername; // Update the current username
                }
                else
                {
                    MessageBox.Show("Failed to update username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Connection.Connection.conn.Close();
            }
        }
        private void btn_Security_Click(object sender, EventArgs e)
        {

        }
        private void cb_showpassword_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_showpassword.Checked)
            {
                tb_Password.UseSystemPasswordChar = true;
            }
            else
            {
                tb_Password.UseSystemPasswordChar = false;
            }
        }

        private void btn_Reservation_Click(object sender, EventArgs e)
        {
            UserReservationForm userReservation = new UserReservationForm(username, fullname,IDnumber, PurposeofReservation, Reservation, timestart, timeend);
            userReservation.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            UserReservationForm userReservation = new UserReservationForm(username, fullname, IDnumber,PurposeofReservation, Reservation, timestart, timeend);
            userReservation.Show();
            this.Hide();
        }

        private void btn_Profile_Click(object sender, EventArgs e)
        {
            USerMyProfile userProfile = new USerMyProfile(username);
            userProfile.Show();
            this.Hide();
        }

        private void btn_LogOut_Click(object sender, EventArgs e)
        {
            FirstPage firstPage = new FirstPage();
            firstPage.Show();
            this.Hide();
        }
    }
}