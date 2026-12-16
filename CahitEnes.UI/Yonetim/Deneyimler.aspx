<%@ Page Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Deneyimler.aspx.cs" Inherits="CahitEnes.UI.Yonetim.Deneyimler" %>
<asp:Content ContentPlaceHolderID="Content" runat="server">
    <h3>Eğitim ve Deneyim</h3>
    <div class="form-box mb-4">
        <asp:HiddenField ID="hfId" runat="server" Value="0" />
        <asp:BulletedList ID="lstErrors" runat="server" CssClass="text-danger" />
        <label>Kurum</label>
        <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control mb-2" />
        <label>Görev</label>
        <asp:TextBox ID="txtPosition" runat="server" CssClass="form-control mb-2" />
        <label>Başlangıç</label>
        <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control mb-2" TextMode="Date" />
        <label>Bitiş (devam ediyorsa boş)</label>
        <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control mb-2" TextMode="Date" />
        <asp:Button ID="btnSave" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSave_Click" />
        <asp:Button ID="btnClear" runat="server" Text="Temizle" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
    </div>
    <asp:GridView ID="gvList" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" OnRowCommand="gvList_RowCommand" EmptyDataText="Kayıt yok">
        <Columns>
            <asp:BoundField DataField="Company" HeaderText="Kurum" />
            <asp:BoundField DataField="Position" HeaderText="Görev" />
            <asp:BoundField DataField="StartDate" HeaderText="Başlangıç" DataFormatString="{0:dd.MM.yyyy}" />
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
