using System;

namespace SoporteTecnico_JoshuaValverde.CapaDatos
{
    public class UsuarioSistema
    {
        public int UsuarioSistemaID { get; set; }
        public string Correo { get; set; }
        public string Contrasena { get; set; }
        public string TipoCuenta { get; set; }
        public int? TecnicoID { get; set; }
        public int? UsuarioID { get; set; }
    }
}
