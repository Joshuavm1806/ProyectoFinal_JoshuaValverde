using SoporteTecnico_JoshuaValverde.CapaLogica;
using AsignacionEntity = SoporteTecnico_JoshuaValverde.CapaDatos.Asignaciones;
using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SoporteTecnico_JoshuaValverde.CapaVistas
{
    public partial class Asignaciones : System.Web.UI.Page
    {
        private readonly Asignaciones_BLL bll = new Asignaciones_BLL();
        private readonly Reparaciones_BLL reparacionesBll = new Reparaciones_BLL();
        private readonly Tecnicos_BLL tecnicosBll = new Tecnicos_BLL();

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
            GridView1.DataSource = bll.ConsultarAsignaciones();
            GridView1.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos())
                    return;

                AsignacionEntity modelo = new AsignacionEntity();
                modelo.ReparacionID = int.Parse(txtReparacionID.Text.Trim());
                modelo.TecnicoID = int.Parse(txtTecnicoID.Text.Trim());
                DateTime fecha;
                DateTime.TryParseExact(txtFechaAsignacion.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha);
                modelo.FechaAsignacion = fecha;

                bool enEdicion = (ViewState["ModoEdicion"] != null) && (bool)ViewState["ModoEdicion"];

                if (!enEdicion)
                {
                    bll.InsertarAsignacion(modelo);
                    lblMensaje.Text = "Asignación creada correctamente.";
                    lblMensaje.CssClass = "mensaje exito";
                }
                else
                {
                    modelo.AsignacionID = int.Parse(hdnAsignacionID.Value);
                    bll.ActualizarAsignacion(modelo);
                    lblMensaje.Text = "Asignación actualizada correctamente.";
                    lblMensaje.CssClass = "mensaje exito";
                    ViewState["ModoEdicion"] = null;
                    btnGuardar.Text = "Guardar";
                }

                LimpiarFormulario();
                CargarGrid();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
                lblMensaje.CssClass = "mensaje error";
            }
        }


        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                int id = int.Parse(e.CommandArgument.ToString());
                var seleccionado = bll.ObtenerAsignacionPorID(id);
                if (seleccionado != null)
                {
                    hdnAsignacionID.Value = seleccionado.AsignacionID.ToString();
                    txtReparacionID.Text = seleccionado.ReparacionID.ToString();
                    txtTecnicoID.Text = seleccionado.TecnicoID.ToString();
                    txtFechaAsignacion.Text = seleccionado.FechaAsignacion.ToString("yyyy-MM-dd");
                    btnGuardar.Text = "Actualizar";
                    ViewState["ModoEdicion"] = true;
                }
            }

            else if (e.CommandName == "Eliminar")
            {
                try
                {
                    int id = int.Parse(e.CommandArgument.ToString());
                    bll.EliminarAsignacion(id);
                    lblMensaje.Text = "Asignación eliminada.";
                    lblMensaje.CssClass = "mensaje exito";
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = ex.Message;
                    lblMensaje.CssClass = "mensaje error";
                }

                CargarGrid();
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = "";
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtReparacionID.Text))
            {
                lblMensaje.Text = "El campo ID Reparación es obligatorio.";
                lblMensaje.CssClass = "mensaje error";
                return false;
            }
            int reparacionId;
            if (!int.TryParse(txtReparacionID.Text.Trim(), out reparacionId) || reparacionId <= 0)
            {
                lblMensaje.Text = "El campo ID Reparación debe ser un número válido mayor que 0.";
                lblMensaje.CssClass = "mensaje error";
                return false;
            }
            if (reparacionesBll.ObtenerReparacionPorID(reparacionId) == null)
            {
                lblMensaje.Text = $"No existe una reparación con ID {reparacionId}.";
                lblMensaje.CssClass = "mensaje error";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTecnicoID.Text))
            {
                lblMensaje.Text = "El campo ID Técnico es obligatorio.";
                lblMensaje.CssClass = "mensaje error";
                return false;
            }
            int tecnicoId;
            if (!int.TryParse(txtTecnicoID.Text.Trim(), out tecnicoId) || tecnicoId <= 0)
            {
                lblMensaje.Text = "El campo ID Técnico debe ser un número válido mayor que 0.";
                lblMensaje.CssClass = "mensaje error";
                return false;
            }
            if (tecnicosBll.ObtenerTecnicoPorID(tecnicoId) == null)
            {
                lblMensaje.Text = $"No existe un técnico con ID {tecnicoId}.";
                lblMensaje.CssClass = "mensaje error";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFechaAsignacion.Text))
            {
                lblMensaje.Text = "La fecha de asignación es obligatoria.";
                lblMensaje.CssClass = "mensaje error";
                return false;
            }
            DateTime f;
            if (!DateTime.TryParseExact(txtFechaAsignacion.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out f))
            {
                lblMensaje.Text = "La fecha de asignación no es válida.";
                lblMensaje.CssClass = "mensaje error";
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            hdnAsignacionID.Value = string.Empty;
            txtReparacionID.Text = "";
            txtTecnicoID.Text = "";
            txtFechaAsignacion.Text = "";
            btnGuardar.Text = "Guardar";
            ViewState["ModoEdicion"] = null;
        }

    }
}
