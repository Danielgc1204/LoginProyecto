using LOGIN.CapaDatos;
using LOGIN.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LOGIN.CapaLogica
{
    public class CL_DetallesR
    {
        private CD_DetallesR detallesDAL = new CD_DetallesR();

        public DataTable Listar()
        {
            return detallesDAL.ListarDetalles();
        }

        public DetalleReparacion Obtener(int id)
        {
            return detallesDAL.ObtenerDetalle(id);
        }

        public bool Insertar(DetalleReparacion detalle)
        {
            if (detalle.ReparacionID <= 0 ||
                string.IsNullOrEmpty(detalle.Descripcion))
            {
                throw new Exception("Reparación y Descripción son obligatorios");
            }

            return detallesDAL.InsertarDetalle(detalle);
        }

        public bool Actualizar(DetalleReparacion detalle)
        {
            return detallesDAL.ActualizarDetalle(detalle);
        }

        public bool Eliminar(int id)
        {
            return detallesDAL.EliminarDetalle(id);
        }
    }
}