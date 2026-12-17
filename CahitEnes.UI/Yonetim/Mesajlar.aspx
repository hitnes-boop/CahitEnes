<%@ Page Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Mesajlar.aspx.cs" Inherits="CahitEnes.UI.Yonetim.Mesajlar" %>
<asp:Content ContentPlaceHolderID="Content" runat="server">
    <h3>Gelen Mesajlar</h3>
    <asp:GridView ID="gvList" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" OnRowCommand="gvList_RowCommand" EmptyDataText="Kayıt yok">
        <Columns>
            <asp:BoundField DataField="CreatedDate" HeaderText="Tarih" DataFormatString="{0:dd.MM.yyyy}" />
            <asp:BoundField DataField="Name" HeaderText="Ad" />
            <asp:BoundField DataField="Email" HeaderText="E-posta" />
            <asp:BoundField DataField="Subject" HeaderText="Konu" />
            <asp:BoundField DataField="Content" HeaderText="Mesaj" />
            <asp:TemplateField HeaderText="Durum">
                <ItemTemplate>
                    <span class='<%# (bool)Eval("IsRead") ? "tag read" : "tag new" %>'><%# (bool)Eval("IsRead") ? "Okundu" : "Yeni" %></span>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="İşlem">
                <ItemTemplate>
                    <asp:LinkButton runat="server" CommandName="Oku" CommandArgument='<%# Eval("Id") %>' CssClass="me-3"
                        Visible='<%# !(bool)Eval("IsRead") %>'>Okundu işaretle</asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="Sil" CommandArgument='<%# Eval("Id") %>' CssClass="text-danger"
                        OnClientClick="return confirm('Silinsin mi?');">Sil</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
