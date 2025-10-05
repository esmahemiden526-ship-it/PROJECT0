<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="KategoriGuncelle.aspx.cs" Inherits="PROJECT0.KategoriGuncelle" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="UTF-8" />
    <title>Kategori Güncelle</title>
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@600&display=swap" rel="stylesheet">
    <style>
        body {
            margin: 0;
            font-family: 'Poppins', sans-serif;
            font-weight: bold;
            background-color: #f0f0f0;
            color: #2c2c2c;
        }

        .header {
            background-color: #808080;
            color: white;
            text-align: center;
            padding: 20px;
            font-size: 26px;
            font-weight: bold;
        }

        .sidebar {
            position: fixed;
            top: 0;
            left: 0;
            width: 200px;
            height: 100vh;
            background: linear-gradient(to bottom, #808080, #696969);
            padding-top: 60px;
            overflow-y: auto;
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

   .content {
    margin-left: 220px;
    padding: 30px;
    display: flex;
    justify-content: center;
    align-items: center;
    min-height: 100vh;
}

.container { 
    width: 100%; 
    max-width: 500px; 
    background: #d0d0d0; /* açık gri arka plan */
    padding: 30px; 
    border-radius: 10px; 
    box-shadow: 0 2px 5px rgba(0,0,0,0.2);  
    transform: translateY(-60px); /* yukarı kaydır */
}

label { 
    display: block; 
    margin-bottom: 8px; 
    font-weight: 600; 
    color: #2c2c2c; /* koyu gri yazı */
}

input[type="text"] { 
    width: 100%; 
    padding: 10px; 
    border: 1px solid #b0b0b0; /* gri sınır */
    border-radius: 6px; 
    margin-bottom: 15px; 
    background-color: #e6e6e6; /* açık gri input */
    color: #2c2c2c; /* koyu gri yazı */
}

.btn { 
    background-color: #4d4d4d; /* dark grey buton */
    color: white; 
    padding: 12px 20px; 
    border: none; 
    border-radius: 6px; 
    cursor: pointer; 
    font-weight: bold; 
    margin-top: 20px;  
    display: block;
    width: 30%;
    text-align: center;
    transition: background-color 0.3s ease, transform 0.2s ease;
}

.btn:hover { 
    background-color: #696969; /* hover grey */
    transform: scale(1.03); /* hafif büyüme efekti */
}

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
        <div class="header">Kategori Güncelle</div>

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
                <label for="ddlKategori">Güncellenecek Kategori:</label>
                <asp:DropDownList ID="ddlKategori" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlKategori_SelectedIndexChanged"></asp:DropDownList>

                <label for="txtKategoriAdi">Kategori Adı:</label>
                <asp:TextBox ID="txtKategoriAdi" runat="server"></asp:TextBox>

                <asp:Button ID="btnGuncelle" runat="server" Text="Kategori Güncelle" CssClass="btn" OnClick="btnGuncelle_Click" />
                <asp:Label ID="lblMesaj" runat="server" CssClass="message"></asp:Label>
            </div>
        </div>

        <script>
            document.addEventListener('DOMContentLoaded', () => {
                document.querySelectorAll('.submenu-toggle').forEach(item => {
                    item.addEventListener('click', function () {
                        const submenu = this.nextElementSibling;
                        submenu.style.display = (submenu.style.display === 'block') ? 'none' : 'block';
                    });
                });
            });
        </script>
    </form>
</body>
</html>
