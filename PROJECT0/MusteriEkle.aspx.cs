using System;
using System.Data;
using System.Data.SqlClient;

namespace PROJECT0
{
    public partial class MusteriEkle : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtAdres.Text))
            {
                lblMesaj.Text = "Lütfen tüm alanları doldurun.";
                return;
            }

            try
            {
                string sql = "INSERT INTO Musteri (Ad, Soyad, Telefon, Email, Adres) VALUES (@Ad,@Soyad,@Telefon,@Email,@Adres)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Adres", txtAdres.Text);

                con.Open();
                cmd.ExecuteNonQuery();

                lblMesaj.ForeColor = System.Drawing.ColorTranslator.FromHtml("green"); // artık hata vermez
                lblMesaj.Text = "Müşteri başarıyla eklendi.";

                txtAd.Text = "";
                txtSoyad.Text = "";
                txtTelefon.Text = "";
                txtEmail.Text = "";
                txtAdres.Text = "";
            }
            catch (Exception ex)
            {
                lblMesaj.ForeColor = System.Drawing.ColorTranslator.FromHtml("red");
                lblMesaj.Text = "Hata: " + ex.Message;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
    }
}