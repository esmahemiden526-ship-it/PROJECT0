using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PROJECT0
{
    public partial class SiparisDetayListe : Page
    {
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SiparisDetayListele();
            }
        }

        private void SiparisDetayListele()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT SiparisDetayID, SiparisID, CantaID, Adet, BirimFiyat FROM SiparisDetay";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvSiparisDetay.DataSource = dt;
                gvSiparisDetay.DataBind();
            }
        }

        protected void gvSiparisDetay_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Sil")
            {
                int detayID = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = "DELETE FROM SiparisDetay WHERE SiparisDetayID=@SiparisDetayID";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@SiparisDetayID", detayID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                SiparisDetayListele(); // Listeyi yenile
            }
        }
    }
}
