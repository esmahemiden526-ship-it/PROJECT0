using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PROJECT0
{
    public partial class KategoriGuncelle : Page
    {
        string connectionString = "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                KategoriListele();
            }
        }

        // Dropdown listeyi doldur
        private void KategoriListele()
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

                ddlKategori.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Seçiniz", "0"));
            }
        }

        // Dropdown seçildiğinde textboxa mevcut adı getir
        protected void ddlKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            int kategoriID = int.Parse(ddlKategori.SelectedValue);
            if (kategoriID == 0) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "SELECT KategoriAdi FROM Kategori WHERE KategoriID=@KategoriID";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@KategoriID", kategoriID);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtKategoriAdi.Text = dr["KategoriAdi"].ToString();
                }
                con.Close();
            }
        }

        // Güncelleme işlemi
        protected void btnGuncelle_Click(object sender, EventArgs e)
        {
            int kategoriID = int.Parse(ddlKategori.SelectedValue);
            if (kategoriID == 0)
            {
                lblMesaj.Text = "Lütfen bir kategori seçin!";
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "UPDATE Kategori SET KategoriAdi=@KategoriAdi WHERE KategoriID=@KategoriID";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@KategoriAdi", txtKategoriAdi.Text.Trim());
                cmd.Parameters.AddWithValue("@KategoriID", kategoriID);

                con.Open();
                int rows = cmd.ExecuteNonQuery();
                con.Close();

                if (rows > 0)
                {
                    lblMesaj.ForeColor = System.Drawing.Color.Green;
                    lblMesaj.Text = "Kategori başarıyla güncellendi!";
                    KategoriListele(); // Dropdown listeyi yenile
                }
                else
                {
                    lblMesaj.ForeColor = System.Drawing.Color.Red;
                    lblMesaj.Text = "Güncelleme sırasında bir hata oluştu!";
                }
            }
        }
    }
}

