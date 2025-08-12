using System;
using System.Data;
using System.Data.SqlClient;
using SoporteTecnico_JoshuaValverde.DAL;
using SoporteTecnico_JoshuaValverde.CapaDatos;

namespace SoporteTecnico_JoshuaValverde.CapaLogica
{
    public class Reparaciones_BLL
    {
        public void InsertarReparacion(Reparaciones reparacion)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_InsertarReparacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", reparacion.EquipoID);
                cmd.Parameters.AddWithValue("@FechaSolicitud", reparacion.FechaSolicitud);
                cmd.Parameters.AddWithValue("@Estado", reparacion.Estado);
                cmd.ExecuteNonQuery();
            }
        }

        public SqlDataReader ConsultarReparaciones()
        {
            SqlConnection conn = ConexionDAL.obtenerConexion();
            SqlCommand cmd = new SqlCommand("sp_ConsultarReparaciones", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            return reader;
        }

        public void ActualizarReparacion(Reparaciones reparacion)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ActualizarReparacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", reparacion.ReparacionID);
                cmd.Parameters.AddWithValue("@EquipoID", reparacion.EquipoID);
                cmd.Parameters.AddWithValue("@FechaSolicitud", reparacion.FechaSolicitud);
                cmd.Parameters.AddWithValue("@Estado", reparacion.Estado);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarReparacion(int reparacionID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_EliminarReparacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", reparacionID);
                cmd.ExecuteNonQuery();
            }
        }

        public Reparaciones ObtenerReparacionPorID(int reparacionID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerReparacionPorID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", reparacionID);

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        Reparaciones r = new Reparaciones();
                        r.ReparacionID = rdr.GetInt32(rdr.GetOrdinal("ReparacionID"));
                        r.EquipoID = rdr.GetInt32(rdr.GetOrdinal("EquipoID"));
                        r.FechaSolicitud = Convert.ToDateTime(rdr["FechaSolicitud"]);
                        r.Estado = rdr["Estado"]?.ToString();
                        return r;
                    }
                }
            }
            return null;
        }
    }
}
