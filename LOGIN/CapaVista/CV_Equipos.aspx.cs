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
    public partial class CP_Equipos : System.Web.UI.Page
    {
        private CL_Equipos equiposLogic = new CL_Equipos();
        private CD_Usuario usuariosDAL = new CD_Usuario();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UsuarioID"] == null)
                {
                    Response.Redirect("../Login.aspx");
                }
                CargarUsuarios();
                CargarEquipos();
            }
        }

        private void CargarUsuarios()
        {
            DataTable dtUsuarios = usuariosDAL.ListarUsuarios();
            ddlUsuario.DataSource = dtUsuarios;
            ddlUsuario.DataTextField = "Nombre";
            ddlUsuario.DataValueField = "UsuarioID";
            ddlUsuario.DataBind();
            ddlUsuario.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Seleccionar Usuario", "0"));
        }

        private void CargarEquipos()
        {
            try
            {
                DataTable dt = equiposLogic.Listar();

                // Obtener nombres de usuarios para mostrar en lugar de ID
                DataTable dtUsuarios = usuariosDAL.ListarUsuarios();

                if (!dt.Columns.Contains("UsuarioNombre"))
                {
                    dt.Columns.Add("UsuarioNombre", typeof(string));
                }

                foreach (DataRow row in dt.Rows)
                {
                    int usuarioID = Convert.ToInt32(row["UsuarioID"]);
                    DataRow[] usuarioRows = dtUsuarios.Select($"UsuarioID = {usuarioID}");
                    if (usuarioRows.Length > 0)
                    {
                        row["UsuarioNombre"] = usuarioRows[0]["Nombre"].ToString();
                    }
                    else
                    {
                        row["UsuarioNombre"] = "N/A";
                    }
                }

                gvEquipos.DataSource = dt;
                gvEquipos.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al cargar equipos: {ex.Message}", false);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlUsuario.SelectedValue == "0")
                {
                    MostrarMensaje("Debe seleccionar un usuario", false);
                    return;
                }

                Equipo equipo = new Equipo
                {
                    EquipoID = Convert.ToInt32(hdnEquipoID.Value),
                    TipoEquipo = txtTipoEquipo.Text.Trim(),
                    Modelo = txtModelo.Text.Trim(),
                    UsuarioID = Convert.ToInt32(ddlUsuario.SelectedValue)
                };

                bool resultado;
                if (equipo.EquipoID == 0)
                {
                    resultado = equiposLogic.Insertar(equipo);
                    MostrarMensaje(resultado ? "Equipo creado exitosamente" : "Error al crear equipo", resultado);
                }
                else
                {
                    resultado = equiposLogic.Actualizar(equipo);
                    MostrarMensaje(resultado ? "Equipo actualizado exitosamente" : "Error al actualizar", resultado);
                }

                if (resultado)
                {
                    LimpiarFormulario();
                    CargarEquipos();
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error: {ex.Message}", false);
            }
        }

        protected void gvEquipos_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            int id = Convert.ToInt32(gvEquipos.DataKeys[e.NewEditIndex].Value);
            Equipo equipo = equiposLogic.Obtener(id);

            if (equipo != null)
            {
                hdnEquipoID.Value = equipo.EquipoID.ToString();
                txtTipoEquipo.Text = equipo.TipoEquipo;
                txtModelo.Text = equipo.Modelo;
                ddlUsuario.SelectedValue = equipo.UsuarioID.ToString();
            }
        }

        protected void gvEquipos_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvEquipos.DataKeys[e.RowIndex].Value);
            bool resultado = equiposLogic.Eliminar(id);

            MostrarMensaje(resultado ? "Equipo eliminado" : "Error al eliminar", resultado);

            if (resultado) CargarEquipos();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            hdnEquipoID.Value = "0";
            txtTipoEquipo.Text = "";
            txtModelo.Text = "";
            ddlUsuario.SelectedIndex = 0;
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