<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="SistemaReparacionPC.Menu" %>
<link href="CSS/Estilos.css" rel="stylesheet" />
<form runat="server">
    <h2>Menú Principal</h2>
    <asp:HyperLink NavigateUrl="Equipos.aspx" runat="server" Text="Gestión de Equipos" /><br />
    <asp:HyperLink NavigateUrl="Login.aspx" runat="server" Text="Salir" />
</form>
