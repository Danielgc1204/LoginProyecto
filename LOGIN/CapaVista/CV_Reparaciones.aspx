<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CV_Reparaciones.aspx.cs" Inherits="LOGIN.CapaVista.CP_Reparaciones" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Reparaciones</title>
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
                <h2><i class="fas fa-tools"></i> Gestión de Reparaciones</h2>
                
                <!-- Formulario para agregar/editar -->
                <div class="form-row">
                    <div class="form-group">
                        <label>Equipo:</label>
                        <asp:DropDownList ID="ddlEquipo" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    
                    <div class="form-group">
                        <label>Fecha de Solicitud:</label>
                        <asp:TextBox ID="txtFechaSolicitud" runat="server" CssClass="form-control" 
                                   TextMode="Date"></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <label>Estado:</label>
                        <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-control">
                            <asp:ListItem Value="Pendiente">Pendiente</asp:ListItem>
                            <asp:ListItem Value="En Proceso">En Proceso</asp:ListItem>
                            <asp:ListItem Value="Completada">Completada</asp:ListItem>
                            <asp:ListItem Value="Cancelada">Cancelada</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                
                <!-- Botones del formulario -->
                <asp:HiddenField ID="hdnReparacionID" runat="server" Value="0" />
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Reparación" 
                          CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" 
                          CssClass="btn btn-secondary" OnClick="btnCancelar_Click" />
                
                <asp:Label ID="lblMensaje" runat="server" CssClass="error-message" 
                          Visible="false"></asp:Label>
                
                <!-- GridView para mostrar datos -->
                <div class="table-container">
                    <asp:GridView ID="gvReparaciones" runat="server" AutoGenerateColumns="False"
                                CssClass="table" DataKeyNames="ReparacionID"
                                OnRowEditing="gvReparaciones_RowEditing"
                                OnRowDeleting="gvReparaciones_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="ReparacionID" HeaderText="ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="EquipoInfo" HeaderText="Equipo" />
                            <asp:BoundField DataField="FechaSolicitud" HeaderText="Fecha Solicitud" 
                                          DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Estado" HeaderText="Estado" />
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
