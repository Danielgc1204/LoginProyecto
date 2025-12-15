<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CV_Equipos.aspx.cs" Inherits="LOGIN.CapaVista.CP_Equipos" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Equipos</title>
    <link href="../CSS/estilos.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <!-- Botón para regresar -->
            <div style="margin-bottom: 20px;">
                <a href="../Principal.aspx" class="btn btn-secondary" 
                   style="text-decoration: none; padding: 10px 20px; display: inline-flex; align-items: center; gap: 8px;">
                    <i class="fas fa-arrow-left"></i> Volver al Menú
                </a>
            </div>
            
            <div class="crud-container">
                <h2><i class="fas fa-laptop"></i> Gestión de Equipos</h2>
                
                <!-- Formulario para agregar/editar -->
                <div class="form-row">
                    <div class="form-group">
                        <label>Tipo de Equipo:</label>
                        <asp:TextBox ID="txtTipoEquipo" runat="server" CssClass="form-control" 
                                   placeholder="Ej: Laptop, PC, Smartphone"></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <label>Modelo:</label>
                        <asp:TextBox ID="txtModelo" runat="server" CssClass="form-control" 
                                   placeholder="Ej: Dell XPS 13, iPhone 14"></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <label>Usuario:</label>
                        <asp:DropDownList ID="ddlUsuario" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                </div>
                
                <!-- Botones del formulario -->
                <asp:HiddenField ID="hdnEquipoID" runat="server" Value="0" />
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Equipo" 
                          CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" 
                          CssClass="btn btn-secondary" OnClick="btnCancelar_Click" />
                
                <asp:Label ID="lblMensaje" runat="server" CssClass="error-message" 
                          Visible="false"></asp:Label>
                
                <!-- GridView para mostrar datos -->
                <div class="table-container">
                    <asp:GridView ID="gvEquipos" runat="server" AutoGenerateColumns="False"
                                CssClass="table" DataKeyNames="EquipoID"
                                OnRowEditing="gvEquipos_RowEditing"
                                OnRowDeleting="gvEquipos_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="EquipoID" HeaderText="ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="TipoEquipo" HeaderText="Tipo" />
                            <asp:BoundField DataField="Modelo" HeaderText="Modelo" />
                            <asp:BoundField DataField="UsuarioNombre" HeaderText="Usuario" />
                            <asp:CommandField ShowEditButton="True" ButtonType="Button" 
                                            EditText="Editar" ControlStyle-CssClass="btn-edit" 
                                            ItemStyle-Width="100px" />
                            <asp:CommandField ShowDeleteButton="True" ButtonType="Button"
                                            DeleteText="Eliminar" ControlStyle-CssClass="btn-delete" 
                                            ItemStyle-Width="100px" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
