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
    public class CD_DetallesR
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["ConexionProyecto"].ConnectionString;

        public DataTable ListarDetalles()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("GetDetalles", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public DetalleReparacion ObtenerDetalle(int id)
        {
            DetalleReparacion detalle = null;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("GetDetalle", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleID", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        detalle = new DetalleReparacion
                        {
                            DetalleID = Convert.ToInt32(reader["DetalleID"]),
                            ReparacionID = Convert.ToInt32(reader["ReparacionID"]),
                            Descripcion = reader["Descripcion"].ToString(),
                            FechaInicio = reader["FechaInicio"] != DBNull.Value ? Convert.ToDateTime(reader["FechaInicio"]) : (DateTime?)null,
                            FechaFin = reader["FechaFin"] != DBNull.Value ? Convert.ToDateTime(reader["FechaFin"]) : (DateTime?)null
                        };
                    }
                }
            }
            return detalle;
        }

        public bool InsertarDetalle(DetalleReparacion detalle)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("InsertDetalle", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReparacionID", detalle.ReparacionID);
                cmd.Parameters.AddWithValue("@Descripcion", detalle.Descripcion);
                cmd.Parameters.AddWithValue("@FechaInicio", detalle.FechaInicio.HasValue ? (object)detalle.FechaInicio.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaFin", detalle.FechaFin.HasValue ? (object)detalle.FechaFin.Value : DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarDetalle(DetalleReparacion detalle)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("UpdateDetalle", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DetalleID", detalle.DetalleID);
                cmd.Parameters.AddWithValue("@ReparacionID", detalle.ReparacionID);
                cmd.Parameters.AddWithValue("@Descripcion", detalle.Descripcion);
                cmd.Parameters.AddWithValue("@FechaInicio", detalle.FechaInicio.HasValue ? (object)detalle.FechaInicio.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaFin", detalle.FechaFin.HasValue ? (object)detalle.FechaFin.Value : DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarDetalle(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("DeleteDetalle", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleID", id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
