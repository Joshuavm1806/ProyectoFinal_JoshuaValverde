using SoporteTecnico_JoshuaValverde.CapaLogica;
using ReparacionEntity = SoporteTecnico_JoshuaValverde.CapaDatos.Reparaciones;
using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SoporteTecnico_JoshuaValverde.CapaVistas
{
    public partial class Reparaciones : System.Web.UI.Page
    {
        private readonly Reparaciones_BLL bll = new Reparaciones_BLL();
        private readonly Equipos_BLL equiposBll = new Equipos_BLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioSistemaID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                CargarGrid();
                btnGuardar.Text = "Guardar";
                ViewState["ModoEdicion"] = null;
            }
        }

        private void CargarGrid()
        {
            GridView1.DataSource = bll.ConsultarReparaciones();
            GridView1.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.CssClass = "mensaje";

            if (!ValidarCampos())
            {
                lblMensaje.CssClass += " error";
                return;
            }

            var modelo = new ReparacionEntity();

            modelo.EquipoID = int.Parse(txtEquipoID.Text.Trim());

            DateTime fecha;
            DateTime.TryParseExact(txtFechaSolicitud.Text.Trim(), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha);
            modelo.FechaSolicitud = fecha;

            modelo.Estado = ddlEstado.SelectedValue;

            try
            {
                bool enEdicion = (ViewState["ModoEdicion"] != null) && (bool)ViewState["ModoEdicion"];

                if (enEdicion)
                {
                    modelo.ReparacionID = int.Parse(hdnReparacionID.Value);
                    bll.ActualizarReparacion(modelo);
                    lblMensaje.CssClass += " exito";
                    lblMensaje.Text = "Reparación actualizada correctamente.";
                    ViewState["ModoEdicion"] = null;
                    btnGuardar.Text = "Guardar";
                }
                else
                {
                    bll.InsertarReparacion(modelo);
                    lblMensaje.CssClass += " exito";
                    lblMensaje.Text = "Reparación agregada correctamente.";
                }

                CargarGrid();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                lblMensaje.CssClass += " error";
                lblMensaje.Text = ex.Message;
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = "";
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                int id = int.Parse(e.CommandArgument.ToString());
                var seleccionado = bll.ObtenerReparacionPorID(id);

                if (seleccionado != null)
                {
                    hdnReparacionID.Value = seleccionado.ReparacionID.ToString();
                    txtEquipoID.Text = seleccionado.EquipoID.ToString();
                    txtFechaSolicitud.Text = seleccionado.FechaSolicitud.ToString("yyyy-MM-dd");

                    if (ddlEstado.Items.FindByValue(seleccionado.Estado) != null)
                        ddlEstado.SelectedValue = seleccionado.Estado;
                    else
                        ddlEstado.SelectedIndex = 0;

                    btnGuardar.Text = "Actualizar";
                    ViewState["ModoEdicion"] = true;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                try
                {
                    int id = int.Parse(e.CommandArgument.ToString());
                    bll.EliminarReparacion(id);
                    lblMensaje.CssClass = "mensaje exito";
                    lblMensaje.Text = "Reparación eliminada.";
                }
                catch (Exception ex)
                {
                    lblMensaje.CssClass = "mensaje error";
                    lblMensaje.Text = ex.Message;
                }

                CargarGrid();
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtEquipoID.Text))
            {
                lblMensaje.Text = "El campo ID Equipo es obligatorio.";
                return false;
            }
            int equipoId;
            if (!int.TryParse(txtEquipoID.Text.Trim(), out equipoId) || equipoId <= 0)
            {
                lblMensaje.Text = "El campo ID Equipo debe ser un número válido mayor que 0.";
                return false;
            }
            if (equiposBll.ObtenerEquipoPorID(equipoId) == null)
            {
                lblMensaje.Text = $"No existe un equipo con ID {equipoId}.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFechaSolicitud.Text))
            {
                lblMensaje.Text = "La fecha de solicitud es obligatoria.";
                return false;
            }
            DateTime f;
            if (!DateTime.TryParseExact(txtFechaSolicitud.Text.Trim(), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out f))
            {
                lblMensaje.Text = "La fecha de solicitud no es válida.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(ddlEstado.SelectedValue))
            {
                lblMensaje.Text = "Debe seleccionar un estado.";
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            hdnReparacionID.Value = string.Empty;
            txtEquipoID.Text = "";
            txtFechaSolicitud.Text = "";
            ddlEstado.SelectedIndex = 0;
            btnGuardar.Text = "Guardar";
            ViewState["ModoEdicion"] = null;
        }
    }
}
