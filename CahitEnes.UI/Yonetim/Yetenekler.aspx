<%@ Page Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Yetenekler.aspx.cs" Inherits="CahitEnes.UI.Yonetim.Yetenekler" %>
<asp:Content ContentPlaceHolderID="Content" runat="server">
    <h3>Yetenekler</h3>
    <div class="form-box mb-4">
        <asp:HiddenField ID="hfId" runat="server" Value="0" />
        <asp:BulletedList ID="lstErrors" runat="server" CssClass="text-danger" />
        <label>Yetenek</label>
        <asp:TextBox ID="txtName" runat="server" CssClass="form-control mb-2" />
        <label>Seviye (0-100)</label>
        <asp:TextBox ID="txtLevel" runat="server" CssClass="form-control mb-2" TextMode="Number" />
        <asp:Button ID="btnSave" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSave_Click" />
        <asp:Button ID="btnClear" runat="server" Text="Temizle" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
    </div>
    <asp:GridView ID="gvList" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" OnRowCommand="gvList_RowCommand" EmptyDataText="Kayıt yok">
        <Columns>
            <asp:BoundField DataField="Name" HeaderText="Yetenek" />
            <asp:BoundField DataField="Level" HeaderText="Seviye" />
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
