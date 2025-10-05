using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class AdresGuncelle : Page
    {
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnGetir_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = "";
            if (!int.TryParse(txtAdresID.Text, out int adresID))
            {
                lblMesaj.Text = "Geçerli bir Adres ID giriniz!";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = "SELECT MusteriID, AdresBasligi, Il, Ilce, AcikAdres FROM Adres WHERE AdresID=@AdresID";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@AdresID", adresID);
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            txtMusteriID.Text = dr["MusteriID"].ToString();
                            txtAdresBasligi.Text = dr["AdresBasligi"].ToString();
                            txtIl.Text = dr["Il"].ToString();
                            txtIlce.Text = dr["Ilce"].ToString();
                            txtAcikAdres.Text = dr["AcikAdres"].ToString();
                            lblMesaj.ForeColor = System.Drawing.Color.Green;
                            lblMesaj.Text = "Adres bulundu, düzenleyebilirsiniz.";
                        }
                        else
                        {
                            lblMesaj.Text = "Adres bulunamadı!";
                        }
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }

        protected void btnGuncelle_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = "";
            if (!int.TryParse(txtAdresID.Text, out int adresID))
            {
                lblMesaj.Text = "Geçerli bir Adres ID giriniz!";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = @"UPDATE Adres SET 
                                   MusteriID=@MusteriID, 
                                   AdresBasligi=@AdresBasligi, 
                                   Il=@Il, 
                                   Ilce=@Ilce, 
                                   AcikAdres=@AcikAdres 
                                   WHERE AdresID=@AdresID";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@MusteriID", txtMusteriID.Text);
                        cmd.Parameters.AddWithValue("@AdresBasligi", txtAdresBasligi.Text);
                        cmd.Parameters.AddWithValue("@Il", txtIl.Text);
                        cmd.Parameters.AddWithValue("@Ilce", txtIlce.Text);
                        cmd.Parameters.AddWithValue("@AcikAdres", txtAcikAdres.Text);
                        cmd.Parameters.AddWithValue("@AdresID", adresID);

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();
                        con.Close();

                        if (rows > 0)
                        {
                            lblMesaj.ForeColor = System.Drawing.Color.Green;
                            lblMesaj.Text = "Adres başarıyla güncellendi!";
                        }
                        else
                        {
                            lblMesaj.Text = "Adres güncellenemedi!";
                        }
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