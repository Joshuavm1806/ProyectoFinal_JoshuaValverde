using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SoporteTecnico_JoshuaValverde.CapaDatos
{
    public class Asignaciones
    {
        public int AsignacionID { get; set; }
        public int ReparacionID { get; set; }
        public int TecnicoID { get; set; }
        public DateTime FechaAsignacion { get; set; }
    }
}