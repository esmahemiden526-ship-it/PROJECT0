using System;
using System.Data;
using System.Data.SqlClient;

namespace PROJECT0
{
    public partial class MusteriListe : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MusteriListele();
            }
        }

        private void MusteriListele()
        {
            try
            {
                string sql = "SELECT MusteriID, Ad, Soyad, Telefon, Email, Adres FROM Musteri ORDER BY MusteriID DESC";
                SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvMusteri.DataSource = dt;
                gvMusteri.DataBind();
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}