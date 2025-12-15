using LOGIN.CapaDatos;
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
    public partial class CP_DetallesR : System.Web.UI.Page
    {
        private CL_DetallesR detallesLogic = new CL_DetallesR();
        private CD_Reparaciones reparacionesDAL = new CD_Reparaciones();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UsuarioID"] == null)
                {
                    Response.Redirect("../Login.aspx");
                }
                CargarReparaciones();
                CargarDetalles();
                txtFechaInicio.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        private void CargarReparaciones()
        {
            DataTable dtReparaciones = reparacionesDAL.ListarReparaciones();
            ddlReparacion.DataSource = dtReparaciones;
            ddlReparacion.DataTextField = "ReparacionID";
            ddlReparacion.DataValueField = "ReparacionID";
            ddlReparacion.DataBind();
            ddlReparacion.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Seleccionar Reparación", "0"));
        }

        private void CargarDetalles()
        {
            try
            {
                DataTable dt = detallesLogic.Listar();
                gvDetalles.DataSource = dt;
                gvDetalles.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al cargar detalles: {ex.Message}", false);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlReparacion.SelectedValue == "0")
                {
                    MostrarMensaje("Debe seleccionar una reparación", false);
                    return;
                }

                if (string.IsNullOrEmpty(txtDescripcion.Text.Trim()))
                {
                    MostrarMensaje("La descripción es obligatoria", false);
                    return;
                }

                DetalleReparacion detalle = new DetalleReparacion
                {
                    DetalleID = Convert.ToInt32(hdnDetalleID.Value),
                    ReparacionID = Convert.ToInt32(ddlReparacion.SelectedValue),
                    Descripcion = txtDescripcion.Text.Trim(),
                    FechaInicio = !string.IsNullOrEmpty(txtFechaInicio.Text) ?
                                 Convert.ToDateTime(txtFechaInicio.Text) : (DateTime?)null,
                    FechaFin = !string.IsNullOrEmpty(txtFechaFin.Text) ?
                              Convert.ToDateTime(txtFechaFin.Text) : (DateTime?)null
                };

                bool resultado;
                if (detalle.DetalleID == 0)
                {
                    resultado = detallesLogic.Insertar(detalle);
                    MostrarMensaje(resultado ? "Detalle creado exitosamente" : "Error al crear detalle", resultado);
                }
                else
                {
                    resultado = detallesLogic.Actualizar(detalle);
                    MostrarMensaje(resultado ? "Detalle actualizado exitosamente" : "Error al actualizar", resultado);
                }

                if (resultado)
                {
                    LimpiarFormulario();
                    CargarDetalles();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error: {ex.Message}", false);
            }
        }

        protected void gvDetalles_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            int id = Convert.ToInt32(gvDetalles.DataKeys[e.NewEditIndex].Value);
            DetalleReparacion detalle = detallesLogic.Obtener(id);

            if (detalle != null)
            {
                hdnDetalleID.Value = detalle.DetalleID.ToString();
                ddlReparacion.SelectedValue = detalle.ReparacionID.ToString();
                txtDescripcion.Text = detalle.Descripcion;
                txtFechaInicio.Text = detalle.FechaInicio?.ToString("yyyy-MM-dd") ?? "";
                txtFechaFin.Text = detalle.FechaFin?.ToString("yyyy-MM-dd") ?? "";
            }
        }

        protected void gvDetalles_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvDetalles.DataKeys[e.RowIndex].Value);
            bool resultado = detallesLogic.Eliminar(id);

            MostrarMensaje(resultado ? "Detalle eliminado" : "Error al eliminar", resultado);

            if (resultado) CargarDetalles();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            hdnDetalleID.Value = "0";
            ddlReparacion.SelectedIndex = 0;
            txtDescripcion.Text = "";
            txtFechaInicio.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtFechaFin.Text = "";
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