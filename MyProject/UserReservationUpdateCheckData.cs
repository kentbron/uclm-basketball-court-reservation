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
    public partial class UserReservationUpdateCheckData : Form
    {
        private string username = "";
        private string fullname = "";
        private string IDnumber = "";
        private string PurposeofReservation = "";
        private DateTime Reservation = DateTime.Now;
        private string timestart = "";
        private string timeend = "";
        public UserReservationUpdateCheckData(string username)
        {
            this.username = username;
            InitializeComponent();
            
            LoadDataEvent();



        }
        private void tb_Idnumber_TextChanged(object sender, EventArgs e)
        {
            string idNumber = tb_Idnumber.Text;
            LoadDataMyBooking(idNumber);
        }
        private void LoadDataMyBooking(string idNumber)
        {
            try
            {
                // connect sa database
                OleDbConnection conn = Connection.Connection.conn;
                conn.Open();

                // Query to retrieve reservations na ma match sa entered ID number
                string query = "SELECT * FROM Reservation WHERE IDNumber LIKE @IDNumber";

                // Execute ang query with parameter
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@IDNumber", "%" + idNumber + "%");

                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                // Display datagrid
                dataGridView1.DataSource = dataTable;

                // Close connection
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }
        private void LoadDataEvent()
        {
            try
            {
                // to connect
                OleDbConnection conn = Connection.Connection.conn;
                conn.Open();

                //to Select ang query
                string query = "SELECT * FROM Event";

                // to execute ang  query
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                // Display datagrid
               dgv_Event.DataSource = dataTable;

                 //Close ang connection
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }
        private void UserReservationUpdateCheckData_Load(object sender, EventArgs e)
        {

        }

        private void btn_Profile_Click(object sender, EventArgs e)
        {
            USerMyProfile userProfile = new USerMyProfile(username);
            userProfile.Show();
            this.Hide();
        }

        private void btn_Reservation_Click(object sender, EventArgs e)
        {
            UserReservationForm userReservation = new UserReservationForm(username, fullname, IDnumber, PurposeofReservation, Reservation, timestart, timeend);
            userReservation.Show();
            this.Hide();
        }

        private void btn_Security_Click(object sender, EventArgs e)
        {
            SecurityPassword securityPassword = new SecurityPassword(username);
            securityPassword.Show();
            this.Hide();
        }

        private void panel_Slide_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            UserReservationUpdateCheckData u = new UserReservationUpdateCheckData(username);
            u.Show();
            this.Hide();

        }

        private void btn_LogOut_Click(object sender, EventArgs e)
        {
            FirstPage firstPage = new FirstPage();
            firstPage.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_Event_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lbl_MyBookReservation_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Event_Click(object sender, EventArgs e)
        {

        }

       
    }
}

