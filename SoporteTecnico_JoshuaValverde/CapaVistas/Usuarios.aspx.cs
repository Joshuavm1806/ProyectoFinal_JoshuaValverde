using SoporteTecnico_JoshuaValverde.CapaLogica;
using UsuarioEntity = SoporteTecnico_JoshuaValverde.CapaDatos.Usuarios;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;

namespace SoporteTecnico_JoshuaValverde.CapaVistas
{
    public partial class Usuarios : System.Web.UI.Page
    {
        private readonly Usuarios_BLL bll = new Usuarios_BLL();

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
            GridView1.DataSource = bll.ConsultarUsuarios();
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

            UsuarioEntity modelo = new UsuarioEntity();
            modelo.Nombre = txtNombre.Text.Trim();
            modelo.CorreoElectronico = txtCorreo.Text.Trim();
            modelo.Telefono = txtTelefono.Text.Trim();

            try
            {
                bool enEdicion = (ViewState["ModoEdicion"] != null) && (bool)ViewState["ModoEdicion"];

                if (enEdicion)
                {
                    modelo.UsuarioID = int.Parse(hdnUsuarioID.Value);
                    bll.ActualizarUsuario(modelo);
                    lblMensaje.CssClass += " exito";
                    lblMensaje.Text = "Usuario actualizado correctamente.";
                    ViewState["ModoEdicion"] = null;
                    btnGuardar.Text = "Guardar";
                }
                else
                {
                    bll.InsertarUsuario(modelo);
                    lblMensaje.CssClass += " exito";
                    lblMensaje.Text = "Usuario agregado correctamente.";
                }

                CargarGrid();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                lblMensaje.CssClass += " error";
                lblMensaje.Text = "Error: " + ex.Message;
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
                var seleccionado = bll.ObtenerUsuarioPorID(id);

                if (seleccionado != null)
                {
                    hdnUsuarioID.Value = seleccionado.UsuarioID.ToString();
                    txtNombre.Text = seleccionado.Nombre;
                    txtCorreo.Text = seleccionado.CorreoElectronico;
                    txtTelefono.Text = seleccionado.Telefono;

                    btnGuardar.Text = "Actualizar";
                    ViewState["ModoEdicion"] = true;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                try
                {
                    int id = int.Parse(e.CommandArgument.ToString());
                    bll.EliminarUsuario(id);
                    lblMensaje.CssClass = "mensaje exito";
                    lblMensaje.Text = "Usuario eliminado.";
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
            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                lblMensaje.Text = "El campo Correo Electrónico es obligatorio.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                lblMensaje.Text = "El campo Teléfono es obligatorio.";
                return false;
            }
            string patronCorreo = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(txtCorreo.Text.Trim(), patronCorreo))
            {
                lblMensaje.Text = "El correo electrónico no tiene un formato válido.";
                lblMensaje.CssClass = "mensaje error";
                return false;
            }
            return true;
        }

        private void LimpiarFormulario()
        {
            hdnUsuarioID.Value = string.Empty;
            txtNombre.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            btnGuardar.Text = "Guardar";
            ViewState["ModoEdicion"] = null;
        }
    }
}
