<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Proje.aspx.cs" Inherits="CahitEnes.UI.Proje" %>
<!DOCTYPE html>
<html lang="tr" data-bs-theme="light">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Proje - Cahit Enes Hosanlı</title>
    <link rel="stylesheet" href="Content/bootstrap.min.css" />
    <link rel="stylesheet" href="Content/site.css?t=14" />
</head>
<body class="site">
    <form id="form1" runat="server">
        <aside class="side">
            <div class="name">Projelerim</div>
            <nav class="links">
                <asp:Repeater ID="rptProjects" runat="server">
                    <ItemTemplate>
                        <a href='Proje.aspx?id=<%# Eval("Id") %>'><%#: Eval("Title") %></a>
                    </ItemTemplate>
                </asp:Repeater>
            </nav>
            <div class="links bottom"><a href="Default.aspx#projeler">Ana sayfaya dön</a></div>
        </aside>

        <div class="main">
            <section>
                <h2><asp:Literal ID="litTitle" runat="server" Mode="Encode" /></h2>
                <p class="lead-text"><asp:Literal ID="litDescription" runat="server" Mode="Encode" /></p>
                <p><asp:HyperLink ID="lnkGithub" runat="server" Text="GitHub" Target="_blank" Visible="false" /></p>
                <div class="shots">
                    <asp:Repeater ID="rptImages" runat="server">
                        <ItemTemplate>
                            <a class="shot" href='<%#: Eval("Url") %>' target="_blank">
                                <img src='<%#: Eval("Url") %>' alt='<%#: Eval("Title") %>' loading="lazy" />
                                <span><%#: Eval("Title") %></span>
                            </a>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <asp:Label ID="lblEmpty" runat="server" Text="Bu proje için ekran görüntüsü eklenmemiş." Visible="false" />
            </section>

            <footer>Cahit Enes Hosanlı · Kişisel portfolyo</footer>
        </div>
    </form>
</body>
</html>
