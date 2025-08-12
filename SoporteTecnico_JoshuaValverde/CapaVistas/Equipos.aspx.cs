using SoporteTecnico_JoshuaValverde.CapaLogica;
using EquipoEntity = SoporteTecnico_JoshuaValverde.CapaDatos.Equipos;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SoporteTecnico_JoshuaValverde.CapaVistas
{
    public partial class Equipos : System.Web.UI.Page
    {
        private readonly Equipos_BLL bll = new Equipos_BLL();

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
            GridView1.DataSource = bll.ConsultarEquipos();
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

            var modelo = new EquipoEntity
            {
                TipoEquipo = txtTipoEquipo.Text.Trim(),
                Modelo = txtModelo.Text.Trim(),
                UsuarioID = int.Parse(txtUsuarioID.Text.Trim())
            };

            try
            {
                bool enEdicion = (ViewState["ModoEdicion"] != null) && (bool)ViewState["ModoEdicion"];

                if (enEdicion)
                {
                    modelo.EquipoID = int.Parse(hdnEquipoID.Value);
                    bll.ActualizarEquipo(modelo);
                    lblMensaje.CssClass += " exito";
                    lblMensaje.Text = "Equipo actualizado correctamente.";
                    ViewState["ModoEdicion"] = null;
                    btnGuardar.Text = "Guardar";
                }
                else
                {
                    bll.InsertarEquipo(modelo);
                    lblMensaje.CssClass += " exito";
                    lblMensaje.Text = "Equipo agregado correctamente.";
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
                var seleccionado = bll.ObtenerEquipoPorID(id);

                if (seleccionado != null)
                {
                    hdnEquipoID.Value = seleccionado.EquipoID.ToString();
                    txtTipoEquipo.Text = seleccionado.TipoEquipo;
                    txtModelo.Text = seleccionado.Modelo;
                    txtUsuarioID.Text = seleccionado.UsuarioID.ToString();

                    btnGuardar.Text = "Actualizar";
                    ViewState["ModoEdicion"] = true;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                try
                {
                    int id = int.Parse(e.CommandArgument.ToString());
                    bll.EliminarEquipo(id);
                    lblMensaje.CssClass = "mensaje exito";
                    lblMensaje.Text = "Equipo eliminado.";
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
            if (string.IsNullOrWhiteSpace(txtTipoEquipo.Text))
            {
                lblMensaje.Text = "El campo Tipo de Equipo es obligatorio.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                lblMensaje.Text = "El campo Modelo es obligatorio.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtUsuarioID.Text))
            {
                lblMensaje.Text = "El campo ID Usuario es obligatorio.";
                return false;
            }

            int usuarioId;
            if (!int.TryParse(txtUsuarioID.Text.Trim(), out usuarioId) || usuarioId <= 0)
            {
                lblMensaje.Text = "El campo ID Usuario debe ser un número válido mayor que 0.";
                return false;
            }

            var usuariosBll = new Usuarios_BLL();
            var usuario = usuariosBll.ObtenerUsuarioPorID(usuarioId);
            if (usuario == null)
            {
                lblMensaje.Text = $"No existe un usuario con ID {usuarioId}.";
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            hdnEquipoID.Value = string.Empty;
            txtTipoEquipo.Text = "";
            txtModelo.Text = "";
            txtUsuarioID.Text = "";
            btnGuardar.Text = "Guardar";
            ViewState["ModoEdicion"] = null;
        }
    }
}
