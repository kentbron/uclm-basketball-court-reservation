using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace MyProject
{
    public partial class Login : Form
    {
        
        
        public static string sendtext = "";
        public Login()
        {

            InitializeComponent();
            TB_InputPassword.PasswordChar = '*';
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        ///Log -  in process
        private void btn_Login_Click_1(object sender, EventArgs e)
        {
            string username = tb_UserInput.Text;
            string password = TB_InputPassword.Text;

            try
            {
                //to connect the database
                Connection.Connection.DB();

               
                //Eselect nya ang Registration Table and Select (Username, Password) para ma identify niya og naa ba data ang gi input then log in
                string query = "SELECT * FROM Registration WHERE [Username] = @Username AND [Password] = @Password";

                OleDbCommand command = new OleDbCommand(query, Connection.Connection.conn);

                
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);

               // para ma excute ang ma read ang data
                OleDbDataReader reader = command.ExecuteReader();

                
                if (reader.HasRows)
                {
                    reader.Read();
                    username = reader["Username"].ToString();

                    timer1.Enabled = true;
                    timer1.Start();
                    timer1.Interval = 1;
                    progressBar1.Maximum = 200;
                    timer1.Tick += new EventHandler(Timer1_Tick);
                }
                else
                {
                    MessageBox.Show("Invalid Username and Password");
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Connection.Connection.conn.Close();
            }
        }
        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value != 200)
            {
                progressBar1.Value += 1;
            }
            else
            {
                timer1.Stop();
                this.Hide();
                UserDashboard userDashboard = new UserDashboard(tb_UserInput.Text);
                userDashboard.Show();
                progressBar1.Value = 0;
            }
        }
       
        //Sign up process
        private void btn_SignUp_Click(object sender, EventArgs e)
        {

            timer2.Enabled = true;
            timer2.Start();
            timer2.Interval = 1; 

            progressBar1.Maximum = 200;
            progressBar1.Value = 0;

          
            timer2.Tick += new EventHandler(timer2_Tick);

        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value != 200)
            {
                progressBar1.Value += 1;
            }
            else
            {
                timer2.Stop();
                this.Hide();
                Registration registration = new Registration();
                registration.Show();
                progressBar1.Value = 0;
            }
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
     

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void TB_InputPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_UserInput_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void timer3_Tick(object sender, EventArgs e)
        {

        }
    }
}


