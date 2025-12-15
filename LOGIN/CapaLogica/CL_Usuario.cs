using LOGIN.CapaDatos;
using LOGIN.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace LOGIN.CapaLogica
{
    public class CL_Usuario
    {
        private CD_Usuario usuarioDAL = new CD_Usuario();

        // Validar login
        public bool ValidarLogin(string correo, string clave, out Usuario usuario)
        {
            usuario = usuarioDAL.ValidarUsuario(correo, clave);
            return usuario != null;
        }

        // Listar todos
        public DataTable Listar()
        {
            return usuarioDAL.ListarUsuarios();
        }

        // Obtener por ID
        public Usuario Obtener(int id)
        {
            return usuarioDAL.ObtenerUsuario(id);
        }

        // Insertar
        public bool Insertar(Usuario usuario)
        {
            // Validaciones básicas
            if (string.IsNullOrEmpty(usuario.Nombre) ||
                string.IsNullOrEmpty(usuario.CorreoElectronico) ||
                string.IsNullOrEmpty(usuario.Clave))
            {
                throw new Exception("Todos los campos son obligatorios");
            }

            return usuarioDAL.InsertarUsuario(usuario);
        }

        // Actualizar
        public bool Actualizar(Usuario usuario)
        {
            return usuarioDAL.ActualizarUsuario(usuario);
        }

        // Eliminar
        public bool Eliminar(int id)
        {
            return usuarioDAL.EliminarUsuario(id);
        }
    }

}