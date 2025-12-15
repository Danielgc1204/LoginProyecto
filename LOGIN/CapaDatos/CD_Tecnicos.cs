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
    public class CD_Tecnicos
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["ConexionProyecto"].ConnectionString;

        public DataTable ListarTecnicos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("GetTecnicos", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public Tecnico ObtenerTecnico(int id)
        {
            Tecnico tecnico = null;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("GetTecnico", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        tecnico = new Tecnico
                        {
                            TecnicoID = Convert.ToInt32(reader["TecnicoID"]),
                            Nombre = reader["Nombre"].ToString(),
                            Especialidad = reader["Especialidad"].ToString()
                        };
                    }
                }
            }
            return tecnico;
        }

        public bool InsertarTecnico(Tecnico tecnico)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("InsertTecnico", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", tecnico.Nombre);
                cmd.Parameters.AddWithValue("@Especialidad", tecnico.Especialidad);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarTecnico(Tecnico tecnico)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("UpdateTecnico", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TecnicoID", tecnico.TecnicoID);
                cmd.Parameters.AddWithValue("@Nombre", tecnico.Nombre);
                cmd.Parameters.AddWithValue("@Especialidad", tecnico.Especialidad);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarTecnico(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("DeleteTecnico", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}