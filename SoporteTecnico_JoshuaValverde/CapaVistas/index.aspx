<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="SoporteTecnico_JoshuaValverde.CapaVistas.index" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Soporte Técnico</title>
    <link href="../css/style.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet">
    <link href="https://fonts.googleapis.com/css2?family=Montserrat:wght@600;700&family=Poppins:wght@300;400;500;600&display=swap" rel="stylesheet">
</head>
<body>
    <header>
        <h1>Soporte Técnico Empresarial</h1>
        <p>Soluciones rápidas y efectivas para tus necesidades de TI</p>
    </header>

    <nav class="nav-landing">
        <ul>
            <li><a href="#quienes-somos"><i class="fas fa-info-circle"></i><span>Quiénes Somos</span></a></li>
            <li><a href="#servicios"><i class="fas fa-laptop-code"></i><span>Servicios</span></a></li>
            <li><a href="#ubicacion"><i class="fas fa-headset"></i><span>Contacto</span></a></li>
            <li><a href="cuenta.aspx"><i class="fas fa-id-badge"></i><span>Cuenta</span></a></li>

        </ul>
    </nav>

    <main>
        <section class="quienes-modern" id="quienes-somos">
            <div class="quienes-container">
                <div class="quienes-text">
                    <h2>¿Quiénes somos?</h2>
                    <p>
                        Somos un equipo de especialistas en soporte técnico y mantenimiento de equipos de cómputo. 
                        Nos enfocamos en brindar asistencia eficiente y soluciones personalizadas para garantizar 
                        la continuidad de tu negocio y el correcto funcionamiento de tu infraestructura tecnológica.
                    </p>
                    <button onclick="location.href='Reparaciones.aspx'" class="btn-primario">
                        Reportar problema
                    </button>
                </div>
                <div class="quienes-img-wrapper">
                    <img src="../img/soporte-index.jpg" alt="Equipo de soporte técnico">
                </div>
            </div>
        </section>

        <section class="servicios-contrast" id="servicios">
            <h2>Módulos del sistema</h2>
            <div class="card-container">
                <div class="card" onclick="location.href='Usuarios.aspx'">
                    <i class="fas fa-users"></i>
                    <h3>Usuarios</h3>
                    <p>Gestión de clientes y personal que utiliza el sistema.</p>
                </div>

                <div class="card" onclick="location.href='Equipos.aspx'">
                    <i class="fas fa-desktop"></i>
                    <h3>Equipos</h3>
                    <p>Registro y control de computadoras, servidores y dispositivos.</p>
                </div>

                <div class="card" onclick="location.href='Reparaciones.aspx'">
                    <i class="fas fa-tools"></i>
                    <h3>Reparaciones</h3>
                    <p>Registro de incidencias y solicitudes de mantenimiento.</p>
                </div>

                <div class="card" onclick="location.href='DetallesReparacion.aspx'">
                    <i class="fas fa-clipboard-list"></i>
                    <h3>Detalles de Reparación</h3>
                    <p>Historial y pasos realizados en cada reparación.</p>
                </div>

                <div class="card" onclick="location.href='Tecnicos.aspx'">
                    <i class="fas fa-user-cog"></i>
                    <h3>Técnicos</h3>
                    <p>Administración del personal técnico y sus especialidades.</p>
                </div>

                <div class="card" onclick="location.href='Asignaciones.aspx'">
                    <i class="fas fa-tasks"></i>
                    <h3>Asignaciones</h3>
                    <p>Control de qué técnico atiende cada reparación.</p>
                </div>
            </div>
        </section>

        <section class="ubicacion-contacto" id="ubicacion">
            <div class="ubicacion-container">
                <h2>Contacto</h2>
                <p>
                    Estamos disponibles para atender tus consultas y emergencias técnicas. 
                    Contáctanos al 📞(506) 2222-2222 o escríbenos por WhatsApp para soporte inmediato.
                </p>
            </div>
        </section>
    </main>

    <footer>
        <p>&copy; 2025 Soporte Técnico Empresarial. Todos los derechos reservados.</p>
    </footer>

    <button id="btn-top" title="Volver arriba">
        <i class="fas fa-chevron-up"></i>
    </button>

    <script src="../js/script.js"></script>
</body>
</html>
