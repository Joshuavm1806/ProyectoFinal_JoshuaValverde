using SoporteTecnico_JoshuaValverde.CapaLogica;
using TecnicoEntity = SoporteTecnico_JoshuaValverde.CapaDatos.Tecnicos;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SoporteTecnico_JoshuaValverde.CapaVistas
{
    public partial class Tecnicos : System.Web.UI.Page
    {
        private readonly Tecnicos_BLL bll = new Tecnicos_BLL();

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
            GridView1.DataSource = bll.ConsultarTecnicos();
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

            var modelo = new TecnicoEntity
            {
                Nombre = txtNombre.Text.Trim(),
                Especialidad = txtEspecialidad.Text.Trim()
            };

            try
            {
                bool enEdicion = (ViewState["ModoEdicion"] != null) && (bool)ViewState["ModoEdicion"];

                if (enEdicion)
                {
                    modelo.TecnicoID = int.Parse(hdnTecnicoID.Value);
                    bll.ActualizarTecnico(modelo);
                    lblMensaje.CssClass += " exito";
                    lblMensaje.Text = "Técnico actualizado correctamente.";
                    ViewState["ModoEdicion"] = null;
                    btnGuardar.Text = "Guardar";
                }
                else
                {
                    bll.InsertarTecnico(modelo);
                    lblMensaje.CssClass += " exito";
                    lblMensaje.Text = "Técnico agregado correctamente.";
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
                var seleccionado = bll.ObtenerTecnicoPorID(id);

                if (seleccionado != null)
                {
                    hdnTecnicoID.Value = seleccionado.TecnicoID.ToString();
                    txtNombre.Text = seleccionado.Nombre;
                    txtEspecialidad.Text = seleccionado.Especialidad;

                    btnGuardar.Text = "Actualizar";
                    ViewState["ModoEdicion"] = true;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                try
                {
                    int id = int.Parse(e.CommandArgument.ToString());
                    bll.EliminarTecnico(id);
                    lblMensaje.CssClass = "mensaje exito";
                    lblMensaje.Text = "Técnico eliminado.";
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
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                lblMensaje.Text = "El campo Nombre es obligatorio.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                lblMensaje.Text = "El campo Especialidad es obligatorio.";
                return false;
            }
            return true;
        }

        private void LimpiarFormulario()
        {
            hdnTecnicoID.Value = string.Empty;
            txtNombre.Text = "";
            txtEspecialidad.Text = "";
            btnGuardar.Text = "Guardar";
            ViewState["ModoEdicion"] = null;
        }
    }
}
