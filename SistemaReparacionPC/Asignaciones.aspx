<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Asignaciones.aspx.cs"Inherits="SistemaReparacionPC.Asignaciones" %>
<link href="CSS/Estilos.css" rel="stylesheet" />
<form runat="server">
    <h2>Asignar Técnico</h2>

    ReparacionID:<br />
    <asp:TextBox ID="txtRepID" runat="server" /><br />
    TecnicoID:<br />
    <asp:TextBox ID="txtTecID" runat="server" /><br /><br />

    <asp:Button ID="btnAsignar" runat="server" Text="Asignar" OnClick="btnAsignar_Click" />
</form>
