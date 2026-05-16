using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Farmland_Managementsystem
{
    public partial class frmland : Form
    {
        private int selectedId = -1;

        public frmland()
        {
            InitializeComponent();
            InitializeGridColumns();
            LoadComboTanaman();
            LoadComboPetani();
            TampilData();

        }

        private void InitializeGridColumns()
        {

           
        }

        public void TampilData()
        {
            try
            {
                using (SqlConnection conn = Koneksi.GetConn())
                {
                  
                    string query = @"SELECT f.id, f.name, f.area, u.name as farmer_name, c.name as crop_name, 
                                    f.planting_date, f.harvest_date, f.is_active, f.farmer_id, f.crop_id 
                                    FROM fields f 
                                    LEFT JOIN users u ON f.farmer_id = u.id 
                                    LEFT JOIN crops c ON f.crop_id = c.id 
                                    ORDER BY f.is_active DESC, f.planting_date DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                 
                    if (!dt.Columns.Contains("status_tanaman"))
                        dt.Columns.Add("status_tanaman", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        DateTime tglTanam = Convert.ToDateTime(row["planting_date"]).Date;
                        DateTime tglPanen = Convert.ToDateTime(row["harvest_date"]).Date;
                        DateTime today = DateTime.Now.Date;

                        if (today < tglTanam) row["status_tanaman"] = "Pending";
                        else if (today <= tglPanen) row["status_tanaman"] = "Growing";
                        else row["status_tanaman"] = "Ready to Harvest";
                    }

                    dgvland.DataSource = dt;
                    dgvland.Columns["id"].Visible = false;
                    dgvland.Columns["farmer_id"].Visible = false;
                    dgvland.Columns["crop_id"].Visible = false;

                    UpdateGridVisuals();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal tampil data: " + ex.Message);
            }
        }

        private void UpdateGridVisuals()
        {
            foreach (DataGridViewRow row in dgvland.Rows)
            {
                if (row.IsNewRow) continue;

                bool isActive = Convert.ToBoolean(row.Cells["is_active"].Value);
                string statusTanaman = row.Cells["status_tanaman"].Value.ToString();

              
                if (!isActive) 
                {
                    row.DefaultCellStyle.BackColor = Color.Red;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                else
                {
                    row.DefaultCellStyle.ForeColor = Color.Black;
                    if (statusTanaman == "Pending") row.DefaultCellStyle.BackColor = Color.Gray;
                    else if (statusTanaman == "Growing") row.DefaultCellStyle.BackColor = Color.Yellow;
                    else if (statusTanaman == "Ready to Harvest") row.DefaultCellStyle.BackColor = Color.Green;
                }
            }
        }

        

        private void EnableForm()
        {
            tbnamalahan.Enabled = tbluaslahan.Enabled = cbpetani.Enabled =
            cbtanaman.Enabled = dtptt.Enabled = dtptp.Enabled =
            rbopen.Enabled = rbclose.Enabled = true;

            btnsave.Visible = btncancel.Visible = true;
        }
        private void DeleteData(int id)
        {
            try
            {
                using (SqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();
                    string query = "DELETE FROM fields WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    TampilData();
                    MessageBox.Show("Data berhasil dihapus");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal hapus: " + ex.Message);
            }
        }

      
        private void LoadComboPetani()
        {
            try
            {
                using (SqlConnection conn = Koneksi.GetConn())
                {
                    string query = "SELECT id, name FROM users WHERE role = 'farmer' AND is_active = 1";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cbpetani.DataSource = dt;
                    cbpetani.DisplayMember = "name";
                    cbpetani.ValueMember = "id";
                    cbpetani.SelectedIndex = -1;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error muat petani: " + ex.Message); }
        }

        private void LoadComboTanaman()
        {
            try
            {
                using (SqlConnection conn = Koneksi.GetConn())
                {
                    string query = "SELECT id, name FROM crops";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cbtanaman.DataSource = dt;
                    cbtanaman.DisplayMember = "name";
                    cbtanaman.ValueMember = "id";
                    cbtanaman.SelectedIndex = -1;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error muat tanaman: " + ex.Message); }
        }

        private void dgvland_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvland.Columns[e.ColumnIndex].Name == "edit")
            {
                EnableForm();
                DataGridViewRow row = dgvland.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["id"].Value);
                tbnamalahan.Text = row.Cells["name"].Value.ToString();
                tbluaslahan.Text = row.Cells["area"].Value.ToString();
                cbpetani.SelectedValue = row.Cells["farmer_id"].Value;
                cbtanaman.SelectedValue = row.Cells["crop_id"].Value;
                dtptt.Value = Convert.ToDateTime(row.Cells["planting_date"].Value);
                dtptp.Value = Convert.ToDateTime(row.Cells["harvest_date"].Value);

                if (Convert.ToBoolean(row.Cells["is_active"].Value)) rbopen.Checked = true;
                else rbclose.Checked = true;
            }
            else if (dgvland.Columns[e.ColumnIndex].Name == "Hapus")
            {
                var confirm = MessageBox.Show("Hapus data lahan ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvland.Rows[e.RowIndex].Cells["id"].Value);
                    DeleteData(id);
                }
            }
        }

        private void btnsave_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbnamalahan.Text) || cbpetani.SelectedIndex == -1 || cbtanaman.SelectedIndex == -1)
            {
                MessageBox.Show("Semua field harus diisi!");
                return;
            }


            if (!decimal.TryParse(tbluaslahan.Text, out decimal luas) || luas <= 0)
            {
                MessageBox.Show("Luas lahan harus lebih besar dari 0");
                return;
            }


            if (dtptp.Value.Date <= dtptt.Value.Date)
            {
                MessageBox.Show("Tanggal Panen harus lebih besar dari Tanggal Tanam");
                return;
            }

            try
            {
                using (SqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();


                    string checkQuery = "SELECT COUNT(*) FROM fields WHERE name = @name AND id != @id";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@name", tbnamalahan.Text);
                    checkCmd.Parameters.AddWithValue("@id", selectedId);
                    if ((int)checkCmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Nama lahan sudah digunakan!");
                        return;
                    }

                    string query;
                    if (selectedId == -1)
                    {
                        query = @"INSERT INTO fields (name, area, farmer_id, crop_id, planting_date, harvest_date, is_active, created_at) 
                                 VALUES (@name, @area, @farmer, @crop, @tanam, @panen, @active, GETDATE())";
                    }
                    else
                    {
                        query = @"UPDATE fields SET name=@name, area=@area, farmer_id=@farmer, crop_id=@crop, 
                                 planting_date=@tanam, harvest_date=@panen, is_active=@active WHERE id=@id";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (selectedId != -1) cmd.Parameters.AddWithValue("@id", selectedId);

                    cmd.Parameters.AddWithValue("@name", tbnamalahan.Text);
                    cmd.Parameters.AddWithValue("@area", luas);
                    cmd.Parameters.AddWithValue("@farmer", cbpetani.SelectedValue);
                    cmd.Parameters.AddWithValue("@crop", cbtanaman.SelectedValue);
                    cmd.Parameters.AddWithValue("@tanam", dtptt.Value.Date);
                    cmd.Parameters.AddWithValue("@panen", dtptp.Value.Date);
                    cmd.Parameters.AddWithValue("@active", rbopen.Checked ? 1 : 0);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data berhasil disimpan!");
                    TampilData();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saat menyimpan: " + ex.Message);
            }
        }

        private void btncancel_Click_1(object sender, EventArgs e)
        {

        }

        private void btnedit_Click(object sender, EventArgs e)
        {

        }
    }
}
