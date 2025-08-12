<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cuenta.aspx.cs" Inherits="SoporteTecnico_JoshuaValverde.CapaVistas.Cuenta" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Mi cuenta</title>
    <link href="../css/style.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Montserrat:wght@600;700&family=Poppins:wght@300;400;500;600&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">

        <header>
            <h1>Mi cuenta</h1>
            <p>Datos de tu acceso al sistema</p>
        </header>

        <nav class="nav-landing">
            <ul>
                <li><a href="index.aspx"><i class="fas fa-home"></i>Inicio</a></li>
                <li><a href="usuarios.aspx"><i class="fas fa-users"></i>Usuarios</a></li>
                <li><a href="equipos.aspx"><i class="fas fa-desktop"></i>Equipos</a></li>
                <li><a href="reparaciones.aspx"><i class="fas fa-tools"></i>Reparaciones</a></li>
                <li><a href="detallesreparacion.aspx"><i class="fas fa-clipboard-list"></i>Detalles de Reparación</a></li>
                <li><a href="tecnicos.aspx"><i class="fas fa-user-cog"></i>Técnicos</a></li>
                <li><a href="asignaciones.aspx"><i class="fas fa-tasks"></i>Asignaciones</a></li>
            </ul>
        </nav>

        <div class="mensaje-container">
            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" EnableViewState="false" />
        </div>

        <section class="formulario-paciente" style="max-width:700px">
            <h3><i class="fas fa-id-badge"></i> Datos de la cuenta</h3>

            <label>Correo:</label>
            <div class="form-input" style="background:#f7f9fc"><asp:Literal ID="litCorreo" runat="server" /></div>

            <label style="margin-top:12px;">Tipo de cuenta:</label>
            <div class="form-input" style="background:#f7f9fc"><asp:Literal ID="litTipoCuenta" runat="server" /></div>

            <label style="margin-top:12px;">Vinculado a:</label>
            <div class="form-input" style="background:#f7f9fc"><asp:Literal ID="litVinculo" runat="server" /></div>

            <div class="form-botones" style="margin-top:20px;">
                <asp:Button ID="btnCerrarSesion" runat="server" Text="Cerrar sesión" CssClass="btn-cancelar" OnClick="btnCerrarSesion_Click" />
                <asp:Button ID="btnEliminarCuenta" runat="server" Text="Eliminar cuenta" CssClass="btn-guardar"
                    OnClick="btnEliminarCuenta_Click"
                    OnClientClick="return confirm('¿Seguro que deseas eliminar tu cuenta? Esta acción no se puede deshacer.');" />
            </div>
        </section>

        <button id="btn-top" title="Volver arriba"><i class="fas fa-chevron-up"></i></button>
        <script src="../js/script.js"></script>
    </form>
</body>
</html>
