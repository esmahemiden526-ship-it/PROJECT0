using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class SiparisDetayGuncelle : Page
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

        protected void ddlSiparisDetay_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSiparisDetay.SelectedValue == "0")
            {
                txtSiparisID.Text = "";
                txtCantaID.Text = "";
                txtAdet.Text = "";
                txtBirimFiyat.Text = "";
                return;
            }

            int detayID = int.Parse(ddlSiparisDetay.SelectedValue);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT SiparisID, CantaID, Adet, BirimFiyat FROM SiparisDetay WHERE SiparisDetayID=@ID";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@ID", detayID);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtSiparisID.Text = dr["SiparisID"].ToString();
                    txtCantaID.Text = dr["CantaID"].ToString();
                    txtAdet.Text = dr["Adet"].ToString();
                    txtBirimFiyat.Text = dr["BirimFiyat"].ToString();
                }
                con.Close();
            }
        }

        protected void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (ddlSiparisDetay.SelectedValue == "0" ||
                string.IsNullOrWhiteSpace(txtSiparisID.Text) ||
                string.IsNullOrWhiteSpace(txtCantaID.Text) ||
                string.IsNullOrWhiteSpace(txtAdet.Text) ||
                string.IsNullOrWhiteSpace(txtBirimFiyat.Text))
            {
                lblMesaj.Text = "Lütfen tüm alanları doldurun!";
                return;
            }

            try
            {
                int detayID = int.Parse(ddlSiparisDetay.SelectedValue);
                int siparisID = int.Parse(txtSiparisID.Text);
                int cantaID = int.Parse(txtCantaID.Text);
                int adet = int.Parse(txtAdet.Text);
                decimal birimFiyat = decimal.Parse(txtBirimFiyat.Text);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = @"UPDATE SiparisDetay 
                                   SET SiparisID=@SiparisID, CantaID=@CantaID, Adet=@Adet, BirimFiyat=@BirimFiyat 
                                   WHERE SiparisDetayID=@ID";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@ID", detayID);
                    cmd.Parameters.AddWithValue("@SiparisID", siparisID);
                    cmd.Parameters.AddWithValue("@CantaID", cantaID);
                    cmd.Parameters.AddWithValue("@Adet", adet);
                    cmd.Parameters.AddWithValue("@BirimFiyat", birimFiyat);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                lblMesaj.ForeColor = System.Drawing.Color.Green;
                lblMesaj.Text = "Sipariş detayı başarıyla güncellendi!";
            }
            catch (Exception ex)
            {
                lblMesaj.ForeColor = System.Drawing.Color.Red;
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}