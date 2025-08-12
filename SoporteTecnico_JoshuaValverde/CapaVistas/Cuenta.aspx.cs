using System;
using SoporteTecnico_JoshuaValverde.CapaLogica;

namespace SoporteTecnico_JoshuaValverde.CapaVistas
{
    public partial class Cuenta : System.Web.UI.Page
    {
        private readonly UsuariosSistema_BLL bll = new UsuariosSistema_BLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioSistemaID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
                CargarCuenta();
        }

        private void CargarCuenta()
        {
            var correo = Session["Correo"] as string;
            var user = bll.ObtenerPorCorreo(correo);
            if (user == null)
            {
                lblMensaje.Text = "No se pudo cargar la cuenta.";
                lblMensaje.CssClass = "mensaje error";
                return;
            }

            litCorreo.Text = user.Correo;
            litTipoCuenta.Text = user.TipoCuenta;
            litVinculo.Text = user.TipoCuenta == "Tecnico"
                ? ("Técnico #" + (user.TecnicoID.HasValue ? user.TecnicoID.Value.ToString() : "-"))
                : ("Usuario #" + (user.UsuarioID.HasValue ? user.UsuarioID.Value.ToString() : "-"));
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        protected void btnEliminarCuenta_Click(object sender, EventArgs e)
        {
            try
            {
                int usuarioSistemaID = Convert.ToInt32(Session["UsuarioSistemaID"]);
                bll.EliminarUsuarioSistema(usuarioSistemaID);
                Session.Clear();
                Session.Abandon();
                Response.Redirect("Login.aspx");
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "No se pudo eliminar la cuenta: " + ex.Message;
                lblMensaje.CssClass = "mensaje error";
            }
        }
    }
}
