using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace MyProject.Connection
{
    class Connection
    {
        public static OleDbConnection conn;
        private static string dbconnect = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Application.StartupPath + "\\Account.accdb";

        public static void DB()
        {
            try
            {
               conn = new OleDbConnection(dbconnect);
               conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
