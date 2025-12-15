using LOGIN.Modelos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LOGIN.CapaDatos
{
    public class CD_Asignaciones
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["ConexionProyecto"].ConnectionString;

        public DataTable ListarAsignaciones()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("GetAsignaciones", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public Asignacion ObtenerAsignacion(int id)
        {
            Asignacion asignacion = null;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("GetAsignacion", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AsignacionID", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        asignacion = new Asignacion
                        {
                            AsignacionID = Convert.ToInt32(reader["AsignacionID"]),
                            ReparacionID = Convert.ToInt32(reader["ReparacionID"]),
                            TecnicoID = Convert.ToInt32(reader["TecnicoID"]),
                            FechaAsignacion = Convert.ToDateTime(reader["FechaAsignacion"])
                        };
                    }
                }
            }
            return asignacion;
        }

        public bool InsertarAsignacion(Asignacion asignacion)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("InsertAsignacion", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReparacionID", asignacion.ReparacionID);
                cmd.Parameters.AddWithValue("@TecnicoID", asignacion.TecnicoID);
                cmd.Parameters.AddWithValue("@FechaAsignacion", asignacion.FechaAsignacion);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarAsignacion(Asignacion asignacion)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("UpdateAsignacion", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AsignacionID", asignacion.AsignacionID);
                cmd.Parameters.AddWithValue("@ReparacionID", asignacion.ReparacionID);
                cmd.Parameters.AddWithValue("@TecnicoID", asignacion.TecnicoID);
                cmd.Parameters.AddWithValue("@FechaAsignacion", asignacion.FechaAsignacion);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarAsignacion(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("DeleteAsignacion", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AsignacionID", id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}