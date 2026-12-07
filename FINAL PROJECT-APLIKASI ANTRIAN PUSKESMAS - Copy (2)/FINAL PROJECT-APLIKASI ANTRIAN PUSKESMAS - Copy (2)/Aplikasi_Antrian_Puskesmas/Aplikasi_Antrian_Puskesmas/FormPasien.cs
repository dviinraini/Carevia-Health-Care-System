using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Aplikasi_Antrian_Puskesmas
{
    public partial class FormPasien : Form
    {
        Koneksi k = new Koneksi();
        public FormPasien()
        {
            InitializeComponent();
        }
        public void TampilData()
        {
            k.conn.Open();

            SqlDataAdapter da =
                new SqlDataAdapter("SELECT * FROM Pasien", k.conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvPasien.DataSource = dt;

            k.conn.Close();
        }

        private void FormPasien_Load(object sender, EventArgs e)
        {
            TampilData();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string jk = "";

            if (rbLaki.Checked == true)
            {
                jk = "Laki-Laki";
            }
            else if (rbPrm.Checked == true)
            {
                jk = "Perempuan";
            }

            k.conn.Open();

            string sql =
            "INSERT INTO Pasien VALUES('" +
            txtNIK.Text + "','" +
            txtBPJS.Text + "','" +
            txtNoRM.Text + "','" +
            txtNama.Text + "','" +
            jk + "','" +
            dtpTglLahir.Value.ToString("yyyy-MM-dd") + "','" +
            txtAlamat.Text + "')";

            SqlCommand cmd = new SqlCommand(sql, k.conn);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Data Berhasil Disimpan");

            k.conn.Close();

            TampilData();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            txtNIK.Clear();
            txtBPJS.Clear();
            txtNoRM.Clear();
            txtNama.Clear();
            txtAlamat.Clear();

            rbLaki.Checked = false;
            rbPrm.Checked = false;
        }

        private void dgvPasien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNIK.Text = dgvPasien.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtBPJS.Text = dgvPasien.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtNoRM.Text = dgvPasien.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtNama.Text = dgvPasien.Rows[e.RowIndex].Cells[4].Value.ToString();

            string jk = dgvPasien.Rows[e.RowIndex].Cells[5].Value.ToString();

            if (jk == "Laki-Laki")
            {
                rbLaki.Checked = true;
            }
            else if (jk == "Perempuan")
            {
                rbPrm.Checked = true;
            }

            dtpTglLahir.Value =
                Convert.ToDateTime(
                dgvPasien.Rows[e.RowIndex].Cells[6].Value);

            txtAlamat.Text =
                dgvPasien.Rows[e.RowIndex].Cells[7].Value.ToString();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (txtNIK.Text == "")
            {
                MessageBox.Show("Pilih Data Dahulu");
            }
            else
            {
                k.conn.Open();

                string sql =
                "DELETE FROM Pasien WHERE NIK='" + txtNIK.Text + "'";

                SqlCommand cmd = new SqlCommand(sql, k.conn);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Data Berhasil Dihapus");

                k.conn.Close();

                TampilData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string jk = "";

            if (rbLaki.Checked == true)
            {
                jk = "Laki-Laki";
            }
            else if (rbPrm.Checked == true)
            {
                jk = "Perempuan";
            }

            k.conn.Open();

            string sql =
            "UPDATE Pasien SET " +
            "BPJS='" + txtBPJS.Text + "'," +
            "NoRM='" + txtNoRM.Text + "'," +
            "Nama='" + txtNama.Text + "'," +
            "JenisKelamin='" + jk + "'," +
            "TanggalLahir='" + dtpTglLahir.Value.ToString("yyyy-MM-dd") + "'," +
            "Alamat='" + txtAlamat.Text + "'" +
            " WHERE NIK='" + txtNIK.Text + "'";

            SqlCommand cmd = new SqlCommand(sql, k.conn);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Data Berhasil Diupdate");

            k.conn.Close();

            TampilData();
        }
    }
}
