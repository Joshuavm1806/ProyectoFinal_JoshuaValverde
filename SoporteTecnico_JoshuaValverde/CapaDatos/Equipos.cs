using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SoporteTecnico_JoshuaValverde.CapaDatos
{
    public class Equipos
    {
        public int EquipoID { get; set; }
        public string TipoEquipo { get; set; }
        public string Modelo { get; set; }
        public int UsuarioID { get; set; }
    }
}