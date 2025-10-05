using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class SiparisDetaySil : Page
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
                string sql = "SELECT SiparisDetayID FROM SiparisDetay";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlSiparisDetay.DataSource = dt;
                ddlSiparisDetay.DataTextField = "SiparisDetayID";
                ddlSiparisDetay.DataValueField = "SiparisDetayID";
                ddlSiparisDetay.DataBind();
                ddlSiparisDetay.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Seçiniz", "0"));
            }
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            if (ddlSiparisDetay.SelectedValue == "0")
            {
                lblMesaj.Text = "Lütfen bir Sipariş Detay seçin!";
                return;
            }

            try
            {
                int detayID = int.Parse(ddlSiparisDetay.SelectedValue);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = "DELETE FROM SiparisDetay WHERE SiparisDetayID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@ID", detayID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                lblMesaj.ForeColor = System.Drawing.Color.Green;
                lblMesaj.Text = "Sipariş detayı başarıyla silindi!";

                // Dropdown'u güncelle
                SiparisDetayListele();
            }
            catch (Exception ex)
            {
                lblMesaj.ForeColor = System.Drawing.Color.Red;
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}