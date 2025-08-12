<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="equipos.aspx.cs" Inherits="SoporteTecnico_JoshuaValverde.CapaVistas.Equipos" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Equipos</title>
    <link href="../css/style.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Montserrat:wght@600;700&family=Poppins:wght@300;400;500;600&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
</head>
<body>
    <header>
        <h1>Soporte Técnico Empresarial</h1>
        <p>Gestión de equipos y dispositivos</p>
    </header>

    <nav class="nav-landing">
        <ul>
            <li><a href="index.aspx"><i class="fas fa-home"></i>Inicio</a></li>
            <li><a href="usuarios.aspx"><i class="fas fa-users"></i>Usuarios</a></li>
            <li><a href="equipos.aspx" class="active"><i class="fas fa-desktop"></i>Equipos</a></li>
            <li><a href="reparaciones.aspx"><i class="fas fa-tools"></i>Reparaciones</a></li>
            <li><a href="detallesreparacion.aspx"><i class="fas fa-clipboard-list"></i>Detalles de Reparación</a></li>
            <li><a href="tecnicos.aspx"><i class="fas fa-user-cog"></i>Técnicos</a></li>
            <li><a href="asignaciones.aspx"><i class="fas fa-tasks"></i>Asignaciones</a></li>
        </ul>
    </nav>


    <form id="form1" runat="server">

        <div class="mensaje-container">
            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" EnableViewState="false" />
        </div>

        <div>
            <asp:GridView ID="GridView1" runat="server" CssClass="gridview" AutoGenerateColumns="false" OnRowCommand="GridView1_RowCommand">
                <Columns>
                    <asp:BoundField DataField="EquipoID" HeaderText="ID" ItemStyle-CssClass="text-center" />
                    <asp:BoundField DataField="TipoEquipo" HeaderText="Tipo de Equipo" />
                    <asp:BoundField DataField="Modelo" HeaderText="Modelo" />
                    <asp:BoundField DataField="UsuarioID" HeaderText="ID Usuario" ItemStyle-CssClass="text-center" />

                    <asp:TemplateField HeaderText="Acciones" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <div class="acciones-container">
                                <asp:LinkButton ID="btnEditar" runat="server"
                                    CommandName="Editar"
                                    CommandArgument='<%# Eval("EquipoID") %>'
                                    CssClass="btn-editar"
                                    ToolTip="Editar equipo">
                                    <i class="fas fa-pen"></i>
                                </asp:LinkButton>
                                <asp:LinkButton ID="btnEliminar" runat="server"
                                    CommandName="Eliminar"
                                    CommandArgument='<%# Eval("EquipoID") %>'
                                    CssClass="btn-eliminar"
                                    ToolTip="Eliminar equipo"
                                    OnClientClick="return confirm('¿Estás seguro de eliminar este equipo?');">
                                    <i class="fas fa-trash-alt"></i>
                                </asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <div id="formularioEquipo" class="formulario-paciente">
                <h3>Agregar / Editar equipo</h3>

                <asp:HiddenField ID="hdnEquipoID" runat="server" />

                <label for="txtTipoEquipo">Tipo de Equipo:</label>
                <asp:TextBox ID="txtTipoEquipo" runat="server" CssClass="form-input" />

                <label for="txtModelo">Modelo:</label>
                <asp:TextBox ID="txtModelo" runat="server" CssClass="form-input" />

                <label for="txtUsuarioID">ID Usuario:</label>
                <asp:TextBox ID="txtUsuarioID" runat="server" CssClass="form-input" TextMode="Number" />

                <div class="form-botones">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn-guardar" OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn-cancelar" OnClick="btnCancelar_Click" />
                </div>
            </div>
        </div>
    </form>

    <button id="btn-top" title="Volver arriba">
        <i class="fas fa-chevron-up"></i>
    </button>
    <script src="../js/script.js"></script>

    <script>
        var mensajeId = "<%= lblMensaje.ClientID %>";
        ocultarMensajesExito();
    </script>
</body>
</html>
