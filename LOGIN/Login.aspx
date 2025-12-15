<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LOGIN.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sistema de Reparaciones - Login</title>
    <link href="CSS/estilos.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
</head>
<body>
    
    <div class="particles">
        <div class="particle"></div>
        <div class="particle"></div>
        <div class="particle"></div>
    </div>
    
    <div class="login-container">
        <div class="login-box">
            <!-- Logo y título -->
            <div class="login-logo">
                <p>Sistema de Gestión de Reparaciones</p>
            </div>
            
            <!-- Formulario de login -->
            <form id="formLogin" runat="server" class="login-form">
                <div class="form-group-login">
                    <label for="txtCorreo">Usuario</label>
                    <div class="input-with-icon">
                        <i class="fas fa-user"></i>
                        <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control-login"
                                   placeholder="correo@ejemplo.com" Required="true"></asp:TextBox>
                    </div>
                </div>
                
                <div class="form-group-login">
                    <label for="txtClave">Contraseña</label>
                    <div class="input-with-icon">
                        <i class="fas fa-lock"></i>
                        <asp:TextBox ID="txtClave" runat="server" CssClass="form-control-login"
                                   TextMode="Password" placeholder="••••••••" Required="true"></asp:TextBox>
                    </div>
                </div>
                
                <!-- BOTÓN CORREGIDO -->
                <asp:Button ID="btnLogin" runat="server" Text="Iniciar Sesión" 
                          CssClass="btn-login" OnClick="btnLogin_Click" />
                
                
            </form>
            
            <!-- Mensaje de error/success -->
            <asp:Label ID="lblMensaje" runat="server" CssClass="login-message login-error" 
                      Visible="false"></asp:Label>
            
            
        </div>
    </div>
</body>
</html>