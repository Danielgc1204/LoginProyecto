using LOGIN.CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LOGIN
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string clave = txtClave.Text.Trim();

        
            CD_Usuario usuarioDAL = new CD_Usuario();
            var usuario = usuarioDAL.ValidarUsuario(correo, clave);

            if (usuario != null)
            {
                Session["UsuarioID"] = usuario.UsuarioID;
                Session["Nombre"] = usuario.Nombre;
                Session["Correo"] = usuario.CorreoElectronico;

                // Redirigir a Principal
                Response.Redirect("Principal.aspx");
            }
            else
            {
                lblMensaje.Text = "Credenciales incorrectas. Intente nuevamente.";
                lblMensaje.Visible = true;
                lblMensaje.CssClass = "login-message login-error";
            }
        }
    }
}
