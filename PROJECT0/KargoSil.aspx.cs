using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class KargoSil : Page
    {
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                KargoListele();
            }
        }

        private void KargoListele()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT KargoID, FirmaAdi FROM Kargo";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlKargo.DataSource = dt;
                ddlKargo.DataTextField = "FirmaAdi";
                ddlKargo.DataValueField = "KargoID";
                ddlKargo.DataBind();

                ddlKargo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Seçiniz", "0"));
            }
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            int kargoID = int.Parse(ddlKargo.SelectedValue);
            if (kargoID == 0)
            {
                lblMesaj.Text = "Lütfen bir kargo seçin!";
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "DELETE FROM Kargo WHERE KargoID=@KargoID";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@KargoID", kargoID);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            lblMesaj.ForeColor = System.Drawing.Color.Green;
            lblMesaj.Text = "Kargo kaydı başarıyla silindi!";

            // Listeyi güncelle
            KargoListele();
        }
    }
}