<%@ Page Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Kategoriler.aspx.cs" Inherits="CahitEnes.UI.Yonetim.Kategoriler" %>
<asp:Content ContentPlaceHolderID="Content" runat="server">
    <h3>Kategoriler</h3>
    <div class="form-box mb-4">
        <asp:HiddenField ID="hfId" runat="server" Value="0" />
        <asp:BulletedList ID="lstErrors" runat="server" CssClass="text-danger" />
        <label>Kategori adı</label>
        <asp:TextBox ID="txtName" runat="server" CssClass="form-control mb-2" />
        <asp:Button ID="btnSave" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSave_Click" />
        <asp:Button ID="btnClear" runat="server" Text="Temizle" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
    </div>
    <asp:GridView ID="gvList" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" OnRowCommand="gvList_RowCommand" EmptyDataText="Kayıt yok">
        <Columns>
            <asp:BoundField DataField="Name" HeaderText="Kategori" />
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
