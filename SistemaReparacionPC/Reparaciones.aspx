<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reparaciones.aspx.cs" Inherits="SistemaReparacionPC.Reparaciones" %>
<link href="CSS/Estilos.css" rel="stylesheet" />
<form runat="server">
    <h2>Reparaciones</h2>

    EquipoID:<br />
    <asp:TextBox ID="txtEquipoID" runat="server" /><br />
    Estado:<br />
    <asp:TextBox ID="txtEstado" runat="server" /><br /><br />

    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" /><br /><br />

    <asp:GridView ID="gvReparaciones" runat="server" AutoGenerateColumns="true"
        DataKeyNames="ReparacionID"
        OnRowDeleting="gvReparaciones_RowDeleting">
        <Columns>
            <asp:CommandField ShowDeleteButton="true" />
        </Columns>
    </asp:GridView>
</form>
