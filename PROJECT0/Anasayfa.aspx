<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Anasayfa.aspx.cs" Inherits="PROJECT0.Anasayfa" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="UTF-8">
    <title>Çanta Satış Yönetim Paneli</title>

    <!-- Google Fonts (Yeni Yazı Tipi) -->
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@600&display=swap" rel="stylesheet">

    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">

    <!-- Chart.js -->
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

    <style>

    body {
        margin: 0;
        font-family: Arial, Helvetica, sans-serif; /* eski yazı tipi */
        font-weight: bold;
        background-color: #f2f2f2; /* açık gri */
    }

    .submenu {
        display: none;
        list-style: none;
        padding-left: 15px;
    }

    /* Header */
    .header {
        background-color: #696969; /* koyu gri */
        color: white;
        text-align: center;
        padding: 20px;
        font-size: 26px;
        font-weight: bold;
        font-family: 'Poppins', sans-serif;
    }

    /* Sidebar */
    .sidebar {
        position: fixed;
        top: 0;
        left: 0;
        width: 200px;
        height: 100vh;
        background: linear-gradient(to bottom, #808080, #4d4d4d); /* gri ton geçiş */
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
        background-color: rgba(255,255,255,0.2);
        border-radius: 8px;
    }

    /* İçerik */
    .content {
        margin-left: 220px;
        padding: 30px;
    }

   .cards {
    display: flex;
    flex-wrap: wrap;  /* küçük ekranda alt alta gelsin */
    gap: 20px;
}

    .card {
        flex: 1;
        padding: 20px;
        border-radius: 10px;
        background: #b0b0b0; /* orta gri */
        box-shadow: 0 2px 4px rgba(0,0,0,0.2);
        text-align: center;
        color: #2c2c2c;
        font-weight: bold;
    }

    .card h3 {
        font-size: 28px;
        margin-bottom: 10px;
        color: #333;
    }

    
.card:hover {
    transform: translateY(-5px);
    box-shadow: 0 5px 15px rgba(0,0,0,0.3);
}

   .chart-container {
    margin-top: 20px;
    display: flex;
    justify-content: center;
}
canvas {
    max-width: 600px;
    max-height: 400px;
}

</style>
    

</head>
<body>
    <form id="form1" runat="server">

        <div class="header">
            ÇANTA SATIŞ YÖNETİM PANELİ
        </div>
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
            <h2>Hoşgeldiniz!</h2>
            <p>Sol menüden işlem yapmak istediğiniz sayfayı seçebilirsiniz.</p>

            <div class="cards">
                <div class="card">
                    <h3>15</h3>
                    <p>Toplam Çanta</p>
                </div>
                <div class="card">
                    <h3>6</h3>
                    <p>Yeni Sipariş</p>
                </div>
                <div class="card">
                    <h3>₺1.200</h3>
                    <p>Toplam Kazanç</p>
                </div>
            </div>

            <div class="chart-container">
                <canvas id="myChart"></canvas>
            </div>
        </div>


<script>
    const ctx = document.getElementById('myChart').getContext('2d');
    const myChart = new Chart(ctx, {
        type: 'pie',
        data: {
            labels: ['Ocak', 'Şubat', 'Mart', 'Nisan'],
            datasets: [{
                label: 'Aylık Satış',
                data: [12, 19, 9, 14],
                backgroundColor: [
                    '#808080',
                    '#a9a9a9',
                    '#696969',
                    '#d3d3d3'
                ]
            }]
        },
        options: {
            responsive: false,
            plugins: {
                legend: {
                    labels: {
                        font: {
                            family: 'Poppins',
                            weight: 'bold'
                        }
                    }
                }
            }
        }
    });
</script>
        <script>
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
        </script>

    </form>
</body>
</html>
