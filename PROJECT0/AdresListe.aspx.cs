using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class AdresListe : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                AdresleriGetir();
            }
        }

        private void AdresleriGetir()
        {
            string connectionString = @"Server=DESKTOP-5O9QQUI\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT AdresID, MusteriID, AdresBasligi, Il, Ilce, AcikAdres FROM Adres";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvAdresler.DataSource = dt;
                    gvAdresler.DataBind();
                }
                catch (Exception ex)
                {
                    Response.Write("Hata: " + ex.Message);
                }
            }
        }
    }
}