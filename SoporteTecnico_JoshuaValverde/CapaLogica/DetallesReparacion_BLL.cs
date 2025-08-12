using System;
using System.Data;
using System.Data.SqlClient;
using SoporteTecnico_JoshuaValverde.DAL;
using SoporteTecnico_JoshuaValverde.CapaDatos;

namespace SoporteTecnico_JoshuaValverde.CapaLogica
{
    public class DetallesReparacion_BLL
    {
        public void InsertarDetalleReparacion(DetallesReparacion detalle)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_InsertarDetalleReparacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", detalle.ReparacionID);
                cmd.Parameters.AddWithValue("@Descripcion", detalle.Descripcion);
                cmd.Parameters.AddWithValue("@FechaInicio", detalle.FechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", (object)detalle.FechaFin ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public SqlDataReader ConsultarDetallesReparacion()
        {
            SqlConnection conn = ConexionDAL.obtenerConexion();
            SqlCommand cmd = new SqlCommand("sp_ConsultarDetallesReparacion", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            return reader;
        }

        public void ActualizarDetalleReparacion(DetallesReparacion detalle)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ActualizarDetalleReparacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleID", detalle.DetalleID);
                cmd.Parameters.AddWithValue("@ReparacionID", detalle.ReparacionID);
                cmd.Parameters.AddWithValue("@Descripcion", detalle.Descripcion);
                cmd.Parameters.AddWithValue("@FechaInicio", detalle.FechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin", (object)detalle.FechaFin ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarDetalleReparacion(int detalleID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_EliminarDetalleReparacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleID", detalleID);
                cmd.ExecuteNonQuery();
            }
        }

        public DetallesReparacion ObtenerDetalleReparacionPorID(int detalleID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerDetalleReparacionPorID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleID", detalleID);

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        var det = new DetallesReparacion();
                        det.DetalleID = rdr.GetInt32(rdr.GetOrdinal("DetalleID"));
                        det.ReparacionID = rdr.GetInt32(rdr.GetOrdinal("ReparacionID"));
                        det.Descripcion = rdr["Descripcion"]?.ToString();
                        det.FechaInicio = Convert.ToDateTime(rdr["FechaInicio"]);
                        det.FechaFin = rdr.IsDBNull(rdr.GetOrdinal("FechaFin"))
                                       ? (DateTime?)null
                                       : Convert.ToDateTime(rdr["FechaFin"]);

                        return det;
                    }
                }
            }
            return null;
        }
    }
}
