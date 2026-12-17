<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CahitEnes.UI.Default" %>
<!DOCTYPE html>
<html lang="tr" data-bs-theme="light">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Cahit Enes Hosanlı - Portfolyo</title>
    <link rel="stylesheet" href="Content/bootstrap.min.css" />
    <link rel="stylesheet" href="Content/site.css?t=12" />
</head>
<body class="site">
    <form id="form1" runat="server">
        <aside class="side">
            <asp:Image ID="imgPhoto" runat="server" CssClass="photo" />
            <div class="name"><asp:Literal ID="litName" runat="server" Mode="Encode" /></div>
            <div class="job"><asp:Literal ID="litTitle" runat="server" Mode="Encode" /></div>
            <nav class="links">
                <a href="#hakkimda">Hakkımda</a>
                <a href="#projeler">Projeler</a>
                <a href="#deneyim">Eğitim ve Deneyim</a>
                <a href="#iletisim">İletişim</a>
            </nav>
            <div class="links bottom"><a href="Yonetim/Hakkimda.aspx">Yönetim</a></div>
        </aside>

        <div class="main">
            <header class="intro" id="hakkimda">
                <h1>Fikirleri <em>katman katman</em> çalışan uygulamalara dönüştürüyorum.</h1>
                <p><asp:Literal ID="litDescription" runat="server" Mode="Encode" /></p>
                <a class="hero-btn" href="#projeler">Projelerimi gör</a>
                <asp:HyperLink ID="lnkGithub" runat="server" CssClass="hero-btn outline" Text="GitHub" Target="_blank" Visible="false" />
                <div class="skills">
                    <asp:Repeater ID="rptSkills" runat="server">
                        <ItemTemplate>
                            <div>
                                <div class="skill"><span><%#: Eval("Name") %></span><span>%<%#: Eval("Level") %></span></div>
                                <div class="bar"><div style='width: <%#: Eval("Level") %>%'></div></div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </header>

            <section id="projeler">
                <h2><small>01</small>Projelerim</h2>
                <asp:Repeater ID="rptProjects" runat="server">
                    <ItemTemplate>
                        <div class="project">
                            <span class="number"><%# (Container.ItemIndex + 1).ToString("00") %></span>
                            <div>
                                <h3><%#: Eval("Title") %></h3>
                                <p><%#: Eval("Description") %></p>
                                <asp:HyperLink runat="server" NavigateUrl='<%# Eval("GithubUrl") %>' Text="GitHub"
                                    Visible='<%# !string.IsNullOrEmpty((string)Eval("GithubUrl")) %>' />
                                <asp:HyperLink runat="server" NavigateUrl='<%# Eval("ImageUrl") %>' Text="Görsel" Target="_blank"
                                    Visible='<%# !string.IsNullOrEmpty((string)Eval("ImageUrl")) %>' />
                            </div>
                            <span class="category"><%#: Eval("CategoryName") %></span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </section>

            <section id="deneyim">
                <h2><small>02</small>Eğitim ve Deneyim</h2>
                <asp:Repeater ID="rptExperiences" runat="server">
                    <ItemTemplate>
                        <div class="timeline">
                            <span class="date"><%#: Eval("StartDate", "{0:yyyy}") %> - <%#: Eval("EndDate") == null ? "Devam ediyor" : Eval("EndDate", "{0:yyyy}") %></span>
                            <div>
                                <h3><%#: Eval("Position") %></h3>
                                <p><%#: Eval("Company") %></p>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </section>

            <section id="iletisim">
                <h2><small>03</small>İletişim</h2>
                <div class="box">
                    <p>Bana mesaj gönderebilir ya da e-posta yazabilirsiniz: <asp:HyperLink ID="lnkEmail" runat="server" /></p>
                    <p><asp:HyperLink ID="lnkGithubContact" runat="server" Target="_blank" Visible="false" /></p>
                    <asp:BulletedList ID="lstErrors" runat="server" CssClass="text-danger" />
                    <asp:Label ID="lblSuccess" runat="server" CssClass="text-success d-block mb-2" Visible="false" Text="Mesajınız gönderildi." />
                    <div class="row g-2 mb-2">
                        <div class="col-md-6"><asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Adınız" /></div>
                        <div class="col-md-6"><asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="E-posta adresiniz" /></div>
                    </div>
                    <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control mb-2" placeholder="Konu" />
                    <asp:TextBox ID="txtContent" runat="server" CssClass="form-control mb-3" TextMode="MultiLine" Rows="4" placeholder="Mesajınız" />
                    <asp:Button ID="btnSend" runat="server" Text="Mesajı Gönder" CssClass="send" OnClick="btnSend_Click" />
                </div>
            </section>

            <footer>Cahit Enes Hosanlı · Kişisel portfolyo</footer>
        </div>
    </form>
</body>
</html>
