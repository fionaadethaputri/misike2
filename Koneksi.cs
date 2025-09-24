using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManajemenToko2
    {
    internal class Koneksi
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = "Data Source=ADRIANA\\SQLEXPRESS;Initial Catalog=TokoDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";

            return new SqlConnection(connectionString);
        }
    }
}
