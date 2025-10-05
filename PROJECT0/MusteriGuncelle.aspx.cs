using System;
using System.Data.SqlClient;

namespace PROJECT0
{
    public partial class MusteriGuncelle : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    int musteriID = Convert.ToInt32(Request.QueryString["id"]);
                    txtMusteriID.Text = musteriID.ToString();
                    MusteriGetir(musteriID);
                }
            }
        }

        private void MusteriGetir(int musteriID)
        {
            try
            {
                string sql = "SELECT Ad, Soyad, Telefon, Email, Adres FROM Musteri WHERE MusteriID=@MusteriID";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@MusteriID", musteriID);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtAd.Text = dr["Ad"].ToString();
                    txtSoyad.Text = dr["Soyad"].ToString();
                    txtTelefon.Text = dr["Telefon"].ToString();
                    txtEmail.Text = dr["Email"].ToString();
                    txtAdres.Text = dr["Adres"].ToString();
                }
                con.Close();
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }

        protected void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "UPDATE Musteri SET Ad=@Ad, Soyad=@Soyad, Telefon=@Telefon, Email=@Email, Adres=@Adres WHERE MusteriID=@MusteriID";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Adres", txtAdres.Text);
                cmd.Parameters.AddWithValue("@MusteriID", Convert.ToInt32(txtMusteriID.Text));

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                lblMesaj.ForeColor = System.Drawing.Color.Green;
                lblMesaj.Text = "Müşteri başarıyla güncellendi.";
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}