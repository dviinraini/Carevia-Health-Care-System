using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Aplikasi_Antrian_Puskesmas
{
    internal class Koneksi
    {
    public SqlConnection conn =
    new SqlConnection(
    @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=DBAntrianPuskesmas;
              Integrated Security=True");
    }
}
