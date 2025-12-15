<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CV_Asignaciones.aspx.cs" Inherits="LOGIN.CapaVista.Asignaciones" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Asignaciones</title>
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
                <h2><i class="fas fa-clipboard-check"></i> Gestión de Asignaciones</h2>
                
                <!-- Formulario para agregar/editar -->
                <div class="form-row">
                    <div class="form-group">
                        <label>Reparación:</label>
                        <asp:DropDownList ID="ddlReparacion" runat="server" CssClass="form-control" 
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlReparacion_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    
                    <div class="form-group">
                        <label>Técnico:</label>
                        <asp:DropDownList ID="ddlTecnico" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    
                    <div class="form-group">
                        <label>Fecha de Asignación:</label>
                        <asp:TextBox ID="txtFechaAsignacion" runat="server" CssClass="form-control" 
                                   TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                
                <!-- Info de la reparación seleccionada -->
                <div id="infoReparacion" runat="server" class="info-box" style="display: none; 
                    background: var(--gris-claro); padding: 15px; border-radius: 8px; margin-bottom: 20px; border-left: 4px solid var(--acento);">
                    <h4 style="margin-top: 0; color: var(--acento);">
                        <i class="fas fa-info-circle"></i> Información de la Reparación
                    </h4>
                    <p><strong>Equipo:</strong> <span id="lblEquipoInfo" runat="server"></span></p>
                    <p><strong>Fecha Solicitud:</strong> <span id="lblFechaSolicitud" runat="server"></span></p>
                    <p><strong>Estado:</strong> <span id="lblEstado" runat="server"></span></p>
                </div>
                
                <!-- Botones del formulario -->
                <asp:HiddenField ID="hdnAsignacionID" runat="server" Value="0" />
                <asp:Button ID="btnGuardar" runat="server" Text="Asignar Técnico" 
                          CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" 
                          CssClass="btn btn-secondary" OnClick="btnCancelar_Click" />
                
                <asp:Label ID="lblMensaje" runat="server" CssClass="error-message" 
                          Visible="false"></asp:Label>
                
                <!-- GridView para mostrar datos -->
                <div class="table-container">
                    <asp:GridView ID="gvAsignaciones" runat="server" AutoGenerateColumns="False"
                                CssClass="table" DataKeyNames="AsignacionID"
                                OnRowEditing="gvAsignaciones_RowEditing"
                                OnRowDeleting="gvAsignaciones_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="AsignacionID" HeaderText="ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="ReparacionID" HeaderText="ID Reparación" />
                            <asp:BoundField DataField="EquipoInfo" HeaderText="Equipo" />
                            <asp:BoundField DataField="Tecnico" HeaderText="Técnico" />
                            <asp:BoundField DataField="FechaAsignacion" HeaderText="Fecha Asignación" 
                                          DataFormatString="{0:dd/MM/yyyy}" />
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