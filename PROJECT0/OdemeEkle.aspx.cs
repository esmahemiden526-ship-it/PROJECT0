using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class OdemeEkle : Page
    {
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Page_Load boş, DropDownList yok
        }

        protected void btnEkle_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = "";

            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(txtSiparis.Text) ||
                string.IsNullOrWhiteSpace(txtTutar.Text) ||
                string.IsNullOrWhiteSpace(txtTarih.Text))
            {
                lblMesaj.Text = "Lütfen tüm alanları doldurun!";
                return;
            }

            try
            {
                // Değerleri güvenli şekilde al
                if (!int.TryParse(txtSiparis.Text.Trim(), out int siparisID))
                {
                    lblMesaj.Text = "Geçerli bir Sipariş ID girin!";
                    return;
                }

                if (!decimal.TryParse(txtTutar.Text.Trim(), out decimal tutar))
                {
                    lblMesaj.Text = "Geçerli bir tutar girin!";
                    return;
                }

                if (!DateTime.TryParse(txtTarih.Text.Trim(), out DateTime tarih))
                {
                    lblMesaj.Text = "Geçerli bir tarih girin!";
                    return;
                }

                string odemeYontemi = ddlOdemeTipi.SelectedValue;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // SiparisID geçerli mi kontrol et
                    SqlCommand kontrolCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Siparis WHERE SiparisID=@SiparisID", con);
                    kontrolCmd.Parameters.AddWithValue("@SiparisID", siparisID);
                    int varMi = (int)kontrolCmd.ExecuteScalar();
                    if (varMi == 0)
                    {
                        lblMesaj.Text = "Geçersiz SiparisID! Önce sipariş tablosunda kayıt olmalı.";
                        return;
                    }

                    // Ödeme ekle
                    SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO Odeme (SiparisID, OdemeTarihi, Tutar, OdemeYontemi)
                          VALUES (@SiparisID, @OdemeTarihi, @Tutar, @OdemeYontemi)", con);
                    cmd.Parameters.AddWithValue("@SiparisID", siparisID);
                    cmd.Parameters.AddWithValue("@OdemeTarihi", tarih);
                    cmd.Parameters.AddWithValue("@Tutar", tutar);
                    cmd.Parameters.AddWithValue("@OdemeYontemi", odemeYontemi);
                    cmd.ExecuteNonQuery();
                }

                lblMesaj.ForeColor = System.Drawing.Color.Green;
                lblMesaj.Text = "Ödeme başarıyla eklendi!";

                // Alanları temizle
                txtSiparis.Text = "";
                txtTutar.Text = "";
                txtTarih.Text = "";
                ddlOdemeTipi.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}

