using LOGIN.CapaDatos;
using LOGIN.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LOGIN.CapaLogica
{
    public class CL_Tecnicos
    {
        private CD_Tecnicos tecnicosDAL = new CD_Tecnicos();

        public DataTable Listar()
        {
            return tecnicosDAL.ListarTecnicos();
        }

        public Tecnico Obtener(int id)
        {
            return tecnicosDAL.ObtenerTecnico(id);
        }

        public bool Insertar(Tecnico tecnico)
        {
            if (string.IsNullOrEmpty(tecnico.Nombre) ||
                string.IsNullOrEmpty(tecnico.Especialidad))
            {
                throw new Exception("Todos los campos son obligatorios");
            }

            return tecnicosDAL.InsertarTecnico(tecnico);
        }

        public bool Actualizar(Tecnico tecnico)
        {
            return tecnicosDAL.ActualizarTecnico(tecnico);
        }

        public bool Eliminar(int id)
        {
            return tecnicosDAL.EliminarTecnico(id);
        }
    }
}