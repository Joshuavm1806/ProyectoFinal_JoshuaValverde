using System;
using System.Data;
using System.Data.SqlClient;
using SoporteTecnico_JoshuaValverde.DAL;
using SoporteTecnico_JoshuaValverde.CapaDatos;

namespace SoporteTecnico_JoshuaValverde.CapaLogica
{
    public class Asignaciones_BLL
    {
        public void InsertarAsignacion(Asignaciones asignacion)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_InsertarAsignacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", asignacion.ReparacionID);
                cmd.Parameters.AddWithValue("@TecnicoID", asignacion.TecnicoID);
                cmd.Parameters.AddWithValue("@FechaAsignacion", asignacion.FechaAsignacion);
                cmd.ExecuteNonQuery();
            }
        }

        public SqlDataReader ConsultarAsignaciones()
        {
            SqlConnection conn = ConexionDAL.obtenerConexion();
            SqlCommand cmd = new SqlCommand("sp_ConsultarAsignaciones", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            return reader;
        }

        public void ActualizarAsignacion(Asignaciones asignacion)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ActualizarAsignacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AsignacionID", asignacion.AsignacionID);
                cmd.Parameters.AddWithValue("@ReparacionID", asignacion.ReparacionID);
                cmd.Parameters.AddWithValue("@TecnicoID", asignacion.TecnicoID);
                cmd.Parameters.AddWithValue("@FechaAsignacion", asignacion.FechaAsignacion);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarAsignacion(int asignacionID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_EliminarAsignacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AsignacionID", asignacionID);
                cmd.ExecuteNonQuery();
            }
        }

        public Asignaciones ObtenerAsignacionPorID(int asignacionID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerAsignacionPorID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AsignacionID", asignacionID);

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        var a = new Asignaciones();
                        a.AsignacionID = rdr.GetInt32(rdr.GetOrdinal("AsignacionID"));
                        a.ReparacionID = rdr.GetInt32(rdr.GetOrdinal("ReparacionID"));
                        a.TecnicoID = rdr.GetInt32(rdr.GetOrdinal("TecnicoID"));
                        a.FechaAsignacion = Convert.ToDateTime(rdr["FechaAsignacion"]);
                        return a;
                    }
                }
            }
            return null;
        }
    }
}
