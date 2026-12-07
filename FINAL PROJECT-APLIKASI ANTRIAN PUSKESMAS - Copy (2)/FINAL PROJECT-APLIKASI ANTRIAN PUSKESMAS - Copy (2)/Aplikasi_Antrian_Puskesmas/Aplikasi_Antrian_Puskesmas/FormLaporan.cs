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
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace Aplikasi_Antrian_Puskesmas
{
    public partial class FormLaporan : Form
    {
        Koneksi k = new Koneksi();
        public FormLaporan()
        {
            InitializeComponent();
        }
        public void TampilData()
        {

        }

        private void FormLaporann_Load(object sender, EventArgs e)
        {
            TampilData();
        }

        private void btnTampilkan_Click(object sender, EventArgs e)
        {
            k.conn.Open();

            string sql =
            "SELECT " +
            "Antrian.Tanggal, " +
            "Pasien.NamaPasien, " +
            "Antrian.Poli, " +
            "Antrian.NomorAntrian, " +
            "Antrian.Status " +
            "FROM Antrian " +
            "LEFT JOIN Pasien " +
            "ON Antrian.IdPasien = Pasien.IdPasien " +
            "WHERE CONVERT(date, Antrian.Tanggal) = '" +
            dtpTanggal.Value.ToString("yyyy-MM-dd") +
            "'";

            SqlDataAdapter da =
                new SqlDataAdapter(sql, k.conn);

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            dgvLaporan.DataSource = dt;

            k.conn.Close();
        }

        private void btnExpotPDF_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "PDF File|*.pdf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                Document doc =
                    new Document(PageSize.A4);

                PdfWriter.GetInstance(
                    doc,
                    new FileStream(
                        sfd.FileName,
                        FileMode.Create));

                doc.Open();

                // LOGO
                iTextSharp.text.Image logo =
                    iTextSharp.text.Image.GetInstance(
                    @"Assets\logo.png");

                logo.ScaleToFit(80f, 80f);

                doc.Add(logo);

                // KOP SURAT
                Paragraph p1 =
                    new Paragraph(
                    "PEMERINTAH KABUPATEN BANYUMAS");

                p1.Alignment =
                    Element.ALIGN_CENTER;

                doc.Add(p1);

                Paragraph p2 =
                    new Paragraph(
                    "DINAS KESEHATAN");

                p2.Alignment =
                    Element.ALIGN_CENTER;

                doc.Add(p2);

                Paragraph p3 =
                    new Paragraph(
                    "PUSKESMAS II PURWOKERTO UTARA");

                p3.Alignment =
                    Element.ALIGN_CENTER;

                doc.Add(p3);

                Paragraph p4 =
                    new Paragraph(
                    "Alamat : Jl. Jatisari No. 29 Purwokerto Utara");

                p4.Alignment =
                    Element.ALIGN_CENTER;

                doc.Add(p4);

                doc.Add(
                    new Paragraph(
                    "========================================================"));

                doc.Add(
                    new Paragraph(" "));

                Paragraph judul =
                    new Paragraph(
                    "LAPORAN DATA ANTRIAN PASIEN");

                judul.Alignment =
                    Element.ALIGN_CENTER;

                doc.Add(judul);

                doc.Add(
                    new Paragraph(
                    "Tanggal Cetak : "
                    + DateTime.Now.ToString("dd-MM-yyyy")));

                doc.Add(
                    new Paragraph(" "));

                // TABEL
                PdfPTable table =
                    new PdfPTable(
                    dgvLaporan.Columns.Count);

                foreach (DataGridViewColumn col
                    in dgvLaporan.Columns)
                {
                    table.AddCell(
                        col.HeaderText);
                }

                foreach (DataGridViewRow row
                    in dgvLaporan.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell
                            in row.Cells)
                        {
                            table.AddCell(
                            cell.Value == null ?
                            "" :
                            cell.Value.ToString());
                        }
                    }
                }

                doc.Add(table);

                doc.Close();

                MessageBox.Show(
                    "PDF Berhasil Dibuat");
            }
        }
    }
}
