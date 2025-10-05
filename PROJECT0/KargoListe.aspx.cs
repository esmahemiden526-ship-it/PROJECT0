using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class KargoListe : Page
    {
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Listele();
            }
        }

        private void Listele()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = "SELECT KargoID, SiparisID, FirmaAdi, TakipNo, GonderimTarihi, TahminiTeslimTarihi, Durum FROM Kargo";
                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvKargo.DataSource = dt;
                    gvKargo.DataBind();
                }
            }
            catch (Exception ex)
            {
                // Hata mesajı göstermek için Label ekleyebilirsin
            }
        }
    }
}