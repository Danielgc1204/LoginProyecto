<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CV_Usuario.aspx.cs" Inherits="LOGIN.CapaVista.CP_Usuario" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Usuarios</title>
    <link href="../CSS/estilos.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <!-- Botón para regresar -->
            <div style="margin-bottom: 20px;">
                <a href="../Principal.aspx" class="btn btn-secondary" 
                   style="text-decoration: none; padding: 10px 20px;">← Volver al Menú</a>
            </div>
            
            <div class="crud-container">
                <h2>Gestión de Usuarios</h2>
                
                <!-- Formulario para agregar/editar -->
                <div class="form-row">
                    <div class="form-group">
                        <label>Nombre:</label>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" 
                                   placeholder="Nombre completo"></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <label>Correo Electrónico:</label>
                        <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" 
                                   TextMode="Email" placeholder="email@ejemplo.com"></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <label>Teléfono:</label>
                        <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" 
                                   placeholder="12345678"></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <label>Contraseña:</label>
                        <asp:TextBox ID="txtClave" runat="server" CssClass="form-control" 
                                   TextMode="Password" placeholder="*******"></asp:TextBox>
                    </div>
                </div>
                
                <!-- Botones del formulario -->
                <asp:HiddenField ID="hdnUsuarioID" runat="server" Value="0" />
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" 
                          CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" 
                          CssClass="btn btn-secondary" OnClick="btnCancelar_Click" />
                
                <asp:Label ID="lblMensaje" runat="server" CssClass="error-message" 
                          Visible="false"></asp:Label>
                
                <!-- GridView para mostrar datos -->
                <div class="table-container">
                    <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="False"
                                CssClass="table" DataKeyNames="UsuarioID"
                                OnRowEditing="gvUsuarios_RowEditing"
                                OnRowDeleting="gvUsuarios_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="UsuarioID" HeaderText="ID" />
                            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                            <asp:BoundField DataField="CorreoElectronico" HeaderText="Correo" />
                            <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                            <asp:CommandField ShowEditButton="True" ButtonType="Button" 
                                            EditText="Editar" ControlStyle-CssClass="btn-edit" />
                            <asp:CommandField ShowDeleteButton="True" ButtonType="Button"
                                            DeleteText="Eliminar" ControlStyle-CssClass="btn-delete" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>