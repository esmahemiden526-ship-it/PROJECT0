using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Data.SqlClient;

namespace PROJECT0
{
    public partial class SiparisSil : System.Web.UI.Page
    {
        string connStr = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSiparisID.Text))
            {
                lblMesaj.Text = "Lütfen bir Sipariş ID girin.";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string sql = "DELETE FROM Siparis WHERE SiparisID = @SiparisID";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@SiparisID", int.Parse(txtSiparisID.Text));
                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMesaj.Text = "Sipariş başarıyla silindi.";
                            lblMesaj.ForeColor = System.Drawing.Color.Green;
                        }
                        else
                        {
                            lblMesaj.Text = "Belirtilen ID'ye ait sipariş bulunamadı.";
                            lblMesaj.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                }
                txtSiparisID.Text = "";
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
                lblMesaj.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}