using System;
using System.Data.OleDb;
using System.Reflection.Emit;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MyProject
{
    public partial class UserDashboard : Form
    {


        private string username="";
        private string IDnumber = "";
        private string fullname = "";
        private string PurposeofReservation = "";
        private DateTime Reservation = DateTime.Now ;
        private string timestart = "";
        private string timeend = "";

        public UserDashboard(string username)
        {
            InitializeComponent();
            this.username = username;
           setWelcomeMessage(username);

        }
       
        public void setWelcomeMessage(string username)
        {
            tb_Welcome.Text = "Welcome " + username + "!";
        }

        private void btn_Reservation_Click(object sender, EventArgs e)
        {
             
            UserReservationForm userReservation = new UserReservationForm(username, fullname, IDnumber, PurposeofReservation, Reservation, timestart,timeend);
            userReservation.Show();
            this.Hide();


        }
        private void btn_LogOut_Click(object sender, EventArgs e)
        {
            FirstPage firstPage = new FirstPage();
            firstPage.Show();
            this.Hide();
        }
        private void btn_Profile_Click(object sender, EventArgs e)
        {
            USerMyProfile userProfile = new USerMyProfile(username);
            userProfile.Show();
            this.Hide();
        }
        private void UserDashboard_Load(object sender, EventArgs e)
        {

        }


        private void gb_Design_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void tb_Welcome_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel_Slide_Paint(object sender, PaintEventArgs e)
        {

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

        private void btn_Security_Click(object sender, EventArgs e)
        {
            SecurityPassword securityPassword = new SecurityPassword(username);
            securityPassword.Show();
            this.Hide();
        }
    }
}