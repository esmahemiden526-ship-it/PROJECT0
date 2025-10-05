using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class KargoEkle : Page
    {
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnEkle_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = "";

            if (string.IsNullOrWhiteSpace(txtSiparisID.Text) ||
                string.IsNullOrWhiteSpace(txtFirmaAdi.Text))
            {
                lblMesaj.Text = "Lütfen Sipariş ID ve Firma Adı alanlarını doldurun!";
                return;
            }

            try
            {
                int siparisID = Convert.ToInt32(txtSiparisID.Text);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = @"INSERT INTO Kargo (SiparisID, FirmaAdi, TakipNo, GonderimTarihi, TahminiTeslimTarihi, Durum)
                                   VALUES (@SiparisID, @FirmaAdi, @TakipNo, @GonderimTarihi, @TahminiTeslimTarihi, @Durum)";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@SiparisID", siparisID);
                    cmd.Parameters.AddWithValue("@FirmaAdi", txtFirmaAdi.Text);
                    cmd.Parameters.AddWithValue("@TakipNo", txtTakipNo.Text);
                    cmd.Parameters.AddWithValue("@GonderimTarihi", string.IsNullOrWhiteSpace(txtGonderimTarihi.Text) ? (object)DBNull.Value : txtGonderimTarihi.Text);
                    cmd.Parameters.AddWithValue("@TahminiTeslimTarihi", string.IsNullOrWhiteSpace(txtTahminiTeslimTarihi.Text) ? (object)DBNull.Value : txtTahminiTeslimTarihi.Text);
                    cmd.Parameters.AddWithValue("@Durum", txtDurum.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    lblMesaj.ForeColor = System.Drawing.Color.Green;
                    lblMesaj.Text = "Kargo başarıyla eklendi!";

                    // Alanları temizle
                    txtSiparisID.Text = "";
                    txtFirmaAdi.Text = "";
                    txtTakipNo.Text = "";
                    txtGonderimTarihi.Text = "";
                    txtTahminiTeslimTarihi.Text = "";
                    txtDurum.Text = "";
                }
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}