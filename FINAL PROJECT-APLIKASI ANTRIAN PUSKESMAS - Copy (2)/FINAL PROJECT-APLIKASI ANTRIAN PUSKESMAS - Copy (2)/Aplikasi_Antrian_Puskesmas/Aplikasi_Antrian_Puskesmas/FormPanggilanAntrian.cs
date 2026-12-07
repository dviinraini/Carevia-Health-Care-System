using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aplikasi_Antrian_Puskesmas
{
    public partial class FormPanggilanAntrian : Form
    {
        public FormPanggilanAntrian()
        {
            InitializeComponent();
        }

        private void FormLaporan_Load(object sender, EventArgs e)
        {
            LoadPoli();
            LoadAntrian();
        }
        private void LoadAntrian()
        {
            Koneksi k = new Koneksi();
            k.conn.Open();

            string query = @"
    SELECT 
        a.IdAntrian,
        a.NoAntrian,
        p.NamaPasien,
        a.Poli,
        a.Status
    FROM Antrian a
    INNER JOIN Pasien p ON a.IdPasien = p.IdPasien";

            SqlDataAdapter da = new SqlDataAdapter(query, k.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvAntrian.DataSource = dt;

            k.conn.Close();
        }

        private void dgvAntrian_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNomorAntrian.Text = dgvAntrian.Rows[e.RowIndex].Cells["NoAntrian"].Value.ToString();
                txtNamaPasien.Text = dgvAntrian.Rows[e.RowIndex].Cells["NamaPasien"].Value.ToString();
                cmbPoli.Text = dgvAntrian.Rows[e.RowIndex].Cells["Poli"].Value.ToString();
            }
        }

        private void btnPanggil_Click(object sender, EventArgs e)
        {
            Koneksi k = new Koneksi();
            k.conn.Open();

            string query = @"
    UPDATE Antrian
    SET Status = 'Dipanggil'
    WHERE NoAntrian = @no AND Poli = @poli";

            SqlCommand cmd = new SqlCommand(query, k.conn);
            cmd.Parameters.AddWithValue("@no", txtNomorAntrian.Text);
            cmd.Parameters.AddWithValue("@poli", cmbPoli.Text);

            cmd.ExecuteNonQuery();

            k.conn.Close();

            LoadAntrian();
        }
        private void LoadPoli()
        {
            cmbPoli.Items.Clear();
            cmbPoli.Items.Add("Umum");
            cmbPoli.Items.Add("Gigi");
            cmbPoli.Items.Add("KIA");
            cmbPoli.Items.Add("Lab");
        }
    }
}
