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
    public partial class Asignaciones : System.Web.UI.Page
    {
        private CL_Asignaciones asignacionesLogic = new CL_Asignaciones();
        private CD_Reparaciones reparacionesDAL = new CD_Reparaciones();
        private CD_Tecnicos tecnicosDAL = new CD_Tecnicos();
        private CD_Equipos equiposDAL = new CD_Equipos();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UsuarioID"] == null)
                {
                    Response.Redirect("../Login.aspx");
                }
                CargarReparaciones();
                CargarTecnicos();
                CargarAsignaciones();
                txtFechaAsignacion.Text = DateTime.Now.ToString("yyyy-MM-dd");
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

        private void CargarTecnicos()
        {
            DataTable dtTecnicos = tecnicosDAL.ListarTecnicos();
            ddlTecnico.DataSource = dtTecnicos;
            ddlTecnico.DataTextField = "Nombre";
            ddlTecnico.DataValueField = "TecnicoID";
            ddlTecnico.DataBind();
            ddlTecnico.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Seleccionar Técnico", "0"));
        }

        private void CargarAsignaciones()
        {
            try
            {
                DataTable dt = asignacionesLogic.Listar();
                gvAsignaciones.DataSource = dt;
                gvAsignaciones.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al cargar asignaciones: {ex.Message}", false);
            }
        }

        protected void ddlReparacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlReparacion.SelectedValue != "0")
            {
                int reparacionID = Convert.ToInt32(ddlReparacion.SelectedValue);
                MostrarInfoReparacion(reparacionID);
                infoReparacion.Style["display"] = "block";
            }
            else
            {
                infoReparacion.Style["display"] = "none";
            }
        }

        private void MostrarInfoReparacion(int reparacionID)
        {
            try
            {
                Reparacion reparacion = reparacionesDAL.ObtenerReparacion(reparacionID);
                if (reparacion != null)
                {
                    Equipo equipo = equiposDAL.ObtenerEquipo(reparacion.EquipoID);
                    if (equipo != null)
                    {
                        lblEquipoInfo.InnerText = $"{equipo.TipoEquipo} - {equipo.Modelo}";
                    }
                    else
                    {
                        lblEquipoInfo.InnerText = "N/A";
                    }

                    lblFechaSolicitud.InnerText = reparacion.FechaSolicitud.ToString("dd/MM/yyyy");
                    lblEstado.InnerText = reparacion.Estado;
                }
            }
            catch (Exception)
            {
                // Ocultar info si hay error
                infoReparacion.Style["display"] = "none";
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

                if (ddlTecnico.SelectedValue == "0")
                {
                    MostrarMensaje("Debe seleccionar un técnico", false);
                    return;
                }

                Asignacion asignacion = new Asignacion
                {
                    AsignacionID = Convert.ToInt32(hdnAsignacionID.Value),
                    ReparacionID = Convert.ToInt32(ddlReparacion.SelectedValue),
                    TecnicoID = Convert.ToInt32(ddlTecnico.SelectedValue),
                    FechaAsignacion = Convert.ToDateTime(txtFechaAsignacion.Text)
                };

                bool resultado;
                if (asignacion.AsignacionID == 0)
                {
                    resultado = asignacionesLogic.Insertar(asignacion);
                    MostrarMensaje(resultado ? "Asignación creada exitosamente" : "Error al crear asignación", resultado);
                }
                else
                {
                    resultado = asignacionesLogic.Actualizar(asignacion);
                    MostrarMensaje(resultado ? "Asignación actualizada exitosamente" : "Error al actualizar", resultado);
                }

                if (resultado)
                {
                    LimpiarFormulario();
                    CargarAsignaciones();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error: {ex.Message}", false);
            }
        }

        protected void gvAsignaciones_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            int id = Convert.ToInt32(gvAsignaciones.DataKeys[e.NewEditIndex].Value);
            Asignacion asignacion = asignacionesLogic.Obtener(id);

            if (asignacion != null)
            {
                hdnAsignacionID.Value = asignacion.AsignacionID.ToString();
                ddlReparacion.SelectedValue = asignacion.ReparacionID.ToString();
                ddlTecnico.SelectedValue = asignacion.TecnicoID.ToString();
                txtFechaAsignacion.Text = asignacion.FechaAsignacion.ToString("yyyy-MM-dd");

                // Mostrar info de la reparación
                MostrarInfoReparacion(asignacion.ReparacionID);
                infoReparacion.Style["display"] = "block";
            }
        }

        protected void gvAsignaciones_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvAsignaciones.DataKeys[e.RowIndex].Value);
            bool resultado = asignacionesLogic.Eliminar(id);

            MostrarMensaje(resultado ? "Asignación eliminada" : "Error al eliminar", resultado);

            if (resultado) CargarAsignaciones();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            hdnAsignacionID.Value = "0";
            ddlReparacion.SelectedIndex = 0;
            ddlTecnico.SelectedIndex = 0;
            txtFechaAsignacion.Text = DateTime.Now.ToString("yyyy-MM-dd");
            infoReparacion.Style["display"] = "none";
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