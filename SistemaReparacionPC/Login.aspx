<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SistemaReparacionPC.Login" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login</title>
    <link href="CSS/Estilos.css" rel="stylesheet" />
</head>
<body>
<form runat="server">
    <h2>Inicio de Sesión</h2>
    Usuario:<br />
    <asp:TextBox ID="txtUsuario" runat="server" /><br />
    Clave:<br />
    <asp:TextBox ID="txtClave" runat="server" TextMode="Password" /><br /><br />
    <asp:Button ID="btnLogin" runat="server" Text="Ingresar" OnClick="btnLogin_Click" />
    <asp:Label ID="lblMsg" runat="server" />
</form>
</body>
</html>
