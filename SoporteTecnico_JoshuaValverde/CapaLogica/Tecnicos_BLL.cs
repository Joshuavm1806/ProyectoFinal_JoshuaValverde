using System;
using System.Data;
using System.Data.SqlClient;
using SoporteTecnico_JoshuaValverde.DAL;
using SoporteTecnico_JoshuaValverde.CapaDatos;

namespace SoporteTecnico_JoshuaValverde.CapaLogica
{
    public class Tecnicos_BLL
    {
        public void InsertarTecnico(Tecnicos tecnico)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_InsertarTecnico", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", tecnico.Nombre);
                cmd.Parameters.AddWithValue("@Especialidad", tecnico.Especialidad);
                cmd.ExecuteNonQuery();
            }
        }

        public SqlDataReader ConsultarTecnicos()
        {
            SqlConnection conn = ConexionDAL.obtenerConexion();
            SqlCommand cmd = new SqlCommand("sp_ConsultarTecnicos", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            return reader;
        }

        public void ActualizarTecnico(Tecnicos tecnico)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ActualizarTecnico", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", tecnico.TecnicoID);
                cmd.Parameters.AddWithValue("@Nombre", tecnico.Nombre);
                cmd.Parameters.AddWithValue("@Especialidad", tecnico.Especialidad);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarTecnico(int tecnicoID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_EliminarTecnico", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", tecnicoID);
                cmd.ExecuteNonQuery();
            }
        }

        public Tecnicos ObtenerTecnicoPorID(int tecnicoID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerTecnicoPorID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", tecnicoID);

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        var t = new Tecnicos();
                        t.TecnicoID = rdr.GetInt32(rdr.GetOrdinal("TecnicoID"));
                        t.Nombre = rdr["Nombre"]?.ToString();
                        t.Especialidad = rdr["Especialidad"]?.ToString();
                        return t;
                    }
                }
            }
            return null;
        }
    }
}
