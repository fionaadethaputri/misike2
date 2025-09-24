using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManajemenToko2
{
    public partial class FormKategori 
    {
        public FormKategori()
        {
            InitializeComponent();
        }

        private void FormKategori_Load(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = null;
            SqlDataReader reader = null;

            try
            {
                sqlConnection = Koneksi.GetConnection();
                sqlConnection.Open(); 

                SqlCommand cmd = new SqlCommand("SELECT * FROM Kategori", sqlConnection);
                reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    cmbKategori.Items.Clear();
                    while (reader.Read())
                    {
                        cmbKategori.Items.Add(reader["Nama"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show($"Terjadi kesalahan: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                
                reader?.Close();
                sqlConnection?.Close();
            }
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            MessageBox.Show("Anda memilih kategori: " +
            cmbKategori.SelectedItem.ToString());
        }
    }
}

