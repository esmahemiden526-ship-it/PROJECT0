using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class MusteriSil : Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMusteriID.Text))
            {
                lblMesaj.Text = "Lütfen silinecek Müşteri ID'yi girin.";
                return;
            }

            if (!int.TryParse(txtMusteriID.Text, out int musteriID))
            {
                lblMesaj.Text = "Müşteri ID sadece sayılardan oluşmalıdır.";
                return;
            }

            SqlConnection con = new SqlConnection("Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;");
            try
            {
                con.Open();
                string sql = "DELETE FROM dbo.Musteri WHERE MusteriID=@MusteriID";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MusteriID", musteriID);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    string sqlAdres = "DELETE FROM Adres WHERE MusteriID=@MusteriID";
                    using (SqlCommand cmdAdres = new SqlCommand(sqlAdres, con))
                    {
                        cmdAdres.Parameters.AddWithValue("@MusteriID", musteriID);
                        cmdAdres.ExecuteNonQuery();
                    }
                    if (rowsAffected > 0)
                    {
                        lblMesaj.ForeColor = System.Drawing.Color.Green;
                        lblMesaj.Text = "Müşteri başarıyla silindi.";
                        txtMusteriID.Text = "";
                    }
                    else
                    {
                        lblMesaj.Text = "Belirtilen Müşteri ID bulunamadı.";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}