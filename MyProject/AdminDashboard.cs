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
    public partial class AdminDashboard : Form
    {
        private string name = "";
        
        public AdminDashboard(string name)
        {
            InitializeComponent();
            this.name = name;
            setWelcomeMessage(name);
        }

        public void setWelcomeMessage(string name)
        {
            tb_Welcome.Text = "Welcome " + name + "!";
        }
      

        private void btn_Profile_Click(object sender, EventArgs e)
        {
            AdminDataUpdate admin = new AdminDataUpdate(name);
            admin.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminBookingManagement adminBookingManagement = new AdminBookingManagement(name);
            adminBookingManagement.Show();
            this.Hide();
        }
        private void btn_LogOut_Click(object sender, EventArgs e)
        {
            FirstPage firstPage = new FirstPage();
            firstPage.Show();
            this.Hide();

        }
        private void btn_ManageEvent_Click(object sender, EventArgs e)
        {
            AdminEvent admin = new AdminEvent(name);
            admin.Show();
            this.Hide();
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void tb_Welcome_TextChanged(object sender, EventArgs e)
        {

        }

        private void gb_Design_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel_Slide_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void btn_TransactionofBooking_Click(object sender, EventArgs e)
        {
            AdminTransactionforReservation adminTransactionforReservation = new AdminTransactionforReservation(name);
            adminTransactionforReservation.Show();  
            this.Hide();
        }

        private void btn_TransactionLog_Click(object sender, EventArgs e)
        {
            EventTransactionLogManager eventTransactionLogManager = new EventTransactionLogManager(name);
            eventTransactionLogManager.Show();
            this.Hide();
        }
    }
}
