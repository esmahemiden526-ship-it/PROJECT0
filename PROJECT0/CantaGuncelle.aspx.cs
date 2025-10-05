using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class CantaGuncelle : Page
    {
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DoldurKategori();
                if (Request.QueryString["id"] != null)
                {
                    int cantaID = Convert.ToInt32(Request.QueryString["id"]);
                    CantaBilgiGetir(cantaID);
                }
            }
        }

        private void DoldurKategori()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = "SELECT KategoriID, KategoriAdi FROM Kategori";
                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlKategori.DataSource = dt;
                    ddlKategori.DataTextField = "KategoriAdi";
                    ddlKategori.DataValueField = "KategoriID";
                    ddlKategori.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Kategori Hata: " + ex.Message;
            }
        }

        private void CantaBilgiGetir(int cantaID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = "SELECT * FROM Canta WHERE CantaID=@CantaID";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@CantaID", cantaID);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtCantaID.Text = dr["CantaID"].ToString();
                        txtMarka.Text = dr["Marka"].ToString();
                        txtModel.Text = dr["Model"].ToString();
                        ddlKategori.SelectedValue = dr["KategoriID"].ToString();
                        txtFiyat.Text = dr["Fiyat"].ToString();
                        txtStokAdet.Text = dr["StokAdet"].ToString();
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }

        protected void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                int cantaID = Convert.ToInt32(txtCantaID.Text);
                int kategoriID = Convert.ToInt32(ddlKategori.SelectedValue);
                string marka = txtMarka.Text;
                string model = txtModel.Text;
                decimal fiyat = Convert.ToDecimal(txtFiyat.Text);
                int stok = Convert.ToInt32(txtStokAdet.Text);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string sql = @"UPDATE Canta SET 
                                   KategoriID=@KategoriID, Marka=@Marka, Model=@Model, Fiyat=@Fiyat, StokAdet=@StokAdet
                                   WHERE CantaID=@CantaID";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@CantaID", cantaID);
                    cmd.Parameters.AddWithValue("@KategoriID", kategoriID);
                    cmd.Parameters.AddWithValue("@Marka", marka);
                    cmd.Parameters.AddWithValue("@Model", model);
                    cmd.Parameters.AddWithValue("@Fiyat", fiyat);
                    cmd.Parameters.AddWithValue("@StokAdet", stok);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    lblMesaj.ForeColor = System.Drawing.Color.Green;
                    lblMesaj.Text = "Çanta başarıyla güncellendi!";
                }
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}
