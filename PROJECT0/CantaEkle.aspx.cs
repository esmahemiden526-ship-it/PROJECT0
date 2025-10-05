using System;
using System.Data;
using System.Data.SqlClient;

namespace PROJECT0
{
    public partial class CantaEkle : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                KategoriListele();
            }
        }

        private void KategoriListele()
        {
            try
            {
                string sql = "SELECT KategoriID, KategoriAdi FROM Kategori ORDER BY KategoriAdi";
                SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlKategori.DataSource = dt;
                ddlKategori.DataTextField = "KategoriAdi";
                ddlKategori.DataValueField = "KategoriID";
                ddlKategori.DataBind();

                ddlKategori.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Kategori Seçiniz", "0"));
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }

        protected void btnEkle_Click(object sender, EventArgs e)
        {
            if (ddlKategori.SelectedValue == "0" ||
                string.IsNullOrWhiteSpace(txtMarka.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtFiyat.Text) ||
                string.IsNullOrWhiteSpace(txtStokAdet.Text))
            {
                lblMesaj.Text = "Lütfen tüm alanları doldurun.";
                return;
            }

            try
            {
                decimal fiyat = decimal.Parse(txtFiyat.Text);
                int stok = int.Parse(txtStokAdet.Text);

                string sql = "INSERT INTO Canta (KategoriID, Marka, Model, Fiyat, StokAdet) " +
                             "VALUES (@KategoriID, @Marka, @Model, @Fiyat, @StokAdet)";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@KategoriID", ddlKategori.SelectedValue);
                cmd.Parameters.AddWithValue("@Marka", txtMarka.Text);
                cmd.Parameters.AddWithValue("@Model", txtModel.Text);
                cmd.Parameters.AddWithValue("@Fiyat", fiyat);
                cmd.Parameters.AddWithValue("@StokAdet", stok);

                con.Open();
                cmd.ExecuteNonQuery();

                lblMesaj.ForeColor = System.Drawing.Color.Green;
                lblMesaj.Text = "Çanta başarıyla eklendi.";

                txtMarka.Text = "";
                txtModel.Text = "";
                txtFiyat.Text = "";
                txtStokAdet.Text = "";
                ddlKategori.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                lblMesaj.ForeColor = System.Drawing.Color.Red;
                lblMesaj.Text = "Hata: " + ex.Message;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
    }
}