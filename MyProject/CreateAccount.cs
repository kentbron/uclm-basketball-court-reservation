using System;
using System.Windows.Forms;

namespace MyProject
{
    public partial class CreateAccount : Form
    {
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



        public CreateAccount(string firstname, string lastname, DateTime birthdate, string gender, string idNumber, string course, string year, string email)
        {
            InitializeComponent();

            // Receive the data passed from the Registration form
            this.firstname = firstname;
            this.lastname = lastname;
            this.birthdate = birthdate;
            this.gender = gender;
            this.idNumber = idNumber;
            this.course = course;
            this.year = year;
            this.email = email;
            tb_password.PasswordChar = '*';
            TB_InputPassword.PasswordChar = '*';

            
        }

        private bool ValidatePassword(string password)
        {
            if (password.Length <= 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.");
                return false;
            }
            return true;
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(tb_UserName.Text))
            {
                MessageBox.Show("Please enter a username.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(tb_password.Text))
            {
                MessageBox.Show("Please enter a password.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(TB_InputPassword.Text))
            {
                MessageBox.Show("Please confirm your password.");
                return false;
            }

            if (tb_password.Text != TB_InputPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return false;
            }

            if (!ValidatePassword(tb_password.Text))
                return false;

            return true;
        }
        private void btn_Enter_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            // Store the entered username and password
            username = tb_UserName.Text;
            password = tb_password.Text;

            // Save all data to the Registration table
            string sql = "INSERT INTO Registration ([Username], [Password], [Firstname], [Lastname], [Birthdate], [Gender], [IDNumber], [Course], [Year], [Email]) VALUES ('" + username + "', '" + password + "', '" + firstname + "', '" + lastname + "', '" + birthdate + "', '" + gender + "', '" + idNumber + "', '" + course + "', '" + year + "', '" + email + "')";
            
            //Modify Inserted Registration para ma save
            DBHelper.DBHelper.ModifyRecord(sql);

            MessageBox.Show("Successfully Created Account!");

            //balik sa log in form
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to go back to the Registration Form?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
                Registration registrationForm = new Registration();
                registrationForm.Show();
            }
        }
       
        private void cb_showPassword_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void cb_ConfirmPassword_CheckedChanged(object sender, EventArgs e)
        {
           
        }
        private void tb_UserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_assword_TextChanged(object sender, EventArgs e)
        {

        }

        private void TB_InputPassword_TextChanged(object sender, EventArgs e)
        {

        }

        
        private void CreateAccount_Load(object sender, EventArgs e)
        {

        }
    }
}
