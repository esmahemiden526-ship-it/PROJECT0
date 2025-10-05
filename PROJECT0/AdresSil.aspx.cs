using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class AdresSil : Page
    {
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = "";
            if (!int.TryParse(txtAdresID.Text, out int adresID))
            {
                lblMesaj.Text = "Geçerli bir Adres ID giriniz!";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = "DELETE FROM Adres WHERE AdresID=@AdresID";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@AdresID", adresID);
                        con.Open();
                        int rows = cmd.ExecuteNonQuery();
                        con.Close();

                        if (rows > 0)
                        {
                            lblMesaj.ForeColor = System.Drawing.Color.Green;
                            lblMesaj.Text = "Adres başarıyla silindi!";
                        }
                        else
                        {
                            lblMesaj.Text = "Adres bulunamadı veya silinemedi!";
                        }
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