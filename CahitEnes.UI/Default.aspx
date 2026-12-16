<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CahitEnes.UI.Default" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Cahit Enes Hosanlı - Portfolyo</title>
    <link rel="stylesheet" href="Content/bootstrap.min.css" />
    <link rel="stylesheet" href="Content/site.css" />
</head>
<body class="site">
    <form id="form1" runat="server">
        <nav class="top">
            <div class="container">
                <span class="brand">Cahit Enes</span>
                <div>
                    <a href="#hakkimda">Hakkımda</a>
                    <a href="#projeler">Projeler</a>
                    <a href="#iletisim">İletişim</a>
                </div>
            </div>
        </nav>

        <header class="hero">
            <div class="container">
                <div class="avatar">CE</div>
                <h1><asp:Literal ID="litName" runat="server" Mode="Encode" /></h1>
                <p><asp:Literal ID="litTitle" runat="server" Mode="Encode" /></p>
                <a class="hero-btn" href="#projeler">Projelerimi gör</a>
                <a class="hero-btn outline" href="#iletisim">Bana ulaş</a>
                <asp:HyperLink ID="lnkGithub" runat="server" CssClass="hero-btn outline" Text="GitHub" Target="_blank" Visible="false" />
            </div>
        </header>

        <div class="container">
            <section id="hakkimda">
                <h2>Hakkımda</h2>
                <div class="row g-4">
                    <div class="col-md-7">
                        <div class="box">
                            <p class="about"><asp:Literal ID="litDescription" runat="server" Mode="Encode" /></p>
                        </div>
                    </div>
                    <div class="col-md-5">
                        <div class="box">
                            <asp:Repeater ID="rptSkills" runat="server">
                                <ItemTemplate>
                                    <div class="skill">
                                        <span><%#: Eval("Name") %></span><span>%<%#: Eval("Level") %></span>
                                    </div>
                                    <div class="bar"><div style='width: <%#: Eval("Level") %>%'></div></div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>
            </section>

            <section id="projeler">
                <h2>Projelerim</h2>
                <div class="row g-4">
                    <asp:Repeater ID="rptProjects" runat="server">
                        <ItemTemplate>
                            <div class="col-md-4">
                                <div class="box project">
                                    <span class="category"><%#: Eval("CategoryName") %></span>
                                    <h3><%#: Eval("Title") %></h3>
                                    <p><%#: Eval("Description") %></p>
                                    <asp:HyperLink runat="server" NavigateUrl='<%# Eval("GithubUrl") %>' Text="GitHub"
                                        Visible='<%# !string.IsNullOrEmpty((string)Eval("GithubUrl")) %>' />
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </section>

            <section>
                <h2>Eğitim ve Deneyim</h2>
                <asp:Repeater ID="rptExperiences" runat="server">
                    <ItemTemplate>
                        <div class="box timeline">
                            <span class="category"><%#: Eval("StartDate", "{0:yyyy}") %> - <%#: Eval("EndDate") == null ? "Devam ediyor" : Eval("EndDate", "{0:yyyy}") %></span>
                            <h3><%#: Eval("Position") %></h3>
                            <p><%#: Eval("Company") %></p>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </section>

            <section id="iletisim">
                <h2>İletişim</h2>
                <div class="box">
                    <p>Bana mesaj gönderebilir ya da e-posta yazabilirsiniz: <asp:HyperLink ID="lnkEmail" runat="server" /></p>
                    <p><asp:HyperLink ID="lnkGithubContact" runat="server" Target="_blank" Visible="false" /></p>
                    <asp:BulletedList ID="lstErrors" runat="server" CssClass="text-danger" />
                    <asp:Label ID="lblSuccess" runat="server" CssClass="text-success d-block mb-2" Visible="false" Text="Mesajınız gönderildi." />
                    <div class="row g-2 mb-2">
                        <div class="col-md-6"><asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Adınız" /></div>
                        <div class="col-md-6"><asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="E-posta adresiniz" /></div>
                    </div>
                    <asp:TextBox ID="txtContent" runat="server" CssClass="form-control mb-3" TextMode="MultiLine" Rows="4" placeholder="Mesajınız" />
                    <asp:Button ID="btnSend" runat="server" Text="Mesajı Gönder" CssClass="send" OnClick="btnSend_Click" />
                </div>
            </section>
        </div>

        <footer>Cahit Enes Hosanlı · <a href="Yonetim/Hakkimda.aspx">Yönetim</a></footer>
    </form>
</body>
</html>
