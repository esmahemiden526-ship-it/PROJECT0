using System;
using System.Data;
using System.Data.SqlClient;

namespace PROJECT0
{
    public partial class KategoriSil : System.Web.UI.Page
    {
        // Bağlantı cümlesi (senin makinen)
        private readonly string connStr =
            "Server=DESKTOP-5O9QQUI\\SQLEXPRESS01;Database=storecanta;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Bu sayfada ilk yüklemede yapılacak özel bir şey yok.
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            lblMesaj.Text = "";

            // 1) ID doğrulama
            if (!int.TryParse(txtKategoriID.Text, out int id) || id <= 0)
            {
                lblMesaj.Text = "Geçerli bir Kategori ID girin.";
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // 2) Kategori var mı kontrolü
                    using (SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(1) FROM Kategori WHERE KategoriID=@id", conn))
                    {
                        checkCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        int exists = (int)checkCmd.ExecuteScalar();
                        if (exists == 0)
                        {
                            lblMesaj.Text = "Bu ID ile kategori bulunamadı.";
                            return;
                        }
                    }

                    // 3) Silme işlemi
                    using (SqlCommand delCmd = new SqlCommand(
                        "DELETE FROM Kategori WHERE KategoriID=@id", conn))
                    {
                        delCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        int affected = delCmd.ExecuteNonQuery();

                        if (affected > 0)
                        {
                            lblMesaj.ForeColor = System.Drawing.Color.Green;
                            lblMesaj.Text = "Kategori başarıyla silindi.";
                            txtKategoriID.Text = string.Empty;
                        }
                        else
                        {
                            lblMesaj.Text = "Kategori silinemedi.";
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // 547 = Foreign Key kısıtı ihlali (kategoriyi kullanan ürün vs. varsa)
                if (ex.Number == 547)
                {
                    lblMesaj.Text = "Bu kategoriye bağlı kayıtlar olduğu için silinemez. " +
                                    "Önce bağlı kayıtları (ör. Çanta) güncelleyin veya kaldırın.";
                }
                else
                {
                    lblMesaj.Text = "SQL Hatası: " + ex.Message;
                }
            }
            catch (Exception ex)
            {
                lblMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}