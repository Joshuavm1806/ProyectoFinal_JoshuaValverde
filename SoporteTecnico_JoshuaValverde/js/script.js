document.addEventListener("DOMContentLoaded", function () {
    const btnTop = document.getElementById("btn-top");

    window.addEventListener("scroll", function () {
        if (window.scrollY > 300) {
            btnTop.style.display = "block";
        } else {
            btnTop.style.display = "none";
        }
    });

    btnTop.addEventListener("click", function () {
        window.scrollTo({ top: 0, behavior: "smooth" });
    });
});

function ocultarMensajesExito() {
    var mensaje = document.getElementById(mensajeId);
    if (mensaje && mensaje.classList.contains("exito")) {
        setTimeout(function () {
            mensaje.style.display = "none";
        }, 5000);
    }
}
