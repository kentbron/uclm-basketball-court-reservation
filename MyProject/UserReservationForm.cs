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
    public partial class UserReservationForm : Form
    {
        private string username = "";
        private string fullname = "";
        private string IDnumber = "";
        private string PurposeofReservation="";
        private DateTime Reservation;
        private string timestart="";
        private string timeend = "";
      
        
        public UserReservationForm(string username,string fullname,string IDnumber, string PurposeofReservation, DateTime Reservation, string timestart, string timeend)
        {
            this.username = username;
            this.fullname = fullname;
            this.IDnumber = IDnumber;
            this.PurposeofReservation = PurposeofReservation;
            this.Reservation = Reservation;
            this.timestart = timestart;
            this.timeend = timeend;
            InitializeComponent();
        }
        public void setVariabletoText()
        {
            

        }
        private void btn_ReserveNow_Click(object sender, EventArgs e)
        {
            fullname = tb_Fullname.Text;
            IDnumber = tb_IDnumber.Text;
            PurposeofReservation = tb_InputPurpose.Text;
            Reservation = DTP_Reservation.Value;
            timestart = cb_Start.Text;
            timeend = cb_End.Text;

            try
            {
                string query = $"INSERT INTO Reservation([Fullname],[IDNumber],[Purpose of Reservation], [Date of Reservation], [Time Start], [Time End]) VALUES ('{fullname}','{IDnumber}','{PurposeofReservation}', '{Reservation}', '{timestart}', '{timeend}')";

                //Para ma save ang imo gi modify na record to acll modifyRecord method
                DBHelper.DBHelper.ModifyRecord(query);

                MessageBox.Show("Booking has been Process.", "Wait for Status", MessageBoxButtons.OK, MessageBoxIcon.Information);

               

               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }



        private void panel_Slide_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void gb_Design_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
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

        private void btn_Reservation_Click(object sender, EventArgs e)
        {
            UserReservationForm userReservation = new UserReservationForm(username,fullname,IDnumber,PurposeofReservation, Reservation, timestart, timeend);
            userReservation.Show();
            this.Hide();
        }

        private void gb_Reservation_Enter(object sender, EventArgs e)
        {

        }

        private void lbl_Purpose_Click(object sender, EventArgs e)
        {

        }

        private void lbl_DateOfReservation_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Start_Click(object sender, EventArgs e)
        {

        }

        private void lbl_End_Click(object sender, EventArgs e)
        {

        }

        private void tb_InputPurpose_TextChanged(object sender, EventArgs e)
        {

        }

        private void DTP_Reservation_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cb_Start_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cb_End_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
        private void btn_LogOut_Click(object sender, EventArgs e)
        {
            FirstPage firstPage = new FirstPage();
            firstPage.Show();
            this.Hide();
        }

       

        private void UserReservationForm_Load(object sender, EventArgs e)
        {

        }

       
        private void button1_Click_2(object sender, EventArgs e)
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

        private void tb_Username_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_Username_Click(object sender, EventArgs e)
        {

        }
    }
}
