using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aplikasi_Antrian_Puskesmas
{
    public partial class FormMenuUtama : Form
    {
        public FormMenuUtama()
        {
            InitializeComponent();
        }

        private void FormMenuUtama_Load(object sender, EventArgs e)
        {

        }

        private void btnDataPasien_Click(object sender, EventArgs e)
        {
            FormPasien frm = new FormPasien();
            frm.Show();
        }

        private void btnAmbil_Click(object sender, EventArgs e)
        {
            FormAmbilAntrean frm = new FormAmbilAntrean();
            frm.Show();
        }

        private void btnPanggil_Click(object sender, EventArgs e)
        {
            FormPanggilanAntrian frm = new FormPanggilanAntrian();
            frm.Show();
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            FormLaporan frm = new FormLaporan();
            frm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FormLogin frm = new FormLogin();
            frm.Show();

            this.Hide();
        }
    }
}
