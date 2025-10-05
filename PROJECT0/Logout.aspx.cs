using System;
using System.Web.UI;

namespace PROJECT0
{
    public partial class Logout : Page
    {
        protected void btnCikis_Click(object sender, EventArgs e)
        {
            // Oturum verilerini temizle
            Session.Clear();
            Session.Abandon();

            // Mesajı göster
            lblMesaj.Visible = true;
            lblMesaj.Text = "Başarıyla çıkış yaptınız.";
            lblMesaj.ForeColor = System.Drawing.Color.Green;

            // Giriş linkini aktif et
            lnkLogin.Visible = true;

            // Çıkış butonunu gizle
            btnCikis.Visible = false;
        }
    }
}

