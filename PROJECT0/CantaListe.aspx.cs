using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class CantaListe : Page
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
                    string sql = "SELECT CantaID, Marka, Model, KategoriID, Fiyat, StokAdet FROM Canta";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvCanta.DataSource = dt;
                        gvCanta.DataBind();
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

