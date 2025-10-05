using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class CantaSil : Page
    {
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = "";

            if (string.IsNullOrWhiteSpace(txtCantaID.Text))
            {
                lblMesaj.Text = "Lütfen silinecek Çanta ID'yi girin!";
                return;
            }

            try
            {
                int cantaID = Convert.ToInt32(txtCantaID.Text);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = "DELETE FROM Canta WHERE CantaID=@CantaID";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@CantaID", cantaID);

                    con.Open();
                    int satir = cmd.ExecuteNonQuery();
                    con.Close();

                    if (satir > 0)
                    {
                        lblMesaj.ForeColor = System.Drawing.Color.Green;
                        lblMesaj.Text = "Çanta başarıyla silindi!";
                    }
                    else
                    {
                        lblMesaj.Text = "Bu ID ile çanta bulunamadı!";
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