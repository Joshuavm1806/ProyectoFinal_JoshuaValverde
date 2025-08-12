using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SoporteTecnico_JoshuaValverde.CapaVistas
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioSistemaID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
        }
    }
}