using LOGIN.CapaDatos;
using LOGIN.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LOGIN.CapaLogica
{
    public class CL_Asignaciones
    {
        private CD_Asignaciones asignacionesDAL = new CD_Asignaciones();

        public DataTable Listar()
        {
            return asignacionesDAL.ListarAsignaciones();
        }

        public Asignacion Obtener(int id)
        {
            return asignacionesDAL.ObtenerAsignacion(id);
        }

        public bool Insertar(Asignacion asignacion)
        {
            if (asignacion.ReparacionID <= 0 ||
                asignacion.TecnicoID <= 0)
            {
                throw new Exception("Todos los campos son obligatorios");
            }

            return asignacionesDAL.InsertarAsignacion(asignacion);
        }

        public bool Actualizar(Asignacion asignacion)
        {
            return asignacionesDAL.ActualizarAsignacion(asignacion);
        }

        public bool Eliminar(int id)
        {
            return asignacionesDAL.EliminarAsignacion(id);
        }
    }
}