using LOGIN.Modelos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;

namespace LOGIN.CapaDatos
{
    public class CD_Equipos
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["ConexionProyecto"].ConnectionString;

        public DataTable ListarEquipos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("GetEquipos", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public Equipo ObtenerEquipo(int id)
        {
            Equipo equipo = null;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("GetEquipo", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        equipo = new Equipo
                        {
                            EquipoID = Convert.ToInt32(reader["EquipoID"]),
                            TipoEquipo = reader["TipoEquipo"].ToString(),
                            Modelo = reader["Modelo"].ToString(),
                            UsuarioID = Convert.ToInt32(reader["UsuarioID"])
                        };
                    }
                }
            }
            return equipo;
        }

        public bool InsertarEquipo(Equipo equipo)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("InsertEquipo", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TipoEquipo", equipo.TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", equipo.Modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", equipo.UsuarioID);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarEquipo(Equipo equipo)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("UpdateEquipo", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EquipoID", equipo.EquipoID);
                cmd.Parameters.AddWithValue("@TipoEquipo", equipo.TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", equipo.Modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", equipo.UsuarioID);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarEquipo(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("DeleteEquipo", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}