<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CV_DetallesR.aspx.cs" Inherits="LOGIN.CapaVista.CP_DetallesR" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Detalles de Reparación</title>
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
                <h2><i class="fas fa-clipboard-list"></i> Detalles de Reparación</h2>
                
                <!-- Formulario para agregar/editar -->
                <div class="form-row">
                    <div class="form-group">
                        <label>Reparación:</label>
                        <asp:DropDownList ID="ddlReparacion" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    
                    <div class="form-group">
                        <label>Descripción:</label>
                        <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" 
                                   TextMode="MultiLine" Rows="4" 
                                   placeholder="Descripción detallada de la reparación..."></asp:TextBox>
                    </div>
                </div>
                
                <div class="form-row">
                    <div class="form-group">
                        <label>Fecha de Inicio:</label>
                        <asp:TextBox ID="txtFechaInicio" runat="server" CssClass="form-control" 
                                   TextMode="Date"></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <label>Fecha de Finalización:</label>
                        <asp:TextBox ID="txtFechaFin" runat="server" CssClass="form-control" 
                                   TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                
                <!-- Botones del formulario -->
                <asp:HiddenField ID="hdnDetalleID" runat="server" Value="0" />
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Detalle" 
                          CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" 
                          CssClass="btn btn-secondary" OnClick="btnCancelar_Click" />
                
                <asp:Label ID="lblMensaje" runat="server" CssClass="error-message" 
                          Visible="false"></asp:Label>
                
                <!-- GridView para mostrar datos -->
                <div class="table-container">
                    <asp:GridView ID="gvDetalles" runat="server" AutoGenerateColumns="False"
                                CssClass="table" DataKeyNames="DetalleID"
                                OnRowEditing="gvDetalles_RowEditing"
                                OnRowDeleting="gvDetalles_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="DetalleID" HeaderText="ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="ReparacionID" HeaderText="ID Reparación" />
                            <asp:BoundField DataField="Descripcion" HeaderText="Descripción" 
                                          ItemStyle-Width="300px" />
                            <asp:BoundField DataField="FechaInicio" HeaderText="Inicio" 
                                          DataFormatString="{0:dd/MM/yyyy}" NullDisplayText="-" />
                            <asp:BoundField DataField="FechaFin" HeaderText="Fin" 
                                          DataFormatString="{0:dd/MM/yyyy}" NullDisplayText="-" />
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
