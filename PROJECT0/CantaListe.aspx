<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CantaListe.aspx.cs" Inherits="PROJECT0.CantaListe" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="UTF-8" />
    <title>Çanta Listele</title>
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@600&display=swap" rel="stylesheet" />
    <style>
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

/* GridView */
.gridview {
    width: 100%;
    border-collapse: collapse;
    margin-top: 15px;
}

.gridview th, .gridview td {
    border: 1px solid #b0b0b0; /* gri kenarlık */
    padding: 10px;
    text-align: left;
}

.gridview th {
    background-color: #4a4a4a; /* koyu gri başlık */
    color: white;
    font-weight: bold;
}

.gridview tr:nth-child(even) {
    background-color: #f5f5f5; /* çift satırlar açık gri */
}

.gridview tr:hover {
    background-color: #e0e0e0; /* hover efekti */
}

/* Mesaj alanı */
.message {
    margin-top: 15px;
    font-weight: bold;
    color: #2c2c2c; /* koyu gri */
    text-align: center;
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
            <asp:Label ID="lblMesaj" runat="server" CssClass="message"></asp:Label>
            <asp:GridView ID="gvCanta" runat="server" AutoGenerateColumns="False" CssClass="gridview">
                <Columns>
                    <asp:BoundField DataField="CantaID" HeaderText="ID" />
                    <asp:BoundField DataField="Marka" HeaderText="Marka" />
                    <asp:BoundField DataField="Model" HeaderText="Model" />
                    <asp:BoundField DataField="KategoriID" HeaderText="Kategori ID" />
                    <asp:BoundField DataField="Fiyat" HeaderText="Fiyat" DataFormatString="{0:C2}" />
                    <asp:BoundField DataField="StokAdet" HeaderText="Stok Adet" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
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
</body>
</html>