using System;
using System.Data;
using System.Data.SqlClient;

namespace PROJECT0
{
    public partial class SiparisListe : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SiparisListele();
            }
        }

        private void SiparisListele()
        {
            try
            {
                string sql = "SELECT SiparisID, MusteriID, SiparisTarihi ,ToplamTutar FROM Siparis ORDER BY SiparisID DESC";

                SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvSiparis.DataSource = dt;
                gvSiparis.DataBind();
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}