<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Giris.aspx.cs" Inherits="CahitEnes.UI.Giris" %>
<!DOCTYPE html>
<html lang="tr" data-bs-theme="light">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Yönetim Girişi</title>
    <link rel="stylesheet" href="Content/bootstrap.min.css" />
    <link rel="stylesheet" href="Content/site.css?t=12" />
</head>
<body class="site admin login">
    <form id="form1" runat="server">
        <div class="container form-box box">
            <div class="mono">CE</div>
            <h3>Yönetim Girişi</h3>
            <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block" />
            <asp:TextBox ID="txtUser" runat="server" CssClass="form-control mb-2" placeholder="Kullanıcı adı" />
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control mb-2" TextMode="Password" placeholder="Şifre" />
            <asp:Button ID="btnLogin" runat="server" Text="Giriş yap" CssClass="btn btn-primary" OnClick="btnLogin_Click" />
            <a class="btn btn-link" href="Default.aspx">Siteye dön</a>
        </div>
    </form>
</body>
</html>
