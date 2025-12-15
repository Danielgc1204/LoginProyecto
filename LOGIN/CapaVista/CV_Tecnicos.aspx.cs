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
    public partial class CP_Tecnicos : System.Web.UI.Page
    {
        private CL_Tecnicos tecnicosLogic = new CL_Tecnicos();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UsuarioID"] == null)
                {
                    Response.Redirect("../Login.aspx");
                }
                CargarTecnicos();
            }
        }

        private void CargarTecnicos()
        {
            try
            {
                DataTable dt = tecnicosLogic.Listar();
                gvTecnicos.DataSource = dt;
                gvTecnicos.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al cargar técnicos: {ex.Message}", false);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Tecnico tecnico = new Tecnico
                {
                    TecnicoID = Convert.ToInt32(hdnTecnicoID.Value),
                    Nombre = txtNombre.Text.Trim(),
                    Especialidad = txtEspecialidad.Text.Trim()
                };

                bool resultado;
                if (tecnico.TecnicoID == 0)
                {
                    resultado = tecnicosLogic.Insertar(tecnico);
                    MostrarMensaje(resultado ? "Técnico creado exitosamente" : "Error al crear técnico", resultado);
                }
                else
                {
                    resultado = tecnicosLogic.Actualizar(tecnico);
                    MostrarMensaje(resultado ? "Técnico actualizado exitosamente" : "Error al actualizar", resultado);
                }

                if (resultado)
                {
                    LimpiarFormulario();
                    CargarTecnicos();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error: {ex.Message}", false);
            }
        }

        protected void gvTecnicos_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            int id = Convert.ToInt32(gvTecnicos.DataKeys[e.NewEditIndex].Value);
            Tecnico tecnico = tecnicosLogic.Obtener(id);

            if (tecnico != null)
            {
                hdnTecnicoID.Value = tecnico.TecnicoID.ToString();
                txtNombre.Text = tecnico.Nombre;
                txtEspecialidad.Text = tecnico.Especialidad;
            }
        }

        protected void gvTecnicos_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvTecnicos.DataKeys[e.RowIndex].Value);
            bool resultado = tecnicosLogic.Eliminar(id);

            MostrarMensaje(resultado ? "Técnico eliminado" : "Error al eliminar", resultado);

            if (resultado) CargarTecnicos();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            hdnTecnicoID.Value = "0";
            txtNombre.Text = "";
            txtEspecialidad.Text = "";
            lblMensaje.Visible = false;
        }

        private void MostrarMensaje(string mensaje, bool esExito)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = esExito ? "success-message" : "error-message";
            lblMensaje.Visible = true;
        }
    }
}
