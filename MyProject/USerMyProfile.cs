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
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MyProject
{
    public partial class USerMyProfile : Form
    {
        private string username = "";
        private string fullname = "";
        private string IDnumber = "";
        private string PurposeofReservation = "";
        private DateTime Reservation = DateTime.Now;
        private string timestart = "";
        private string timeend = "";
        

        public USerMyProfile(string username)
        {
            InitializeComponent();
            this.username = username;
            LoadUserData();


        }
        private void btn_LogOut_Click(object sender, EventArgs e)
        {
            FirstPage firstPage = new FirstPage();
            firstPage.Show();
            this.Hide();
        }

        private void btn_Reservation_Click(object sender, EventArgs e)
        {
            UserReservationForm userReservation = new UserReservationForm(username, fullname,IDnumber, PurposeofReservation, Reservation, timestart, timeend);
            userReservation.Show();
            this.Hide();
        }

        private void LoadUserData()
        {
            Connection.Connection.DB();
            try
            {
                string query = "SELECT * FROM Registration WHERE Username = @Username";
                OleDbCommand command = new OleDbCommand(query,Connection.Connection.conn);

                command.Parameters.AddWithValue("@Username", username);
                OleDbDataReader reader = command.ExecuteReader();

               //to Read all my information in Registration
                if (reader.HasRows)
                {
                    reader.Read();
                    tb_ChangeFirstname.Text = reader["Firstname"].ToString();
                    tb_ChangeLastname.Text = reader["Lastname"].ToString();
                    dateTimePicker1.Value = DateTime.Parse(reader["Birthdate"].ToString());
                    tb_InputID.Text = reader["IDNumber"].ToString();
                    cb_InputCourse.Text = reader["Course"].ToString();
                    cb_selectYear.Text = reader["Year"].ToString();
                    tb_Email.Text = reader["Email"].ToString();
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
        private void MyProfile_Load(object sender, EventArgs e)
        {

        }
      
       
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void tb_Email_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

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

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void lbl_IDNumber_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Birthdate_Click(object sender, EventArgs e)
        {

        }

        private void tb_ChangeLastname_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_LastName_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Firstname_Click(object sender, EventArgs e)
        {

        }

        private void tb_ChangeFirstname_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel_UpperDesign_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel_Slide_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_Profile_Click(object sender, EventArgs e)
        {
            USerMyProfile userProfile = new USerMyProfile(username);
            userProfile.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

    
        private void button1_Click(object sender, EventArgs e)
        {
            UserReservationUpdateCheckData u = new UserReservationUpdateCheckData(username);
            u.Show();
            this.Hide();

        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            string firstname = tb_ChangeFirstname.Text;
            string lastname = tb_ChangeLastname.Text;
            DateTime birthdate = dateTimePicker1.Value;
            string idNumber = tb_InputID.Text;
            string course = cb_InputCourse.Text;
            string year = cb_selectYear.Text;
            string email = tb_Email.Text;

            MyProject.Connection.Connection.DB();
            try
            {
                string query = "UPDATE Registration SET [Firstname] = @Firstname, [Lastname] = @Lastname, [Birthdate] = @Birthdate, [IDNumber] = @IDNumber, [Course] = @Course, [Year] = @Year, [Email] = @Email WHERE [Username] = @Username";
                OleDbCommand command = new OleDbCommand(query, MyProject.Connection.Connection.conn);

                command.Parameters.AddWithValue("@Firstname", firstname);
                command.Parameters.AddWithValue("@Lastname", lastname);
                command.Parameters.AddWithValue("@Birthdate", birthdate);
                command.Parameters.AddWithValue("@IDNumber", idNumber);
                command.Parameters.AddWithValue("@Course", course);
                command.Parameters.AddWithValue("@Year", year);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Username", username);

                command.ExecuteNonQuery();
                MessageBox.Show("Profile updated successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                MyProject.Connection.Connection.conn.Close();
            }
        }

        private void btn_Security_Click(object sender, EventArgs e)
        {
            SecurityPassword securityPassword = new SecurityPassword(username);
            securityPassword.Show();
            this.Hide();
        }
    }
    }

