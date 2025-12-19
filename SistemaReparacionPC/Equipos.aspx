<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Equipos.aspx.cs" Inherits="SistemaReparacionPC.Equipos" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Equipos</title>
    <link href="Content/estilos.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server">

        <h2>Gestión de Equipos</h2>

        Tipo:
        <asp:TextBox ID="txtTipo" runat="server" />

        Modelo:
        <asp:TextBox ID="txtModelo" runat="server" />

        Usuario ID:
        <asp:TextBox ID="txtUsuarioID" runat="server" />

        <asp:Button ID="btnGuardar" runat="server"
            Text="Guardar" OnClick="btnGuardar_Click" />

        <asp:GridView ID="gvEquipos" runat="server"
            AutoGenerateColumns="true"
            DataKeyNames="EquipoID"
            OnRowDeleting="gvEquipos_RowDeleting">
        </asp:GridView>

    </form>
</body>
</html>
