using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Farmland_Managementsystem
{
    public class Koneksi
    {
        public static string connstring = @"Data Source=DESKTOP-NGVNIN6\SQLEXPRESS;Initial Catalog=SmartFarmingDB;Integrated security=true";

        public static SqlConnection GetConn()
        {
            return new SqlConnection(connstring);
        }

        public static bool Cekkoneksi()
        {
            try
            {
                using (SqlConnection conn = GetConn())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("theres an error on the database" + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    


}
}



      