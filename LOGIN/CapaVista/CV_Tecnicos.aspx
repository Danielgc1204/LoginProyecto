<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CV_Tecnicos.aspx.cs" Inherits="LOGIN.CapaVista.CP_Tecnicos" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Técnicos</title>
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
                <h2><i class="fas fa-user-cog"></i> Gestión de Técnicos</h2>
                
                <!-- Formulario para agregar/editar -->
                <div class="form-row">
                    <div class="form-group">
                        <label>Nombre del Técnico:</label>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" 
                                   placeholder="Nombre completo"></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <label>Especialidad:</label>
                        <asp:TextBox ID="txtEspecialidad" runat="server" CssClass="form-control" 
                                   placeholder="Ej: Electrónica, Software, Hardware"></asp:TextBox>
                    </div>
                </div>
                
                <!-- Botones del formulario -->
                <asp:HiddenField ID="hdnTecnicoID" runat="server" Value="0" />
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Técnico" 
                          CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" 
                          CssClass="btn btn-secondary" OnClick="btnCancelar_Click" />
                
                <asp:Label ID="lblMensaje" runat="server" CssClass="error-message" 
                          Visible="false"></asp:Label>
                
                <!-- GridView para mostrar datos -->
                <div class="table-container">
                    <asp:GridView ID="gvTecnicos" runat="server" AutoGenerateColumns="False"
                                CssClass="table" DataKeyNames="TecnicoID"
                                OnRowEditing="gvTecnicos_RowEditing"
                                OnRowDeleting="gvTecnicos_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="TecnicoID" HeaderText="ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                            <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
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
