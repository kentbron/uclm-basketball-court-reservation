using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace MyProject
{
    public class TransactionLogManager
    {
        public static bool LogTransaction(string eventTransactionType, string eventTitle, DateTime eventDate, string timeStart, string timeEnd, string status)
        {
            try
            {
                Connection.Connection.DB(); // Open the connection
                OleDbConnection conn = Connection.Connection.conn;

                string query = "INSERT INTO EventTransactionLog (EventTransactionType, EventTitle, DateOfEvent, TimeStart, TimeEnd, Status) VALUES (@EventTransactionType, @EventTitle, @DateOfEvent, @TimeStart, @TimeEnd, @Status)";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                cmd.Parameters.AddWithValue("@EventTransactionType", eventTransactionType);
                cmd.Parameters.AddWithValue("@EventTitle", eventTitle);
                cmd.Parameters.AddWithValue("@DateOfEvent", eventDate);
                cmd.Parameters.AddWithValue("@TimeStart", timeStart);
                cmd.Parameters.AddWithValue("@TimeEnd", timeEnd);
                cmd.Parameters.AddWithValue("@Status", status);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error logging transaction: " + ex.Message);
                return false;
            }
            finally
            {
                if (Connection.Connection.conn.State == ConnectionState.Open)
                {
                    Connection.Connection.conn.Close(); // Close the connection
                }
            }
        }
    }
}