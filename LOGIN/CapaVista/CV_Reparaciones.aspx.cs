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
    public partial class CP_Reparaciones : System.Web.UI.Page
    {
        private CL_Reparaciones reparacionesLogic = new CL_Reparaciones();
        private CD_Equipos equiposDAL = new CD_Equipos();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UsuarioID"] == null)
                {
                    Response.Redirect("../Login.aspx");
                }
                CargarEquipos();
                CargarReparaciones();
                txtFechaSolicitud.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        private void CargarEquipos()
        {
            DataTable dtEquipos = equiposDAL.ListarEquipos();
            ddlEquipo.DataSource = dtEquipos;
            ddlEquipo.DataTextField = "Modelo";
            ddlEquipo.DataValueField = "EquipoID";
            ddlEquipo.DataBind();
            ddlEquipo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Seleccionar Equipo", "0"));
        }

        private void CargarReparaciones()
        {
            try
            {
                DataTable dt = reparacionesLogic.Listar();
                DataTable dtEquipos = equiposDAL.ListarEquipos();

                if (!dt.Columns.Contains("EquipoInfo"))
                {
                    dt.Columns.Add("EquipoInfo", typeof(string));
                }

                foreach (DataRow row in dt.Rows)
                {
                    int equipoID = Convert.ToInt32(row["EquipoID"]);
                    DataRow[] equipoRows = dtEquipos.Select($"EquipoID = {equipoID}");
                    if (equipoRows.Length > 0)
                    {
                        row["EquipoInfo"] = $"{equipoRows[0]["TipoEquipo"]} - {equipoRows[0]["Modelo"]}";
                    }
                    else
                    {
                        row["EquipoInfo"] = "N/A";
                    }
                }

                gvReparaciones.DataSource = dt;
                gvReparaciones.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al cargar reparaciones: {ex.Message}", false);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlEquipo.SelectedValue == "0")
                {
                    MostrarMensaje("Debe seleccionar un equipo", false);
                    return;
                }

                Reparacion reparacion = new Reparacion
                {
                    ReparacionID = Convert.ToInt32(hdnReparacionID.Value),
                    EquipoID = Convert.ToInt32(ddlEquipo.SelectedValue),
                    FechaSolicitud = Convert.ToDateTime(txtFechaSolicitud.Text),
                    Estado = ddlEstado.SelectedValue
                };

                bool resultado;
                if (reparacion.ReparacionID == 0)
                {
                    resultado = reparacionesLogic.Insertar(reparacion);
                    MostrarMensaje(resultado ? "Reparación creada exitosamente" : "Error al crear reparación", resultado);
                }
                else
                {
                    resultado = reparacionesLogic.Actualizar(reparacion);
                    MostrarMensaje(resultado ? "Reparación actualizada exitosamente" : "Error al actualizar", resultado);
                }

                if (resultado)
                {
                    LimpiarFormulario();
                    CargarReparaciones();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error: {ex.Message}", false);
            }
        }

        protected void gvReparaciones_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            int id = Convert.ToInt32(gvReparaciones.DataKeys[e.NewEditIndex].Value);
            Reparacion reparacion = reparacionesLogic.Obtener(id);

            if (reparacion != null)
            {
                hdnReparacionID.Value = reparacion.ReparacionID.ToString();
                ddlEquipo.SelectedValue = reparacion.EquipoID.ToString();
                txtFechaSolicitud.Text = reparacion.FechaSolicitud.ToString("yyyy-MM-dd");
                ddlEstado.SelectedValue = reparacion.Estado;
            }
        }

        protected void gvReparaciones_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvReparaciones.DataKeys[e.RowIndex].Value);
            bool resultado = reparacionesLogic.Eliminar(id);

            MostrarMensaje(resultado ? "Reparación eliminada" : "Error al eliminar", resultado);

            if (resultado) CargarReparaciones();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            hdnReparacionID.Value = "0";
            ddlEquipo.SelectedIndex = 0;
            txtFechaSolicitud.Text = DateTime.Now.ToString("yyyy-MM-dd");
            ddlEstado.SelectedIndex = 0;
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