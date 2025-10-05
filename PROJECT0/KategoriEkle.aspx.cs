using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class KategoriEkle : Page
    {
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnEkle_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = "";

            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                lblMesaj.Text = "Lütfen kategori adını giriniz!";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = "INSERT INTO Kategori (KategoriAdi) VALUES (@KategoriAdi)";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@KategoriAdi", txtKategoriAdi.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMesaj.ForeColor = System.Drawing.Color.Green;
                lblMesaj.Text = "Kategori başarıyla eklendi!";
                txtKategoriAdi.Text = "";
            }
            catch (SqlException ex)
            {
                lblMesaj.Text = "SQL Hatası: " + ex.Message;
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}