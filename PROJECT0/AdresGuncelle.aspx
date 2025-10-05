<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdresGuncelle.aspx.cs" Inherits="PROJECT0.AdresGuncelle" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="UTF-8" />
    <title>Adres Güncelle</title>
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@600&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <style>
        /* CSS aynı, AdresEkle ile birebir */
             body {
     margin: 0;
     font-family: 'Poppins', sans-serif;
     font-weight: bold;
     background-color: #f7f6f3;
     color: #3e2723;
 }

 .header {
     background-color: #808080;
     color: white;
     text-align: center;
     padding: 20px;
     font-size: 26px;
     font-weight: bold;
 }

 /* Sidebar */
 .sidebar {
     position: fixed;
     top: 0;
     left: 0;
     width: 200px;
     height: 100vh;
     background: linear-gradient(to bottom, #808080, #808080);
     padding-top: 60px;
     overflow-y: auto; /* kaydırılabilir */
 }

 .sidebar ul {
     list-style: none;
     padding: 0;
     font-weight: bold;
 }

 .sidebar ul li {
     padding: 15px;
     text-align: center;
 }

 .sidebar ul li a {
     color: white;
     text-decoration: none;
     font-size: 16px;
     display: block;
     transition: 0.3s;
 }

 .sidebar ul li a:hover {
     background-color: rgba(255, 255, 255, 0.2);
     border-radius: 8px;
 }

 .submenu {
     display: none;
     list-style: none;
     padding-left: 15px;
 }

 /* Content alanı */
 .content {
     margin-left: 220px;
     padding: 30px;
 }
   .container {
    max-width: 500px;
    margin: auto;
    background: #d0d0d0; /* gri arka plan */
    padding: 20px;
    border-radius: 10px;
    box-shadow: 0 2px 5px rgba(0,0,0,0.2);
}

label {
    display: block;
    margin-top: 10px;
    font-weight: 600;
    color: #2c2c2c; /* koyu gri yazı */
}

input[type="text"], textarea {
    width: 100%;
    padding: 8px;
    margin-top: 5px;
    border-radius: 5px;
    border: 1px solid #999; /* gri sınır */
    background-color: #f2f2f2; /* açık gri input */
    color: #2c2c2c;
}

.btnEkle, .btnGuncelle, .btnGetir {
    margin-top: 15px;
    background-color: #4a4a4a; /* orta koyu gri buton */
    border: none;
    color: white;
    padding: 10px 15px;
    font-weight: bold;
    cursor: pointer;
    border-radius: 6px;
    transition: background-color 0.3s ease;
}

.btnEkle:hover, .btnGuncelle:hover, .btnGetir:hover {
    background-color: #6d6d6d; /* hover için daha açık gri */
}

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="header">ÇANTA SATIŞ YÖNETİM PANELİ</div>
        <div class="sidebar">
  <ul>
    <li><a href="Anasayfa.aspx">Anasayfa</a></li>

    <li>
      <a href="javascript:void(0);" class="submenu-toggle">
        <i class="fa-solid fa-users"></i> Müşteri
      </a>
      <ul class="submenu">
        <li><a href="MusteriEkle.aspx">Ekle</a></li>
        <li><a href="MusteriListe.aspx">Listele</a></li>
        <li><a href="MusteriGuncelle.aspx">Güncelle</a></li>
        <li><a href="MusteriSil.aspx">Sil</a></li>
      </ul>
    </li>

    <li>
      <a href="javascript:void(0);" class="submenu-toggle">
        <i class="fa-solid fa-location-dot"></i> Adres
      </a>
      <ul class="submenu">
        <li><a href="AdresEkle.aspx">Ekle</a></li>
        <li><a href="AdresListe.aspx">Listele</a></li>
        <li><a href="AdresGuncelle.aspx">Güncelle</a></li>
        <li><a href="AdresSil.aspx">Sil</a></li>
      </ul>
    </li>

    <li>
      <a href="javascript:void(0);" class="submenu-toggle">
        <i class="fa-solid fa-tags"></i> Kategori
      </a>
      <ul class="submenu">
        <li><a href="KategoriEkle.aspx">Ekle</a></li>
        <li><a href="KategoriListe.aspx">Listele</a></li>
        <li><a href="KategoriGuncelle.aspx">Güncelle</a></li>
        <li><a href="KategoriSil.aspx">Sil</a></li>
      </ul>
    </li>

    <li>
      <a href="javascript:void(0);" class="submenu-toggle">
        <i class="fa-solid fa-bag-shopping"></i> Çanta
      </a>
      <ul class="submenu">
        <li><a href="CantaEkle.aspx">Ekle</a></li>
        <li><a href="CantaListe.aspx">Listele</a></li>
        <li><a href="CantaGuncelle.aspx">Güncelle</a></li>
        <li><a href="CantaSil.aspx">Sil</a></li>
      </ul>
    </li>

    <li>
      <a href="javascript:void(0);" class="submenu-toggle">
        <i class="fa-solid fa-clipboard-list"></i> Sipariş
      </a>
      <ul class="submenu">
        <li><a href="SiparisEkle.aspx">Ekle</a></li>
        <li><a href="SiparisListe.aspx">Listele</a></li>
        <li><a href="SiparisGuncelle.aspx">Güncelle</a></li>
        <li><a href="SiparisSil.aspx">Sil</a></li>
      </ul>
    </li>

    <li>
      <a href="javascript:void(0);" class="submenu-toggle">
        <i class="fa-solid fa-list-check"></i> Sipariş Detayı
      </a>
      <ul class="submenu">
        <li><a href="SiparisDetayEkle.aspx">Ekle</a></li>
        <li><a href="SiparisDetayListe.aspx">Listele</a></li>
        <li><a href="SiparisDetayGuncelle.aspx">Güncelle</a></li>
        <li><a href="SiparisDetaySil.aspx">Sil</a></li>
      </ul>
    </li>

    <li>
      <a href="javascript:void(0);" class="submenu-toggle">
        <i class="fa-solid fa-truck"></i> Kargo
      </a>
      <ul class="submenu">
        <li><a href="KargoEkle.aspx">Ekle</a></li>
        <li><a href="KargoListe.aspx">Listele</a></li>
        <li><a href="KargoGuncelle.aspx">Güncelle</a></li>
        <li><a href="KargoSil.aspx">Sil</a></li>
      </ul>
    </li>

    <li>
      <a href="javascript:void(0);" class="submenu-toggle">
        <i class="fa-solid fa-credit-card"></i> Ödeme
      </a>
      <ul class="submenu">
        <li><a href="OdemeEkle.aspx">Ekle</a></li>
        <li><a href="OdemeListe.aspx">Listele</a></li>
        <li><a href="OdemeGuncelle.aspx">Güncelle</a></li>
        <li><a href="OdemeSil.aspx">Sil</a></li>
      </ul>
    </li>

    <li><a href="Logout.aspx"><i class="fa-solid fa-right-from-bracket"></i> Çıkış</a></li>
  </ul>
</div>

        <div class="content">
            <div class="container">
                <h2>Adres Güncelle</h2>

                <asp:Label ID="lblMesaj" runat="server" ForeColor="Red"></asp:Label>

                <label for="txtAdresID">Adres ID:</label>
                <asp:TextBox ID="txtAdresID" runat="server" MaxLength="10"></asp:TextBox>
                <asp:Button ID="btnGetir" runat="server" Text="Getir" CssClass="btnGetir" OnClick="btnGetir_Click" />

                <label for="txtMusteriID">Müşteri ID:</label>
                <asp:TextBox ID="txtMusteriID" runat="server" MaxLength="10"></asp:TextBox>

                <label for="txtAdresBasligi">Adres Başlığı:</label>
                <asp:TextBox ID="txtAdresBasligi" runat="server" MaxLength="100"></asp:TextBox>

                <label for="txtIl">İl:</label>
                <asp:TextBox ID="txtIl" runat="server" MaxLength="50"></asp:TextBox>

                <label for="txtIlce">İlçe:</label>
                <asp:TextBox ID="txtIlce" runat="server" MaxLength="50"></asp:TextBox>

                <label for="txtAcikAdres">Açık Adres:</label>
                <asp:TextBox ID="txtAcikAdres" runat="server" TextMode="MultiLine" Rows="3" MaxLength="250"></asp:TextBox>

                <asp:Button ID="btnGuncelle" runat="server" Text="Güncelle" CssClass="btnGuncelle" OnClick="btnGuncelle_Click" />
            </div>
        </div>
            <script>
                // Sayfa yüklendiğinde submenu toggle çalışsın
                document.addEventListener('DOMContentLoaded', () => {
                    document.querySelectorAll('.submenu-toggle').forEach(item => {
                        item.addEventListener('click', function () {
                            const submenu = this.nextElementSibling;
                            if (submenu.style.display === 'block') {
                                submenu.style.display = 'none';
                            } else {
                                submenu.style.display = 'block';
                            }
                        });
                    });
                });
            </script>
    </form>
</body>
</html>


