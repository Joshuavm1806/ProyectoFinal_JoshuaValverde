using System;
using System.Data.SqlClient;
using System.Web.UI;
using SoporteTecnico_JoshuaValverde.CapaLogica;

namespace SoporteTecnico_JoshuaValverde.CapaVistas
{
    public partial class Login : System.Web.UI.Page
    {
        private readonly UsuariosSistema_BLL usuSisBll = new UsuariosSistema_BLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["ModoRegistro"] = false;
                AplicarModo();
                ToggleCamposPorTipo();
            }
        }

        private void AplicarModo()
        {
            bool registro = (ViewState["ModoRegistro"] != null) && (bool)ViewState["ModoRegistro"];

            if (registro)
            {
                litTitulo.Text = "Crear usuario";
                btnIngresar.Text = "Crear usuario";
                btnIngresar.CssClass = "btn-guardar btn-registrar";
                lnkToggleModo.Text = "¿Ya tienes cuenta? Inicia sesión";
                pnlRegistroExtra.Visible = true;
            }
            else
            {
                litTitulo.Text = "Iniciar sesión";
                btnIngresar.Text = "Ingresar";
                btnIngresar.CssClass = "btn-guardar";
                lnkToggleModo.Text = "¿No tienes cuenta? Crear una";
                pnlRegistroExtra.Visible = false;
            }
        }

        protected void lnkToggleModo_OnClick(object sender, EventArgs e)
        {
            bool registro = (ViewState["ModoRegistro"] != null) && (bool)ViewState["ModoRegistro"];
            ViewState["ModoRegistro"] = !registro;

            lblMensaje.Text = "";
            txtTecnicoID.Text = "";
            txtUsuarioID.Text = "";
            ddlTipoCuenta.ClearSelection();
            txtContrasena.Text = "";

            AplicarModo();
            ToggleCamposPorTipo();
        }

        protected void ddlTipoCuenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleCamposPorTipo();
        }

        private void ToggleCamposPorTipo()
        {
            bool registro = (ViewState["ModoRegistro"] != null) && (bool)ViewState["ModoRegistro"];

            if (!registro)
            {
                grpTecnicoID.Visible = false;
                grpUsuarioID.Visible = false;
                return;
            }

            string tipo = ddlTipoCuenta.SelectedValue;

            grpTecnicoID.Visible = (tipo == "Tecnico");
            grpUsuarioID.Visible = (tipo == "Usuario");

            if (tipo == "Tecnico") txtUsuarioID.Text = "";
            if (tipo == "Usuario") txtTecnicoID.Text = "";
        }

        private bool ValidarCampos(bool registro)
        {
            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                lblMensaje.Text = "El correo es obligatorio.";
                lblMensaje.CssClass = "mensaje error";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                lblMensaje.Text = "La contraseña es obligatoria.";
                lblMensaje.CssClass = "mensaje error";
                return false;
            }

            if (registro)
            {
                if (string.IsNullOrWhiteSpace(ddlTipoCuenta.SelectedValue))
                {
                    lblMensaje.Text = "Debe seleccionar el tipo de cuenta (Técnico o Usuario).";
                    lblMensaje.CssClass = "mensaje error";
                    return false;
                }

                if (ddlTipoCuenta.SelectedValue == "Tecnico")
                {
                    int tId;
                    if (!int.TryParse(txtTecnicoID.Text.Trim(), out tId) || tId <= 0)
                    {
                        lblMensaje.Text = "Debe indicar un ID de Técnico válido.";
                        lblMensaje.CssClass = "mensaje error";
                        return false;
                    }
                }
                else if (ddlTipoCuenta.SelectedValue == "Usuario")
                {
                    int uId;
                    if (!int.TryParse(txtUsuarioID.Text.Trim(), out uId) || uId <= 0)
                    {
                        lblMensaje.Text = "Debe indicar un ID de Usuario válido.";
                        lblMensaje.CssClass = "mensaje error";
                        return false;
                    }
                }
            }

            return true;
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            bool registro = (ViewState["ModoRegistro"] != null) && (bool)ViewState["ModoRegistro"];

            if (!ValidarCampos(registro))
                return;

            if (registro)
            {
                int? tecnicoId = null;
                int? usuarioId = null;

                if (ddlTipoCuenta.SelectedValue == "Tecnico")
                    tecnicoId = int.Parse(txtTecnicoID.Text.Trim());
                else if (ddlTipoCuenta.SelectedValue == "Usuario")
                    usuarioId = int.Parse(txtUsuarioID.Text.Trim());

                try
                {
                    int nuevoId = usuSisBll.InsertarUsuarioSistema(
                        txtCorreo.Text.Trim(),
                        txtContrasena.Text.Trim(),
                        ddlTipoCuenta.SelectedValue,
                        tecnicoId,
                        usuarioId
                    );

                    if (nuevoId <= 0)
                    {
                        lblMensaje.Text = "No se pudo crear el usuario del sistema.";
                        lblMensaje.CssClass = "mensaje error";
                        return;
                    }

                    lblMensaje.Text = "Cuenta creada exitosamente. Ahora puedes iniciar sesión.";
                    lblMensaje.CssClass = "mensaje exito";

                    ViewState["ModoRegistro"] = false;
                    AplicarModo();
                    ToggleCamposPorTipo();

                    txtContrasena.Text = "";
                    txtTecnicoID.Text = "";
                    txtUsuarioID.Text = "";
                    ddlTipoCuenta.ClearSelection();

                    ScriptManager.RegisterStartupScript(
                        this,
                        GetType(),
                        "alertCuentaCreada",
                        "alert('Cuenta creada exitosamente. Ahora puedes iniciar sesión.');",
                        true
                    );
                }
                catch (SqlException ex)
                {
                    lblMensaje.Text = ex.Message;
                    lblMensaje.CssClass = "mensaje error";
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = "Error al crear el usuario: " + ex.Message;
                    lblMensaje.CssClass = "mensaje error";
                }
            }
            else
            {
                try
                {
                    var user = usuSisBll.ValidarLogin(txtCorreo.Text.Trim(), txtContrasena.Text.Trim());
                    if (user == null)
                    {
                        lblMensaje.Text = "Correo o contraseña incorrectos.";
                        lblMensaje.CssClass = "mensaje error";
                        return;
                    }

                    Session["UsuarioSistemaID"] = user.UsuarioSistemaID;
                    Session["Correo"] = user.Correo;
                    Session["TipoCuenta"] = user.TipoCuenta;
                    Session["TecnicoID"] = user.TecnicoID;
                    Session["UsuarioID"] = user.UsuarioID;

                    Response.Redirect("index.aspx");
                }
                catch (SqlException ex)
                {
                    lblMensaje.Text = ex.Message;
                    lblMensaje.CssClass = "mensaje error";
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = "Error al iniciar sesión: " + ex.Message;
                    lblMensaje.CssClass = "mensaje error";
                }
            }
        }


        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCorreo.Text = "";
            txtContrasena.Text = "";
            lblMensaje.Text = "";

            txtTecnicoID.Text = "";
            txtUsuarioID.Text = "";
            ddlTipoCuenta.ClearSelection();
            ToggleCamposPorTipo();
        }
    }
}
