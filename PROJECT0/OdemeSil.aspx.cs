using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class OdemeSil : Page
    {
        string connStr = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                OdemeGetir();
            }
        }

        private void OdemeGetir()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT OdemeID, CONCAT('ID:', OdemeID, ' - Tutar:', Tutar, ' - Tarih:', OdemeTarihi) AS OdemeBilgi FROM Odeme";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlOdeme.DataSource = dt;
                ddlOdeme.DataTextField = "OdemeBilgi";  // Kullanıcıya görünen
                ddlOdeme.DataValueField = "OdemeID";     // Silinecek ID
                ddlOdeme.DataBind();

                ddlOdeme.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seçiniz --", "0"));
            }
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            int odemeID = int.Parse(ddlOdeme.SelectedValue);

            if (odemeID == 0)
            {
                lblMesaj.Text = "Lütfen silinecek bir ödeme seçin.";
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "DELETE FROM Odeme WHERE OdemeID = @OdemeID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OdemeID", odemeID);

                try
                {
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        lblMesaj.ForeColor = System.Drawing.Color.Green;
                        lblMesaj.Text = "Ödeme başarıyla silindi.";
                        OdemeGetir(); // Listeyi yenile
                    }
                    else
                    {
                        lblMesaj.Text = "Silinecek ödeme bulunamadı.";
                    }
                }
                catch (Exception ex)
                {
                    lblMesaj.Text = "Hata: " + ex.Message;
                }
            }
        }
    }
}



