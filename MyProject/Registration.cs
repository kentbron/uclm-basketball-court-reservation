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
    public partial class Registration : Form
    {
        private string username = "";
        private string password = ""; 
        private string firstname = "";
        private string lastname = "";
        private DateTime birthdate;
        private string gender = "";
        private string idNumber = "";
        private string course = "";
        private string year = "";
        private string email = "";


        public Registration()
        {
            InitializeComponent();
        }

        private void tb_InputUserName_TextChanged(object sender, EventArgs e)
        {

        }
        private bool ValidateInput()
        {
            //to check if tanan detail is Null or empty
            if (string.IsNullOrWhiteSpace(tb_InputUserName.Text) ||
                string.IsNullOrWhiteSpace(tb_InputLastname.Text) ||
                string.IsNullOrWhiteSpace(tb_InputID.Text) ||
                string.IsNullOrWhiteSpace(tb_Email.Text) ||
                cb_Gender.SelectedItem == null ||
                cb_InputCourse.SelectedItem == null ||
                cb_selectYear.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all required fields.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btn_NEXT_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            // Para Store the entered data
            firstname = tb_InputUserName.Text;
            lastname = tb_InputLastname.Text;
            birthdate = dateTimePicker1.Value;
            gender = cb_Gender.Text;
            idNumber = tb_InputID.Text;
            course = cb_InputCourse.Text;
            year = cb_selectYear.Text;
            email = tb_Email.Text;

            // Open the CreateAccount form and pass the data
            CreateAccount createAccountForm = new CreateAccount(firstname, lastname, birthdate, gender, idNumber, course, year, email);
            createAccountForm.Show();
            this.Hide();
        }
        public void SetCredentials(string username, string password)
        {
            this.username = username;
            this.password = password;
            FinalizeRegistration();
        }

        private void FinalizeRegistration()
        {
            // Create account with saved username and password
            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            {
                string sql = "INSERT INTO Registration([Username],[Password],[Firstname],[Lastname],[Birthdate],[IDNumber],[Year],[Email])  VALUES('" + username + "','" + password + "','" + firstname + "','" + lastname + "','" + birthdate + "','" + idNumber + "','" + year + "','" + email + "')";
                
                //to save ang gi insert na Registration sa Sign_UP
                DBHelper.DBHelper.ModifyRecord(sql);
            }

            string message = "Registration successful!";
            string title = "Success";
  
            MessageBoxButtons buttons = MessageBoxButtons.OK;
            MessageBox.Show(message, title,buttons);
            Login login = new Login();
            login.Show();
            this.Hide();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void tb_Email_TextChanged(object sender, EventArgs e)
        {

        }

        private void cb_Gender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            string message = "Registration cancelled.";
            string title = "Cancelled";
            MessageBoxButtons buttons = MessageBoxButtons.OK;
            MessageBox.Show(message, title, buttons);
            FirstPage p = new FirstPage();
            p.Show();
            this.Hide();
        }

        private void cb_selectYear_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cb_InputCourse_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tb_InputID_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_year_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Course_Click(object sender, EventArgs e)
        {

        }

        private void lbl_IDNumber_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lbl_Birthdate_Click(object sender, EventArgs e)
        {

        }

        private void tb_InputLastname_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_Lastname_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Firstname_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Registration_Load(object sender, EventArgs e)
        {

        }
    }
}
