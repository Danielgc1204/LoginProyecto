using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LOGIN.Modelos
{
    public class Asignacion
    {
        public int AsignacionID { get; set; }
        public int ReparacionID { get; set; }
        public int TecnicoID { get; set; }
        public System.DateTime FechaAsignacion { get; set; }
    }
}