using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class SiparisDetayEkle : Page
    {
        // SQL Server bağlantı dizesi
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Sayfa yüklendiğinde yapılacak bir şey yok
        }

        protected void btnEkle_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = "";

            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(txtSiparisID.Text) ||
                string.IsNullOrWhiteSpace(txtCantaID.Text) ||
                string.IsNullOrWhiteSpace(txtAdet.Text) ||
                string.IsNullOrWhiteSpace(txtBirimFiyat.Text))
            {
                lblMesaj.Text = "Lütfen tüm alanları doldurun!";
                return;
            }

            // Sayısal alanların kontrolü
            if (!int.TryParse(txtSiparisID.Text, out int siparisID))
            {
                lblMesaj.Text = "Sipariş ID geçerli bir sayı olmalıdır!";
                return;
            }
            if (!int.TryParse(txtCantaID.Text, out int cantaID))
            {
                lblMesaj.Text = "Çanta ID geçerli bir sayı olmalıdır!";
                return;
            }
            if (!int.TryParse(txtAdet.Text, out int adet))
            {
                lblMesaj.Text = "Adet geçerli bir sayı olmalıdır!";
                return;
            }
            if (!decimal.TryParse(txtBirimFiyat.Text, out decimal birimFiyat))
            {
                lblMesaj.Text = "Birim Fiyat geçerli bir sayı olmalıdır!";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = @"INSERT INTO SiparisDetay (SiparisID, CantaID, Adet, BirimFiyat)
                                   VALUES (@SiparisID, @CantaID, @Adet, @BirimFiyat)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@SiparisID", siparisID);
                        cmd.Parameters.AddWithValue("@CantaID", cantaID);
                        cmd.Parameters.AddWithValue("@Adet", adet);
                        cmd.Parameters.AddWithValue("@BirimFiyat", birimFiyat);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMesaj.ForeColor = System.Drawing.Color.Green;
                lblMesaj.Text = "Sipariş detayı başarıyla eklendi!";

                // Alanları temizle
                txtSiparisID.Text = "";
                txtCantaID.Text = "";
                txtAdet.Text = "";
                txtBirimFiyat.Text = "";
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