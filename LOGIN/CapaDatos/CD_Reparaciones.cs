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
    public class CD_Reparaciones
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["ConexionProyecto"].ConnectionString;

        public DataTable ListarReparaciones()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("GetReparaciones", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public Reparacion ObtenerReparacion(int id)
        {
            Reparacion reparacion = null;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("GetReparacion", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        reparacion = new Reparacion
                        {
                            ReparacionID = Convert.ToInt32(reader["ReparacionID"]),
                            EquipoID = Convert.ToInt32(reader["EquipoID"]),
                            FechaSolicitud = Convert.ToDateTime(reader["FechaSolicitud"]),
                            Estado = reader["Estado"].ToString()
                        };
                    }
                }
            }
            return reparacion;
        }

        public bool InsertarReparacion(Reparacion reparacion)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("InsertReparacion", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EquipoID", reparacion.EquipoID);
                cmd.Parameters.AddWithValue("@FechaSolicitud", reparacion.FechaSolicitud);
                cmd.Parameters.AddWithValue("@Estado", reparacion.Estado);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarReparacion(Reparacion reparacion)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("UpdateReparacion", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReparacionID", reparacion.ReparacionID);
                cmd.Parameters.AddWithValue("@EquipoID", reparacion.EquipoID);
                cmd.Parameters.AddWithValue("@FechaSolicitud", reparacion.FechaSolicitud);
                cmd.Parameters.AddWithValue("@Estado", reparacion.Estado);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarReparacion(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("DeleteReparacion", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}