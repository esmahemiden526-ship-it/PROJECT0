using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace PROJECT0
{
    public partial class OdemeGuncelle : System.Web.UI.Page
    {
        string connStr = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DoldurOdemeDropdown();
            }
        }

        private void DoldurOdemeDropdown()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = "SELECT OdemeID, Tutar, OdemeTarihi, OdemeYontemi FROM Odeme";
                SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlOdeme.DataSource = dt;
                ddlOdeme.DataTextField = "OdemeID"; // İstersen müşteri/sipariş bilgisini ekleyebilirsin
                ddlOdeme.DataValueField = "OdemeID";
                ddlOdeme.DataBind();

                ddlOdeme.Items.Insert(0, new ListItem("Seçiniz", "0"));
            }
        }

        protected void ddlOdeme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlOdeme.SelectedValue != "0")
            {
                int odemeID = int.Parse(ddlOdeme.SelectedValue);
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string sql = "SELECT Tutar, OdemeTarihi, OdemeYontemi FROM Odeme WHERE OdemeID=@OdemeID";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@OdemeID", odemeID);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtTutar.Text = dr["Tutar"].ToString();
                        txtTarih.Text = Convert.ToDateTime(dr["OdemeTarihi"]).ToString("yyyy-MM-dd");
                        ddlOdemeTipi.SelectedValue = dr["OdemeYontemi"].ToString();
                    }
                    con.Close();
                }
            }
            else
            {
                txtTutar.Text = "";
                txtTarih.Text = "";
                ddlOdemeTipi.SelectedIndex = 0;
            }
        }

        protected void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (ddlOdeme.SelectedValue == "0")
            {
                lblMesaj.Text = "Lütfen bir ödeme seçin.";
                lblMesaj.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                int odemeID = int.Parse(ddlOdeme.SelectedValue);
                decimal tutar = decimal.Parse(txtTutar.Text);
                DateTime tarih = DateTime.Parse(txtTarih.Text);
                string yontem = ddlOdemeTipi.SelectedValue;

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string sql = "UPDATE Odeme SET Tutar=@Tutar, OdemeTarihi=@Tarih, OdemeYontemi=@Yontem WHERE OdemeID=@OdemeID";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@Tutar", tutar);
                    cmd.Parameters.AddWithValue("@Tarih", tarih);
                    cmd.Parameters.AddWithValue("@Yontem", yontem);
                    cmd.Parameters.AddWithValue("@OdemeID", odemeID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                lblMesaj.Text = "Ödeme başarıyla güncellendi.";
                lblMesaj.ForeColor = System.Drawing.Color.Green;

                DoldurOdemeDropdown(); // Dropdown’ı güncelle
                ddlOdeme.SelectedValue = odemeID.ToString();
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
                lblMesaj.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}