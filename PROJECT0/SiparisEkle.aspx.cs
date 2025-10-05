using System;
using System.Data;
using System.Data.SqlClient;

namespace PROJECT0
{
    public partial class SiparisEkle : System.Web.UI.Page
    {
        // Tek bağlantı değişkeni
        string connStr = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMusteriID.Text) ||
               string.IsNullOrWhiteSpace(txtSiparisTarihi.Text) ||
               string.IsNullOrWhiteSpace(txtToplamTutar.Text))
            {
                lblMesaj.Text = "Lütfen tüm alanları doldurun.";
                lblMesaj.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                // Using ile otomatik bağlantı kapanışı
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string sql = "INSERT INTO Siparis (MusteriID, SiparisTarihi, ToplamTutar) VALUES (@MusteriID, @SiparisTarihi, @ToplamTutar)";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@MusteriID", txtMusteriID.Text);
                        cmd.Parameters.AddWithValue("@SiparisTarihi", DateTime.Parse(txtSiparisTarihi.Text));
                        cmd.Parameters.AddWithValue("@ToplamTutar", decimal.Parse(txtToplamTutar.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();

                        lblMesaj.Text = "Sipariş başarıyla eklendi.";
                        lblMesaj.ForeColor = System.Drawing.Color.Green;

                        // Formu temizle
                        txtMusteriID.Text = "";
                        txtSiparisTarihi.Text = "";
                        txtToplamTutar.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
                lblMesaj.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}