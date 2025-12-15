<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Principal.aspx.cs" Inherits="LOGIN.Principal" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sistema de Reparaciones</title>
    <link href="CSS/estilos.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>Sistema de Gestión de Reparaciones</h1>
                <div class="user-info">
                    <asp:Label ID="lblUsuario" runat="server"></asp:Label>
                    <asp:Button ID="btnLogout" runat="server" Text="Cerrar Sesión" 
                              CssClass="logout-btn" OnClick="btnLogout_Click" />
                </div>
            </div>
            
            <div class="menu-grid">
                <a href="CapaVista/CV_Usuario.aspx" class="menu-card">
                    <h3>Usuarios</h3>
                    <p>Gestionar usuarios del sistema</p>
                </a>
                
                <a href="CapaVista/CV_Equipos.aspx" class="menu-card">
                    <h3>Equipos</h3>
                    <p>Administrar equipos registrados</p>
                </a>
                
                <a href="CapaVista/CV_Tecnicos.aspx" class="menu-card">
                    <h3>Técnicos</h3>
                    <p>Gestionar personal técnico</p>
                </a>
                
                <a href="CapaVista/CV_Reparaciones.aspx" class="menu-card">
                    <h3>Reparaciones</h3>
                    <p>Control de reparaciones</p>
                </a>
                
                <a href="CapaVista/CV_Asignaciones.aspx" class="menu-card">
                    <h3>Asignaciones</h3>
                    <p>Asignar técnicos a reparaciones</p>
                </a>
                
                <a href="CapaVista/CV_DetallesR.aspx" class="menu-card">
                    <h3>Detalles Reparación</h3>
                    <p>Detalles de reparaciones</p>
                </a>
            </div>
        </div>
    </form>
</body>
</html>