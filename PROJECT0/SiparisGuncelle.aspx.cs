using System;
using System.Data;
using System.Data.SqlClient;

namespace PROJECT0
{
    public partial class SiparisGuncelle : System.Web.UI.Page
    {
        string connStr = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnAra_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSiparisID.Text, out int siparisID))
            {
                lblMesaj.Text = "Geçerli bir Sipariş ID giriniz.";
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT MusteriID, SiparisTarihi, ToplamTutar FROM Siparis WHERE SiparisID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = siparisID;

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtMusteriID.Text = dr["MusteriID"].ToString();
                    txtSiparisTarihi.Text = Convert.ToDateTime(dr["SiparisTarihi"]).ToString("yyyy-MM-dd");
                    txtToplamTutar.Text = dr["ToplamTutar"].ToString();
                    lblMesaj.Text = "";
                }
                else
                {
                    lblMesaj.Text = "Sipariş bulunamadı!";
                }
                conn.Close();
            }
        }

        protected void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSiparisID.Text, out int siparisID))
            {
                lblMesaj.Text = "Geçerli bir Sipariş ID giriniz.";
                return;
            }

            if (!int.TryParse(txtMusteriID.Text, out int musteriID) ||
                !decimal.TryParse(txtToplamTutar.Text, out decimal toplamTutar) ||
                !DateTime.TryParse(txtSiparisTarihi.Text, out DateTime siparisTarihi))
            {
                lblMesaj.Text = "Alanları doğru formatta doldurun.";
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE Siparis SET MusteriID=@musteriID, SiparisTarihi=@tarih, ToplamTutar=@tutar WHERE SiparisID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add("@musteriID", SqlDbType.Int).Value = musteriID;
                cmd.Parameters.Add("@tarih", SqlDbType.Date).Value = siparisTarihi;
                cmd.Parameters.Add("@tutar", SqlDbType.Decimal).Value = toplamTutar;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = siparisID;

                conn.Open();
                int sonuc = cmd.ExecuteNonQuery();
                conn.Close();

                if (sonuc > 0)
                    lblMesaj.Text = "Sipariş başarıyla güncellendi.";
                else
                    lblMesaj.Text = "Sipariş güncellenemedi!";
            }
        }
    }
}