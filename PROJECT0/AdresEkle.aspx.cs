using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class AdresEkle : Page
    {
        // SQL Server bağlantı dizesi
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Sayfa yüklendiğinde yapılacak bir şey yok
        }

        protected void btnEkle_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = ""; // Önce mesajı temizle

            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(txtMusteriID.Text) ||
                string.IsNullOrWhiteSpace(txtAdresBasligi.Text) ||
                string.IsNullOrWhiteSpace(txtIl.Text) ||
                string.IsNullOrWhiteSpace(txtIlce.Text) ||
                string.IsNullOrWhiteSpace(txtAcikAdres.Text))
            {
                lblMesaj.Text = "Lütfen tüm alanları doldurun!";
                return;
            }

            try
            {
                if (!int.TryParse(txtMusteriID.Text, out int musteriID))
                {
                    lblMesaj.Text = "Müşteri ID geçerli bir sayı olmalıdır!";
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = @"INSERT INTO Adres (MusteriID, AdresBasligi, Il, Ilce, AcikAdres) 
                                   VALUES (@MusteriID, @AdresBasligi, @Il, @Ilce, @AcikAdres)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@MusteriID", musteriID);
                        cmd.Parameters.AddWithValue("@AdresBasligi", txtAdresBasligi.Text);
                        cmd.Parameters.AddWithValue("@Il", txtIl.Text);
                        cmd.Parameters.AddWithValue("@Ilce", txtIlce.Text);
                        cmd.Parameters.AddWithValue("@AcikAdres", txtAcikAdres.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMesaj.ForeColor = System.Drawing.Color.Green;
                lblMesaj.Text = "Adres başarıyla eklendi!";

                // Alanları temizle
                txtMusteriID.Text = "";
                txtAdresBasligi.Text = "";
                txtIl.Text = "";
                txtIlce.Text = "";
                txtAcikAdres.Text = "";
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