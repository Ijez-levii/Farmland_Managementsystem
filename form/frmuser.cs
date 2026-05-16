using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Farmland_Managementsystem
{
    public partial class frmuser : Form
    {
        public frmuser()
        {
            InitializeComponent();
            LoadUserData();
            DataGridViewButtonColumn btnReset = new DataGridViewButtonColumn();
            btnReset.Name = "ResetButton";
            btnReset.HeaderText = "Aksi Reset";
            btnReset.Text = "Reset Password";
            btnReset.UseColumnTextForButtonValue = true;
            dgvuser.Columns.Add(btnReset);
        }
        private void LoadUserData()
        {
            try
            {
                using (SqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();
                    string query = "SELECT name, username, role, phone, is_active FROM users";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvuser.DataSource = dt;

                     dgvuser.Columns["name"].HeaderText = "Name";
                    dgvuser.Columns["username"].HeaderText = "Username";
                    dgvuser.Columns["role"].HeaderText = "Role";
                    dgvuser.Columns["phone"].HeaderText = "Nomor Telepon";
                    dgvuser.Columns["is_active"].HeaderText = "Status";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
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
            private void dgvuser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
       
            if (frmlogin.CurrentUser.Role.ToLower() != "admin")
            {
                MessageBox.Show("Hanya Admin yang dapat mereset password!", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (e.RowIndex >= 0 && dgvuser.Columns[e.ColumnIndex].Name == "ResetButton")
            {
                string username = dgvuser.Rows[e.RowIndex].Cells["username"].Value.ToString();

                var confirm = MessageBox.Show($"Apakah Anda yakin ingin mereset password untuk user '{username}'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    
                    string newPasswordHash = frmlogin.ComputeSha256("abcdef");

                    try
                    {
                        using (SqlConnection conn = Koneksi.GetConn())
                        {
                            conn.Open();
                            string query = "UPDATE users SET password = @pass WHERE username = @user";
                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@pass", newPasswordHash);
                                cmd.Parameters.AddWithValue("@user", username);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        MessageBox.Show("Password berhasil direset menjadi 'abcdef'.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal mereset password: " + ex.Message);
                    }
                }
            }
        }

    }
}

