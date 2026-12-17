<%@ Page Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Hakkimda.aspx.cs" Inherits="CahitEnes.UI.Yonetim.Hakkimda" %>
<asp:Content ContentPlaceHolderID="Content" runat="server">
    <h3>Hakkımda</h3>
    <div class="form-box mb-4">
        <asp:HiddenField ID="hfId" runat="server" Value="0" />
        <asp:BulletedList ID="lstErrors" runat="server" CssClass="text-danger" />
        <label>Ad soyad</label>
        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control mb-2" />
        <label>Unvan</label>
        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control mb-2" />
        <label>Açıklama</label>
        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control mb-2" TextMode="MultiLine" Rows="3" />
        <label>E-posta</label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control mb-2" />
        <label>GitHub profil adresi (isteğe bağlı)</label>
        <asp:TextBox ID="txtGithubUrl" runat="server" CssClass="form-control mb-2" placeholder="https://github.com/kullaniciadi" />
        <label>Görsel adresi (ör. Content/projeler/resim.jpg)</label>
        <asp:TextBox ID="txtImageUrl" runat="server" CssClass="form-control mb-2" />
        <asp:Button ID="btnSave" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSave_Click" />
        <asp:Button ID="btnClear" runat="server" Text="Temizle" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
    </div>
    <asp:GridView ID="gvList" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" OnRowCommand="gvList_RowCommand" EmptyDataText="Kayıt yok">
        <Columns>
            <asp:BoundField DataField="FullName" HeaderText="Ad soyad" />
            <asp:BoundField DataField="Title" HeaderText="Unvan" />
            <asp:BoundField DataField="Email" HeaderText="E-posta" />
            <asp:TemplateField HeaderText="İşlem">
                <ItemTemplate>
                    <asp:LinkButton runat="server" CommandName="Duzenle" CommandArgument='<%# Eval("Id") %>' CssClass="me-3">Düzenle</asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="Sil" CommandArgument='<%# Eval("Id") %>' CssClass="text-danger"
                        OnClientClick="return confirm('Silinsin mi?');">Sil</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
