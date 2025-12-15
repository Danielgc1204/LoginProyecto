using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LOGIN.Modelos
{
    public class Reparacion
    {
        public int ReparacionID { get; set; }
        public int EquipoID { get; set; }
        public System.DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; }
    }
}