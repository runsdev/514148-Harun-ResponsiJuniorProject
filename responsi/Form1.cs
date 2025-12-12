using Npgsql;
using System.Data;

namespace responsi
{
    public partial class Form1 : Form
    {
        private NpgsqlConnection? conn;
        private string sql = string.Empty;
        private string sql2 = string.Empty;
        private NpgsqlCommand? cmd;
        private NpgsqlCommand? cmd2;
        private DataTable? dt;
        private DataTable? dt2;
        private string? selectedDevId = null;

        public Form1()
        {
            InitializeComponent();

            if (!TestDatabaseConnection())
            {
                return;
            }

            LoadData();
            LoadProyek();

            if (comboBox2.Items.Count > 0)
                comboBox2.SelectedIndex = 0;
        }

        private bool TestDatabaseConnection()
        {
            try
            {
                if (!DatabaseConfig.TestConnection(out string connError))
                {
                    MessageBox.Show(
                        $"Koneksi database gagal!\n\n{connError}\n\nSilakan periksa konfigurasi database di DatabaseConfig.cs",
                        "Error Koneksi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error saat memeriksa database:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private void LoadData()
        {
            try
            {
                conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
                conn.Open();

                sql = @"SELECT d._id_dev, d._nama_dev, d._nama_proyek, d._status_kontrak, 
                              d._fitur_selesai, d._jumlah_bug, p.budget
                       FROM dev_select() d
                       LEFT JOIN proyek p ON d._nama_proyek = p.nama_proyek";
                cmd = new NpgsqlCommand(sql, conn);
                dt = new DataTable();
                NpgsqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);

                dt.Columns.Add("Skor", typeof(double));
                dt.Columns.Add("Total Gaji", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    string idDev = row["_id_dev"]?.ToString() ?? "";
                    string namaDev = row["_nama_dev"]?.ToString() ?? "";
                    string namaProyek = row["_nama_proyek"]?.ToString() ?? "";
                    string statusKontrak = row["_status_kontrak"]?.ToString() ?? "";
                    int fiturSelesai = Convert.ToInt32(row["_fitur_selesai"]);
                    int jumlahBug = Convert.ToInt32(row["_jumlah_bug"]);
                    decimal budget = row["budget"] != DBNull.Value ? Convert.ToDecimal(row["budget"]) : 0;

                    Developer developer = Developer.Create(idDev, namaDev, namaProyek, statusKontrak,
                                                          fiturSelesai, jumlahBug, budget);

                    double skor = developer.CalculateSkor();
                    decimal totalGaji = developer.CalculateTotalGaji();

                    row["Skor"] = skor;

                    if (totalGaji == 0 && budget > 0)
                    {
                        row["Total Gaji"] = "Under Budget";
                    }
                    else
                    {
                        row["Total Gaji"] = string.Format("Rp {0:N0}", totalGaji);
                    }
                }

                dataGridView1.DataSource = dt;

                sql2 = "SELECT * FROM proyek ORDER BY id_proyek";
                cmd2 = new NpgsqlCommand(sql2, conn);
                dt2 = new DataTable();
                NpgsqlDataReader rd2 = cmd2.ExecuteReader();
                dt2.Load(rd2);
                dataGridView2.DataSource = dt2;
                conn.Close();

                DataTable statusEnum = new DataTable();
                statusEnum.Columns.Add(
                    "status_kontrak",
                    typeof(string)
                );
                statusEnum.Rows.Add("Freelance");
                statusEnum.Rows.Add("Full-time");

                comboBox2.DataSource = statusEnum;
                comboBox2.DisplayMember = "status_kontrak";
                comboBox2.ValueMember = "status_kontrak";

                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["_id_dev"].HeaderText = "ID Developer";
                    dataGridView1.Columns["_nama_dev"].HeaderText = "Nama Developer";
                    dataGridView1.Columns["_nama_proyek"].HeaderText = "Proyek";
                    dataGridView1.Columns["_status_kontrak"].HeaderText = "Status Kontrak";
                    dataGridView1.Columns["_fitur_selesai"].HeaderText = "Fitur Selesai";
                    dataGridView1.Columns["_jumlah_bug"].HeaderText = "Jumlah Bug";
                    dataGridView1.Columns["budget"].Visible = false;
                    dataGridView1.Columns["Skor"].HeaderText = "Skor";
                    dataGridView1.Columns["Total Gaji"].HeaderText = "Total Gaji";
                }

                if (dataGridView2.Columns.Count > 0)
                {
                    dataGridView2.Columns["id_proyek"].HeaderText = "ID Proyek";
                    dataGridView2.Columns["nama_proyek"].HeaderText = "Nama Proyek";
                    dataGridView2.Columns["client"].HeaderText = "Client";
                    dataGridView2.Columns["budget"].HeaderText = "Budget";
                }

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProyek()
        {
            try
            {
                conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
                conn.Open();
                sql = "SELECT id_proyek, nama_proyek FROM proyek ORDER BY nama_proyek";
                cmd = new NpgsqlCommand(sql, conn);
                DataTable dtProyek = new DataTable();
                NpgsqlDataReader rd = cmd.ExecuteReader();
                dtProyek.Load(rd);

                comboBox1.DataSource = dtProyek;
                comboBox1.DisplayMember = "nama_proyek";
                comboBox1.ValueMember = "id_proyek";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            selectedDevId = null;
            textBox1.Clear(); // nama developer
            textBox6.Text = "0"; // fitur selesai
            textBox5.Text = "0"; // jumlah bug
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
            if (comboBox2.Items.Count > 0)
                comboBox2.SelectedIndex = 0;

            label10.Text = "Klik baris untuk memilih";
            label10.ForeColor = Color.FromArgb(52, 152, 219);

            button2.Enabled = false; // update button
            button3.Enabled = false; // delete button
            dataGridView1.ClearSelection();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Nama developer tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBox1.SelectedValue == null)
                {
                    MessageBox.Show("Pilih proyek terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBox2.SelectedItem == null)
                {
                    MessageBox.Show("Pilih status kontrak terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(textBox6.Text, out int fiturSelesai) || fiturSelesai < 0)
                {
                    MessageBox.Show("Fitur selesai harus berupa angka positif!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(textBox5.Text, out int jumlahBug) || jumlahBug < 0)
                {
                    MessageBox.Show("Jumlah bug harus berupa angka positif!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
                conn.Open();
                sql = "INSERT INTO developer (nama_dev, id_proyek, status_kontrak, fitur_selesai, jumlah_bug) VALUES (@nama_dev, @id_proyek, @status_kontrak, @fitur_selesai, @jumlah_bug)";
                cmd = new NpgsqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@nama_dev", textBox1.Text);
                cmd.Parameters.AddWithValue("@id_proyek", comboBox1.SelectedValue);
                cmd.Parameters.AddWithValue("@status_kontrak", comboBox2.SelectedValue);
                cmd.Parameters.AddWithValue("@fitur_selesai", fiturSelesai);
                cmd.Parameters.AddWithValue("@jumlah_bug", jumlahBug);

                var result = cmd.ExecuteNonQuery();
                if ((int)result == 1)
                {
                    MessageBox.Show("Developer berhasil ditambahkan!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Gagal menambahkan developer!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedDevId))
            {
                MessageBox.Show("Pilih developer yang akan diubah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Nama developer tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(textBox6.Text, out int fiturSelesai) || fiturSelesai < 0)
                {
                    MessageBox.Show("Fitur selesai harus berupa angka positif!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(textBox5.Text, out int jumlahBug) || jumlahBug < 0)
                {
                    MessageBox.Show("Jumlah bug harus berupa angka positif!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
                conn.Open();
                sql = "SELECT dev_update(@id_dev, @nama_dev, @id_proyek, @status_kontrak, @fitur_selesai, @jumlah_bug)";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id_dev", selectedDevId);
                cmd.Parameters.AddWithValue("@nama_dev", textBox1.Text);
                cmd.Parameters.AddWithValue("@id_proyek", comboBox1.SelectedValue);
                cmd.Parameters.AddWithValue("@status_kontrak", comboBox2.SelectedValue);
                cmd.Parameters.AddWithValue("@fitur_selesai", fiturSelesai);
                cmd.Parameters.AddWithValue("@jumlah_bug", jumlahBug);

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Data developer berhasil diubah!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearForm();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message + selectedDevId + comboBox1.SelectedText + comboBox2.SelectedText, "Gagas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedDevId))
            {
                MessageBox.Show("Pilih developer yang akan dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Apakah Anda yakin ingin menghapus developer ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString))
                    {
                        conn.Open();
                        sql = "SELECT dev_delete(@id_dev)";
                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id_dev", selectedDevId);

                            var result = (int)cmd.ExecuteScalar()!;
                            if (result == 1)
                            {
                                MessageBox.Show("Developer berhasil dihapus!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadData();
                                ClearForm();
                            }
                            else
                            {
                                MessageBox.Show("Gagal menghapus developer!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedDevId = row.Cells["_id_dev"].Value?.ToString()?.Trim() ?? "";
                textBox1.Text = row.Cells["_nama_dev"].Value?.ToString() ?? "";

                string proyekName = row.Cells["_nama_proyek"].Value?.ToString() ?? "";
                for (int i = 0; i < comboBox1.Items.Count; i++)
                {
                    DataRowView? drv = comboBox1.Items[i] as DataRowView;
                    if (drv != null && drv["nama_proyek"]?.ToString() == proyekName)
                    {
                        comboBox1.SelectedIndex = i;
                        break;
                    }
                }

                string statusKontrak = row.Cells["_status_kontrak"].Value?.ToString() ?? "";
                for (int i = 0; i < comboBox2.Items.Count; i++)
                {
                    DataRowView? drv = comboBox2.Items[i] as DataRowView;
                    if (drv != null && drv["status_kontrak"]?.ToString() == statusKontrak)
                    {
                        comboBox2.SelectedIndex = i;
                        break;
                    }
                }

                textBox6.Text = row.Cells["_fitur_selesai"].Value?.ToString() ?? "0";
                textBox5.Text = row.Cells["_jumlah_bug"].Value?.ToString() ?? "0";

                label10.Text = selectedDevId;
                label10.ForeColor = Color.FromArgb(231, 76, 60);

                button2.Enabled = true;
                button3.Enabled = true;
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private string FormatToRupiah(object value)
        {
            if (value == null || value == DBNull.Value)
                return "Rp 0";

            if (decimal.TryParse(value.ToString(), out decimal amount))
            {
                return string.Format("Rp {0:N0}", amount);
            }

            return "Rp 0";
        }

        private void dataGridView2_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView2.Columns[e.ColumnIndex].Name == "budget" && e.Value != null)
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal budget))
                {
                    e.Value = string.Format("Rp {0:N0}", budget);
                    e.FormattingApplied = true;
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dataGridView1_CellClick(sender, e);
            }
        }
    }
}
