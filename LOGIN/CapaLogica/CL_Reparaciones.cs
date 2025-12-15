using LOGIN.CapaDatos;
using LOGIN.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LOGIN.CapaLogica
{
    public class CL_Reparaciones
    {
        private CD_Reparaciones reparacionesDAL = new CD_Reparaciones();

        public DataTable Listar()
        {
            return reparacionesDAL.ListarReparaciones();
        }

        public Reparacion Obtener(int id)
        {
            return reparacionesDAL.ObtenerReparacion(id);
        }

        public bool Insertar(Reparacion reparacion)
        {
            if (reparacion.EquipoID <= 0 ||
                string.IsNullOrEmpty(reparacion.Estado))
            {
                throw new Exception("Todos los campos son obligatorios");
            }

            return reparacionesDAL.InsertarReparacion(reparacion);
        }

        public bool Actualizar(Reparacion reparacion)
        {
            return reparacionesDAL.ActualizarReparacion(reparacion);
        }

        public bool Eliminar(int id)
        {
            return reparacionesDAL.EliminarReparacion(id);
        }
    }
}