<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="PROJECT0.Logout" %>

<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="utf-8" />
    <title>Çıkış Yap</title>
    <style>
      body {
    font-family: Arial, sans-serif;
    background: linear-gradient(to right, #f8f9fa, #e9ecef);
    display: flex;
    justify-content: center;
    align-items: center;
    height: 100vh;
}

.logout-container {
    background: #fff;
    padding: 30px;
    border-radius: 12px;
    box-shadow: 0 4px 12px rgba(0,0,0,0.1);
    text-align: center;
    width: 380px;
}

.logout-container h2 {
    margin-bottom: 15px;
    color: #333;
}

/* Buton gri tonlarına çevrildi */
.btn-logout {
    background-color: #4d4d4d; /* koyu gri */
    color: white;
    padding: 10px 20px;
    border: none;
    border-radius: 8px;
    cursor: pointer;
    font-size: 16px;
    transition: 0.3s;
}

.btn-logout:hover {
    background-color: #696969; /* hover gri ton */
}

.link-login {
    display: block;
    margin-top: 20px;
    font-size: 15px;
    color: #007bff;
    text-decoration: none;
}

.link-login:hover {
    text-decoration: underline;
}

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="logout-container">
            <h2>Oturum Kapat</h2>
            <asp:Button ID="btnCikis" runat="server" Text="Çıkış Yap" CssClass="btn-logout" OnClick="btnCikis_Click" />
            <asp:Label ID="lblMesaj" runat="server" Text="" Visible="false"></asp:Label>
            <br />
            <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="Login.aspx" CssClass="link-login" Visible="false">
                Tekrar giriş yapmak için tıklayın
            </asp:HyperLink>
        </div>
    </form>
</body>
</html>



