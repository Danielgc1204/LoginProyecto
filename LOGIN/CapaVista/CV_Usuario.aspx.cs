using LOGIN.CapaLogica;
using LOGIN.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace LOGIN.CapaVista
{
    public partial class CP_Usuario : System.Web.UI.Page
    {
        private CL_Usuario usuarioLogic = new CL_Usuario();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UsuarioID"] == null)
                {
                    Response.Redirect("../Login.aspx");
                }
                CargarUsuarios();
            }
        }

        private void CargarUsuarios()
        {
            DataTable dt = usuarioLogic.Listar();
            gvUsuarios.DataSource = dt;
            gvUsuarios.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario usuario = new Usuario
                {
                    UsuarioID = Convert.ToInt32(hdnUsuarioID.Value),
                    Nombre = txtNombre.Text.Trim(),
                    CorreoElectronico = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Clave = txtClave.Text.Trim()
                };

                bool resultado;
                if (usuario.UsuarioID == 0)
                {
                    resultado = usuarioLogic.Insertar(usuario);
                    lblMensaje.Text = resultado ? "Usuario creado exitosamente" : "Error al crear usuario";
                }
                else
                {
                    resultado = usuarioLogic.Actualizar(usuario);
                    lblMensaje.Text = resultado ? "Usuario actualizado exitosamente" : "Error al actualizar";
                }

                lblMensaje.CssClass = resultado ? "success-message" : "error-message";
                lblMensaje.Visible = true;

                if (resultado)
                {
                    LimpiarFormulario();
                    CargarUsuarios();
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                lblMensaje.CssClass = "error-message";
                lblMensaje.Visible = true;
            }
        }

        protected void gvUsuarios_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            int id = Convert.ToInt32(gvUsuarios.DataKeys[e.NewEditIndex].Value);
            Usuario usuario = usuarioLogic.Obtener(id);

            if (usuario != null)
            {
                hdnUsuarioID.Value = usuario.UsuarioID.ToString();
                txtNombre.Text = usuario.Nombre;
                txtCorreo.Text = usuario.CorreoElectronico;
                txtTelefono.Text = usuario.Telefono;
                txtClave.Text = usuario.Clave;
            }
        }

        protected void gvUsuarios_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvUsuarios.DataKeys[e.RowIndex].Value);
            bool resultado = usuarioLogic.Eliminar(id);

            lblMensaje.Text = resultado ? "Usuario eliminado" : "Error al eliminar";
            lblMensaje.CssClass = resultado ? "success-message" : "error-message";
            lblMensaje.Visible = true;

            if (resultado) CargarUsuarios();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            hdnUsuarioID.Value = "0";
            txtNombre.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            txtClave.Text = "";
            lblMensaje.Visible = false;
        }
    }
}
