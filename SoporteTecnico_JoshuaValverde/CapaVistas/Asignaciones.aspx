<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Asignaciones.aspx.cs" Inherits="SoporteTecnico_JoshuaValverde.CapaVistas.Asignaciones" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Asignaciones</title>
    <link href="../css/style.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Montserrat:wght@600;700&family=Poppins:wght@300;400;500;600&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
</head>
<body>
    <header>
        <h1>Soporte Técnico Empresarial</h1>
        <p>Gestión de asignaciones</p>
    </header>

    <nav class="nav-landing">
        <ul>
            <li><a href="index.aspx"><i class="fas fa-home"></i>Inicio</a></li>
            <li><a href="usuarios.aspx"><i class="fas fa-users"></i>Usuarios</a></li>
            <li><a href="equipos.aspx"><i class="fas fa-desktop"></i>Equipos</a></li>
            <li><a href="reparaciones.aspx"><i class="fas fa-tools"></i>Reparaciones</a></li>
            <li><a href="detallesreparacion.aspx"><i class="fas fa-clipboard-list"></i>Detalles de Reparación</a></li>
            <li><a href="tecnicos.aspx"><i class="fas fa-user-cog"></i>Técnicos</a></li>
            <li><a href="asignaciones.aspx" class="active"><i class="fas fa-tasks"></i>Asignaciones</a></li>
        </ul>
    </nav>

    <form id="form1" runat="server">
        <div class="mensaje-container">
            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" EnableViewState="false" />
        </div>

        <div>
            <asp:GridView ID="GridView1" runat="server" CssClass="gridview" AutoGenerateColumns="false" OnRowCommand="GridView1_RowCommand">
                <Columns>
                    <asp:BoundField DataField="AsignacionID" HeaderText="ID" ItemStyle-CssClass="text-center" />
                    <asp:BoundField DataField="ReparacionID" HeaderText="ID Reparación" ItemStyle-CssClass="text-center" />
                    <asp:BoundField DataField="TecnicoID" HeaderText="ID Técnico" ItemStyle-CssClass="text-center" />
                    <asp:BoundField DataField="FechaAsignacion" HeaderText="Fecha Asignación" DataFormatString="{0:dd/MM/yyyy}" />

                    <asp:TemplateField HeaderText="Acciones" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <div class="acciones-container">
                                <asp:LinkButton ID="btnEditar" runat="server"
                                    CommandName="Editar"
                                    CommandArgument='<%# Eval("AsignacionID") %>'
                                    CssClass="btn-editar"
                                    ToolTip="Editar asignación">
                                    <i class="fas fa-pen"></i>
                                </asp:LinkButton>
                                <asp:LinkButton ID="btnEliminar" runat="server"
                                    CommandName="Eliminar"
                                    CommandArgument='<%# Eval("AsignacionID") %>'
                                    CssClass="btn-eliminar"
                                    ToolTip="Eliminar asignación"
                                    OnClientClick="return confirm('¿Estás seguro de eliminar esta asignación?');">
                                    <i class="fas fa-trash-alt"></i>
                                </asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <div id="formularioAsignacion" class="formulario-paciente">
                <h3>Agregar / Editar asignación</h3>

                <asp:HiddenField ID="hdnAsignacionID" runat="server" />

                <label for="txtReparacionID">ID Reparación:</label>
                <asp:TextBox ID="txtReparacionID" runat="server" CssClass="form-input" TextMode="Number" />

                <label for="txtTecnicoID">ID Técnico:</label>
                <asp:TextBox ID="txtTecnicoID" runat="server" CssClass="form-input" TextMode="Number" />

                <label for="txtFechaAsignacion">Fecha de asignación:</label>
                <asp:TextBox ID="txtFechaAsignacion" runat="server" CssClass="form-input" TextMode="Date" />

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
