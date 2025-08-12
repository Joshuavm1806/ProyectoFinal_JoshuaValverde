<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SoporteTecnico_JoshuaValverde.CapaVistas.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <link href="../css/style.css" rel="stylesheet" />
    <link href="../css/login.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Montserrat:wght@600;700&family=Poppins:wght@300;400;500;600&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-card">
            <h2><i class="fas fa-user-lock"></i> <span style="margin-left:8px;"><asp:Literal ID="litTitulo" runat="server" Text="Iniciar sesión" /></span></h2>

            <div class="mensaje-container" style="margin-bottom: 1rem;">
                <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" EnableViewState="false" />
            </div>

            <label for="txtCorreo">Correo electrónico</label>
            <div class="input-icon">
                <i class="fas fa-envelope"></i>
                <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-input" />
            </div>

            <label for="txtContrasena" style="margin-top:12px;">Contraseña</label>
            <div class="input-icon">
                <i class="fas fa-lock"></i>
                <asp:TextBox ID="txtContrasena" runat="server" CssClass="form-input" TextMode="Password" />
            </div>

            <asp:Panel ID="pnlRegistroExtra" runat="server" Visible="false" Style="margin-top:14px;">
                <hr style="border:0;height:1px;background:rgba(255,255,255,.35);margin:10px 0;" />
                <label for="ddlTipoCuenta">Tipo de cuenta</label>
                <asp:DropDownList ID="ddlTipoCuenta" runat="server" CssClass="form-input"
                    AutoPostBack="true" OnSelectedIndexChanged="ddlTipoCuenta_SelectedIndexChanged">
                    <asp:ListItem Text="-- Seleccione --" Value=""></asp:ListItem>
                    <asp:ListItem Text="Técnico" Value="Tecnico"></asp:ListItem>
                    <asp:ListItem Text="Usuario" Value="Usuario"></asp:ListItem>
                </asp:DropDownList>

                <div id="grpTecnicoID" runat="server" style="margin-top:12px;">
                    <label for="txtTecnicoID">ID Técnico</label>
                    <div class="input-icon">
                        <i class="fas fa-id-badge"></i>
                        <asp:TextBox ID="txtTecnicoID" runat="server" CssClass="form-input" TextMode="Number" />
                    </div>
                </div>

                <div id="grpUsuarioID" runat="server" style="margin-top:12px;">
                    <label for="txtUsuarioID">ID Usuario</label>
                    <div class="input-icon">
                        <i class="fas fa-user"></i>
                        <asp:TextBox ID="txtUsuarioID" runat="server" CssClass="form-input" TextMode="Number" />
                    </div>
                </div>
            </asp:Panel>

            <div class="form-botones">
                <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn-guardar" OnClick="btnIngresar_Click" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn-cancelar" OnClick="btnLimpiar_Click" />
            </div>

            <div class="toggle-registro">
                <asp:LinkButton ID="lnkToggleModo" runat="server" OnClick="lnkToggleModo_OnClick">¿No tienes cuenta? Crear una</asp:LinkButton>
            </div>
        </div>
    </form>
</body>
</html>
