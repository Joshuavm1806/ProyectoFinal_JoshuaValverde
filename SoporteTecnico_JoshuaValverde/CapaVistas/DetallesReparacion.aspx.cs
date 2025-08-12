using SoporteTecnico_JoshuaValverde.CapaLogica;
using DetalleEntity = SoporteTecnico_JoshuaValverde.CapaDatos.DetallesReparacion;
using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SoporteTecnico_JoshuaValverde.CapaVistas
{
    public partial class DetallesReparacion : System.Web.UI.Page
    {
        private readonly DetallesReparacion_BLL bll = new DetallesReparacion_BLL();
        private readonly Reparaciones_BLL reparacionesBll = new Reparaciones_BLL();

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
            GridView1.DataSource = bll.ConsultarDetallesReparacion();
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

            var modelo = new DetalleEntity
            {
                ReparacionID = int.Parse(txtReparacionID.Text.Trim()),
                Descripcion = txtDescripcion.Text.Trim()
            };

            DateTime fechaInicio;
            DateTime.TryParseExact(txtFechaInicio.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaInicio);
            modelo.FechaInicio = fechaInicio;

            if (!string.IsNullOrWhiteSpace(txtFechaFin.Text))
            {
                DateTime fechaFin;
                DateTime.TryParseExact(txtFechaFin.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaFin);
                modelo.FechaFin = fechaFin;
            }

            try
            {
                bool enEdicion = (ViewState["ModoEdicion"] != null) && (bool)ViewState["ModoEdicion"];

                if (enEdicion)
                {
                    modelo.DetalleID = int.Parse(hdnDetalleID.Value);
                    bll.ActualizarDetalleReparacion(modelo);
                    lblMensaje.CssClass += " exito";
                    lblMensaje.Text = "Detalle de reparación actualizado correctamente.";
                    ViewState["ModoEdicion"] = null;
                    btnGuardar.Text = "Guardar";
                }
                else
                {
                    bll.InsertarDetalleReparacion(modelo);
                    lblMensaje.CssClass += " exito";
                    lblMensaje.Text = "Detalle de reparación agregado correctamente.";
                }

                CargarGrid();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                lblMensaje.CssClass += " error";
                lblMensaje.Text = "Error al guardar: " + ex.Message;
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
                var seleccionado = bll.ObtenerDetalleReparacionPorID(id);

                if (seleccionado != null)
                {
                    hdnDetalleID.Value = seleccionado.DetalleID.ToString();
                    txtReparacionID.Text = seleccionado.ReparacionID.ToString();
                    txtDescripcion.Text = seleccionado.Descripcion;
                    txtFechaInicio.Text = seleccionado.FechaInicio.ToString("yyyy-MM-dd");
                    txtFechaFin.Text = seleccionado.FechaFin.HasValue ? seleccionado.FechaFin.Value.ToString("yyyy-MM-dd") : "";

                    btnGuardar.Text = "Actualizar";
                    ViewState["ModoEdicion"] = true;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                try
                {
                    int id = int.Parse(e.CommandArgument.ToString());
                    bll.EliminarDetalleReparacion(id);
                    lblMensaje.CssClass = "mensaje exito";
                    lblMensaje.Text = "Detalle de reparación eliminado.";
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
            if (string.IsNullOrWhiteSpace(txtReparacionID.Text))
            {
                lblMensaje.Text = "El campo ID Reparación es obligatorio.";
                return false;
            }
            int reparacionId;
            if (!int.TryParse(txtReparacionID.Text.Trim(), out reparacionId) || reparacionId <= 0)
            {
                lblMensaje.Text = "El campo ID Reparación debe ser un número válido mayor que 0.";
                return false;
            }
            if (reparacionesBll.ObtenerReparacionPorID(reparacionId) == null)
            {
                lblMensaje.Text = $"No existe una reparación con ID {reparacionId}.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                lblMensaje.Text = "La descripción es obligatoria.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFechaInicio.Text))
            {
                lblMensaje.Text = "La fecha de inicio es obligatoria.";
                return false;
            }
            DateTime fInicio;
            if (!DateTime.TryParseExact(txtFechaInicio.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fInicio))
            {
                lblMensaje.Text = "La fecha de inicio no es válida.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtFechaFin.Text))
            {
                DateTime fFin;
                if (!DateTime.TryParseExact(txtFechaFin.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fFin))
                {
                    lblMensaje.Text = "La fecha de fin no es válida.";
                    return false;
                }
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            hdnDetalleID.Value = string.Empty;
            txtReparacionID.Text = "";
            txtDescripcion.Text = "";
            txtFechaInicio.Text = "";
            txtFechaFin.Text = "";
            btnGuardar.Text = "Guardar";
            ViewState["ModoEdicion"] = null;
        }
    }
}
