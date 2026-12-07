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
    public partial class FormAmbilAntrean : Form
    {
        Koneksi k = new Koneksi();

        int idPasien = 0;

        string poli = "";
        string kodePoli = "";
        public FormAmbilAntrean()
        {
            InitializeComponent();
        }

        private void FormAmbilAntrean_Load(object sender, EventArgs e)
        {

        }

        private void btnCariPasien_Click(object sender, EventArgs e)
        {
            k.conn.Open();

            string sql =
            "SELECT * FROM Pasien WHERE NIK='" +
            txtNIKBPJS.Text +
            "' OR NoBPJS='" +
            txtNIKBPJS.Text + "'";

            SqlCommand cmd =
                new SqlCommand(sql, k.conn);

            SqlDataReader dr =
                cmd.ExecuteReader();

            if (dr.Read())
            {
                idPasien =
                    Convert.ToInt32(
                    dr["IdPasien"]);

                txtNamaPasien.Text =
                    dr["NamaPasien"].ToString();
            }
            else
            {
                idPasien = 0;

                txtNamaPasien.Text = "-";

                MessageBox.Show(
                "Data tidak ditemukan, silakan ambil antrian pendaftaran");
            }

            k.conn.Close();
        }

        private void btnPndftrn_Click(object sender, EventArgs e)
        {
            poli = "Pendaftaran";
            kodePoli = "A";

            k.conn.Open();

            string sql =
            "SELECT COUNT(*) FROM Antrian WHERE Poli='Umum'";

            SqlCommand cmd =
                new SqlCommand(sql, k.conn);

            int jumlah =
                Convert.ToInt32(cmd.ExecuteScalar());

            jumlah++;

            txtNoAntrian.Text =
                "A-" + jumlah.ToString("000");

            k.conn.Close();
        }

        private void btnUmum_Click(object sender, EventArgs e)
        {
            poli = "Umum";
            kodePoli = "U";

            k.conn.Open();

            string sql =
            "SELECT COUNT(*) FROM Antrian WHERE Poli='Umum'";

            SqlCommand cmd =
                new SqlCommand(sql, k.conn);

            int jumlah =
                Convert.ToInt32(cmd.ExecuteScalar());

            jumlah++;

            txtNoAntrian.Text = "U-" + jumlah.ToString("000");

            string sqlSimpan = "INSERT INTO Antrian " + "(Tanggal, IdPasien, Poli, NomorAntrian, Status) " +
                               "VALUES('" + DateTime.Now.ToString("yyyy-MM-dd") +   "'," + idPasien + ",'Umum','" +
                               txtNoAntrian.Text + "','Menunggu')";

            SqlCommand cmdSimpan =  new SqlCommand(sqlSimpan, k.conn);
            cmdSimpan.ExecuteNonQuery();

            MessageBox.Show( "Nomor Antrian Anda : " + txtNoAntrian.Text);

            k.conn.Close();
        }

        private void btnGigi_Click(object sender, EventArgs e)
        {
            poli = "Gigi";
            kodePoli = "G";

            k.conn.Open();

            string sql =
            "SELECT COUNT(*) FROM Antrian WHERE Poli='Umum'";

            SqlCommand cmd =
                new SqlCommand(sql, k.conn);

            int jumlah =
                Convert.ToInt32(cmd.ExecuteScalar());

            jumlah++;

            txtNoAntrian.Text = "G-" + jumlah.ToString("000");

            string sqlSimpan = "INSERT INTO Antrian " + "(Tanggal, IdPasien, Poli, NomorAntrian, Status) " +
                   "VALUES('" + DateTime.Now.ToString("yyyy-MM-dd") + "'," + idPasien + ",'Umum','" +
                   txtNoAntrian.Text + "','Menunggu')";

            SqlCommand cmdSimpan = new SqlCommand(sqlSimpan, k.conn);
            cmdSimpan.ExecuteNonQuery();

            MessageBox.Show("Nomor Antrian Anda : " + txtNoAntrian.Text);

            k.conn.Close();
        }

        private void btnAnak_Click(object sender, EventArgs e)
        {
            poli = "Anak";
            kodePoli = "AK";

            k.conn.Open();

            string sql =
            "SELECT COUNT(*) FROM Antrian WHERE Poli='Umum'";

            SqlCommand cmd =
                new SqlCommand(sql, k.conn);

            int jumlah =
                Convert.ToInt32(cmd.ExecuteScalar());

            jumlah++;

            txtNoAntrian.Text =  "AK-" + jumlah.ToString("000");
            string sqlSimpan = "INSERT INTO Antrian " + "(Tanggal, IdPasien, Poli, NomorAntrian, Status) " +
                   "VALUES('" + DateTime.Now.ToString("yyyy-MM-dd") + "'," + idPasien + ",'Umum','" +
                   txtNoAntrian.Text + "','Menunggu')";

            SqlCommand cmdSimpan = new SqlCommand(sqlSimpan, k.conn);
            cmdSimpan.ExecuteNonQuery();

            MessageBox.Show("Nomor Antrian Anda : " + txtNoAntrian.Text);

            k.conn.Close();
        }

        private void btnJiwa_Click(object sender, EventArgs e)
        {
            poli = "Jiwa";
            kodePoli = "J";

            k.conn.Open();

            string sql =
            "SELECT COUNT(*) FROM Antrian WHERE Poli='Umum'";

            SqlCommand cmd =
                new SqlCommand(sql, k.conn);

            int jumlah =
                Convert.ToInt32(cmd.ExecuteScalar());

            jumlah++;

            txtNoAntrian.Text = "J-" + jumlah.ToString("000");
            string sqlSimpan = "INSERT INTO Antrian " + "(Tanggal, IdPasien, Poli, NomorAntrian, Status) " +
                   "VALUES('" + DateTime.Now.ToString("yyyy-MM-dd") + "'," + idPasien + ",'Umum','" +
                   txtNoAntrian.Text + "','Menunggu')";

            SqlCommand cmdSimpan = new SqlCommand(sqlSimpan, k.conn);
            cmdSimpan.ExecuteNonQuery();

            MessageBox.Show("Nomor Antrian Anda : " + txtNoAntrian.Text);

            k.conn.Close();
        }

        private void btnKIA_Click(object sender, EventArgs e)
        {
            poli = "KIA";
            kodePoli = "K";

            k.conn.Open();

            string sql =
            "SELECT COUNT(*) FROM Antrian WHERE Poli='Umum'";

            SqlCommand cmd =
                new SqlCommand(sql, k.conn);

            int jumlah =
                Convert.ToInt32(cmd.ExecuteScalar());

            jumlah++;

            txtNoAntrian.Text = "K-" + jumlah.ToString("000");

            string sqlSimpan = "INSERT INTO Antrian " + "(Tanggal, IdPasien, Poli, NomorAntrian, Status) " +
                   "VALUES('" + DateTime.Now.ToString("yyyy-MM-dd") + "'," + idPasien + ",'Umum','" +
                   txtNoAntrian.Text + "','Menunggu')";

            SqlCommand cmdSimpan = new SqlCommand(sqlSimpan, k.conn);
            cmdSimpan.ExecuteNonQuery();

            MessageBox.Show("Nomor Antrian Anda : " + txtNoAntrian.Text);

            k.conn.Close();
        }

        private void btnLansia_Click(object sender, EventArgs e)
        {
            poli = "Lansia";
            kodePoli = "L";

            k.conn.Open();

            string sql =
            "SELECT COUNT(*) FROM Antrian WHERE Poli='Umum'";

            SqlCommand cmd =
                new SqlCommand(sql, k.conn);

            int jumlah =
                Convert.ToInt32(cmd.ExecuteScalar());

            jumlah++;

            txtNoAntrian.Text = "L-" + jumlah.ToString("000");

            string sqlSimpan = "INSERT INTO Antrian " + "(Tanggal, IdPasien, Poli, NomorAntrian, Status) " +
                   "VALUES('" + DateTime.Now.ToString("yyyy-MM-dd") + "'," + idPasien + ",'Umum','" +
                   txtNoAntrian.Text + "','Menunggu')";

            SqlCommand cmdSimpan = new SqlCommand(sqlSimpan, k.conn);
            cmdSimpan.ExecuteNonQuery();

            MessageBox.Show("Nomor Antrian Anda : " + txtNoAntrian.Text);

            k.conn.Close();
        }

        private void btnGizi_Click(object sender, EventArgs e)
        {
            poli = "Gizi";
            kodePoli = "G";

            k.conn.Open();

            string sql =
            "SELECT COUNT(*) FROM Antrian WHERE Poli='Umum'";

            SqlCommand cmd =
                new SqlCommand(sql, k.conn);

            int jumlah =
                Convert.ToInt32(cmd.ExecuteScalar());

            jumlah++;

            txtNoAntrian.Text = "G-" + jumlah.ToString("000");

            string sqlSimpan = "INSERT INTO Antrian " + "(Tanggal, IdPasien, Poli, NomorAntrian, Status) " +
                   "VALUES('" + DateTime.Now.ToString("yyyy-MM-dd") + "'," + idPasien + ",'Umum','" +
                   txtNoAntrian.Text + "','Menunggu')";

            SqlCommand cmdSimpan = new SqlCommand(sqlSimpan, k.conn);
            cmdSimpan.ExecuteNonQuery();

            MessageBox.Show("Nomor Antrian Anda : " + txtNoAntrian.Text);

            k.conn.Close();
        }

        private void btnCetak_Click(object sender, EventArgs e)
        {
            k.conn.Open();

            string sql =
            "SELECT COUNT(*) FROM Antrian WHERE Poli='" +
            poli + "'";

            SqlCommand cmd =
                new SqlCommand(sql, k.conn);

            int jumlah =
                Convert.ToInt32(
                cmd.ExecuteScalar());

            jumlah++;

            txtNoAntrian.Text =
                kodePoli + "-" +
                jumlah.ToString("000");

            k.conn.Close();
        }
    }
}
