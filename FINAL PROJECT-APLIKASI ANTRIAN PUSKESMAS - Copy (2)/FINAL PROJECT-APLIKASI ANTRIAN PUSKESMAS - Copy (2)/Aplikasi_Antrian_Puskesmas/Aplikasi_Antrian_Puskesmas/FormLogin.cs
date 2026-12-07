using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Aplikasi_Antrian_Puskesmas
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Koneksi k = new Koneksi(); k.conn.Open(); string sql = "SELECT * FROM Petugas WHERE Username='" + txtUsn.Text + "' AND Password='" + txtPw.Text + "'"; SqlCommand cmd = new SqlCommand(sql, k.conn); SqlDataReader dr = cmd.ExecuteReader(); 
            if (dr.Read()) { FormMenuUtama frm = new FormMenuUtama(); 
            frm.Show(); this.Hide(); } 
            else { MessageBox.Show("Username atau Password Salah"); }
            k.conn.Close();
        }

    }
}
