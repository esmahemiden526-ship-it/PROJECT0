<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="PROJECT0.Login" %>

<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="UTF-8">
    <title>Giriş Yap</title>

<style>
    body {
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        background-color: #d6d6d6; /* arka plan gri */
        margin: 0;
        padding: 0;
        display: flex;
        justify-content: center;
        align-items: center;
        height: 100vh;
    }

    .login-container {
        width: 340px;
        padding: 30px;
        background-color: #4f4f4f; /* koyu gri form kutusu */
        border-radius: 12px;
        box-shadow: 0 6px 12px rgba(0,0,0,0.3);
        text-align: center;
    }

    .login-container h2 {
        margin-bottom: 25px;
        color: #f1f1f1; /* açık gri yazı */
        font-weight: bold;
    }

    .login-container input {
         width: 250px;   /* sabit genişlik */
        display: block; /* ortalama için şart */
        margin: 0 auto 15px auto; /* ortada dursun */
        padding: 12px 12px ;
        margin-bottom: 18px;
        border-radius: 8px;
        border: 1px solid #666;
        background-color: #b0b0b0; /* textbox gri */
        color: #222;
        font-size: 14px;
        transition: all 0.3s ease;
        text-align: center; /* ortalı yazı */
    }

    .login-container input:focus {
        border-color: #888;
        background-color: #cfcfcf;
        outline: none;
        box-shadow: 0 0 6px rgba(0,0,0,0.2);
    }

    .login-container button {
         width: 250px;   /* sabit genişlik */
         display: block; /* ortalama için şart */
         margin: 0 auto 15px auto; /* ortada dursun *
        padding: 12px;
        background-color: #333; /* dark grey buton */
        color: white;
        border: none;
        border-radius: 8px;
        font-weight: bold;
        font-size: 15px;
        cursor: pointer;
        transition: background-color 0.3s ease, transform 0.1s ease;
    }

    .login-container button:hover {
        background-color: #1f1f1f; /* daha koyu hover */
        transform: scale(1.02);
    }

    .login-container button:active {
        background-color: #000; /* siyaha yakın */
        transform: scale(0.98);
    }

    .error {
        color: #ff6b6b;
        text-align: center;
        margin-bottom: 12px;
        font-size: 14px;
    }
</style>


</head>
<body>
    <form id="form1" runat="server">
        <div class="login-container">
            <h2>Giriş Yap</h2>
            <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
            <asp:TextBox ID="txtKullaniciAdi" runat="server" Placeholder="Kullanıcı Adı"></asp:TextBox>
            <asp:TextBox ID="txtSifre" runat="server" TextMode="Password" Placeholder="Şifre"></asp:TextBox>
            <asp:Button ID="btnGiris" runat="server" Text="Giriş Yap" OnClick="btnGiris_Click" />
        </div>
    </form>
</body>
</html>

