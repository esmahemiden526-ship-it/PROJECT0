using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Configuration;

namespace PROJECT0
{
    public partial class Login : Page
    {
        // Connection string artık Web.config’ten okunuyor
        string connectionString = ConfigurationManager.ConnectionStrings["LocalDB"].ConnectionString;

        protected void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT COUNT(*) FROM Kullanici WHERE KullaniciAdi=@kadi AND Sifre=@sifre";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                try
                {
                    conn.Open();
                    object obj = cmd.ExecuteScalar();
                    int result = (obj != null) ? Convert.ToInt32(obj) : 0;

                    if (result > 0)
                    {
                        // Giriş başarılı
                        Session["KullaniciAdi"] = kullaniciAdi;
                        Response.Redirect("Anasayfa.aspx");
                    }
                    else
                    {
                        lblError.Text = "Kullanıcı adı veya şifre hatalı!";
                    }
                }
                catch (Exception ex)
                {
                    lblError.Text = "Hata oluştu: " + ex.Message;
                }
            }
        }
    }
}

