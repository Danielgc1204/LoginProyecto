using LOGIN.CapaDatos;
using LOGIN.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LOGIN.CapaLogica
{
    public class CL_Equipos
    {
        private CD_Equipos equiposDAL = new CD_Equipos();

        public DataTable Listar()
        {
            return equiposDAL.ListarEquipos();
        }

        public Equipo Obtener(int id)
        {
            return equiposDAL.ObtenerEquipo(id);
        }

        public bool Insertar(Equipo equipo)
        {
            if (string.IsNullOrEmpty(equipo.TipoEquipo) ||
                string.IsNullOrEmpty(equipo.Modelo) ||
                equipo.UsuarioID <= 0)
            {
                throw new Exception("Todos los campos son obligatorios");
            }

            return equiposDAL.InsertarEquipo(equipo);
        }

        public bool Actualizar(Equipo equipo)
        {
            return equiposDAL.ActualizarEquipo(equipo);
        }

        public bool Eliminar(int id)
        {
            return equiposDAL.EliminarEquipo(id);
        }
    }
}