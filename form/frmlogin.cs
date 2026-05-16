using Farmland_Managementsystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Farmland_Managementsystem
{
    public partial class frmlogin : Form
    {
        public frmlogin()
        {
            InitializeComponent();
        }
        public static string ComputeSha256(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
        public static class CurrentUser
        {
            public static int ID { get; set; }
            public static string Role { get; set; }

        }
        private void button1_Click(object sender, EventArgs e)
        {
        
            string username = tbusn.Text;
            string inputPassword = tbpw.Text;


            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(inputPassword))
            {
                MessageBox.Show("Username dan password harus diisi!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedInput = ComputeSha256(inputPassword);

            try
            {
                using (SqlConnection conn = Koneksi.GetConn())

                {
                    conn.Open();
                    string query = "SELECT id, role, is_active FROM users WHERE username = @username AND password = @password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", hashedInput);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int isActive = Convert.ToInt32(reader["is_active"]);
                                string role = reader["role"].ToString();

                                if (isActive == 0)
                                {
                                    MessageBox.Show("Akun Anda tidak aktif!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                    return;
                                }

                                if (role.ToLower() == "farmer")
                                {
                                    MessageBox.Show("Farmer tidak diizinkan masuk ke sistem ini.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                                    return;
                                }

                                CurrentUser.ID = Convert.ToInt32(reader["id"]);
                                CurrentUser.Role = role;
                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Username atau password salah!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan pada database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void tbusn_enter(object sender, EventArgs e)
        {
            if (tbusn.Text == "Username")
            {
                tbusn.Text = "";
                tbusn.ForeColor = Color.Black;
            }
        }

        private void tbpw_Enter(object sender, EventArgs e)
        {
            if (tbpw.Text == "Password")
            {
                tbpw.Text = "";
                tbpw.UseSystemPasswordChar = true;
                tbpw.ForeColor = Color.Black;
            }
        }

        private void tbusn_Leave(object sender, EventArgs e)
        {
            if (tbusn.Text == "")
            {
                tbusn.Text = "Username";
                tbusn.ForeColor = Color.DarkGray;

            }
        }

        private void tbpw_Leave(object sender, EventArgs e)
        {
            if (tbpw.Text == "")
            {
                tbpw.Text = "Password";
                tbpw.UseSystemPasswordChar = false;
                tbpw.ForeColor = Color.DarkGray;
            }
        }

        private void cbvp_CheckedChanged(object sender, EventArgs e)
        {
            if (cbvp.Checked)
            {
                tbpw.UseSystemPasswordChar = false;
            }
            else
            {
                tbpw.UseSystemPasswordChar= true;
            }
        }
    }
}