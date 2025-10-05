<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="KargoGuncelle.aspx.cs" Inherits="PROJECT0.KargoGuncelle" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="UTF-8" />
    <title>Kargo Güncelle</title>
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

/* Form container */
.container {
    max-width: 500px; /* önceki formlarla uyumlu genişlik */
    margin: 50px auto; /* üstten biraz boşluk ve ortalanmış */
    background: #e0e0e0; /* açık gri ton */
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

input[type="text"], input[type="date"] {
    width: 100%;
    padding: 8px;
    margin-top: 5px;
    border-radius: 5px;
    border: 1px solid #b0b0b0; /* gri sınır */
    background-color: #f2f2f2;  /* açık gri input */
    color: #2c2c2c;             /* koyu gri yazı */
}

.btn {
    margin-top: 15px;
    background-color: #4d4d4d; /* koyu gri buton */
    border: none;
    color: white;
    padding: 10px 15px;
    font-weight: bold;
    cursor: pointer;
    border-radius: 6px;
    transition: background-color 0.3s ease;
}

.btn:hover {
    background-color: #696969; /* hover gri ton */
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
                <h2>Kargo Bilgilerini Güncelle</h2>
                <asp:Label ID="lblMesaj" runat="server" ForeColor="Red"></asp:Label>

                <label for="ddlKargo">Kargo Seç:</label>
                <asp:DropDownList ID="ddlKargo" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlKargo_SelectedIndexChanged"></asp:DropDownList>

                <label for="txtFirmaAdi">Firma Adı:</label>
                <asp:TextBox ID="txtFirmaAdi" runat="server"></asp:TextBox>

                <label for="txtTakipNo">Takip No:</label>
                <asp:TextBox ID="txtTakipNo" runat="server"></asp:TextBox>

                <label for="txtGonderimTarihi">Gönderim Tarihi:</label>
                <asp:TextBox ID="txtGonderimTarihi" runat="server" TextMode="Date"></asp:TextBox>

                <label for="txtTahminiTeslim">Tahmini Teslim Tarihi:</label>
                <asp:TextBox ID="txtTahminiTeslim" runat="server" TextMode="Date"></asp:TextBox>

                <label for="txtDurum">Durum:</label>
                <asp:TextBox ID="txtDurum" runat="server"></asp:TextBox>

                <asp:Button ID="btnGuncelle" runat="server" Text="Güncelle" CssClass="btn" OnClick="btnGuncelle_Click" />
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
