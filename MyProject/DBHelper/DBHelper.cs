using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MyProject.DBHelper
{
    class DBHelper
    {
        public static string gen = "";
        public static OleDbConnection conn = null;
        public static OleDbCommand command;
        public static OleDbDataReader reader;

        public static void fill(string q, DataGridView dgv)
        {
            try
            {
               // Connection.Connection.DB();
                DataTable dt = new DataTable();
                OleDbDataAdapter data = null;
                OleDbCommand command = new OleDbCommand(q, Connection.Connection.conn);
                data = new OleDbDataAdapter(command);
                data.Fill(dt);
                dgv.DataSource = dt;
                Connection.Connection.conn.Close();


            }
            catch (Exception ex)
            {
                Connection.Connection.conn.Close();
                MessageBox.Show(ex.Message, "Error FillDataGridView", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
           
        }
   

        public static void ModifyRecord(string updates)
        {
            try
            {
                Connection.Connection.DB();
                OleDbCommand command = new OleDbCommand(updates, Connection.Connection.conn);
                command.ExecuteNonQuery();
                Connection.Connection.conn.Close();
            }
            catch (Exception ex)
            {
                Connection.Connection.conn.Close();
                MessageBox.Show("Error ---->" + updates + ex.Message);
            }
            
        }
        
        //To Count Decline Status
         public static int ExecuteDecline(string query)
        {                                           
                                                        //Ako Connection String
            OleDbConnection conn = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Application.StartupPath + "\\Account.accdb");
            try
            {
                conn.Open();
                OleDbCommand cmd = new OleDbCommand(query, conn);
                int result = (int)cmd.ExecuteScalar();
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
                return -1; // Indicate an error occurred
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        //To Count Approve Status
        public static int ExecuteApprove(string query)
        {
                                                           //Ako Connection String
            OleDbConnection conn = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Application.StartupPath + "\\Account.accdb");
            try
            {
                conn.Open();
                OleDbCommand cmd = new OleDbCommand(query, conn);
                int result = (int)cmd.ExecuteScalar();
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
                return -1; // Indicate an error occurred
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        //DB Name : Account
        //DB Table :Account, Registraion, Reservation, Event
        //Table : Acoount Field : ID, Username, Password
        /*Table: Registration :   ID, Username, Password, 
                                  Firstname,Lastname, Birthdate
                                  Gender,IDNumber,Course
                                  Year,Email*/
        /*Table: Reservation :    ID, Fullname,IDNumber ,Purpose of Reservation 
                                  Date of Reservation, Time Start
                                  Time End, Status */
        /*Table : Event      :    ID, Event TItle, Date of Event
                                   Time Start, Time End, Status*/


    }
}
