using System;
using System.Data;
using System.Data.SqlClient;
using SoporteTecnico_JoshuaValverde.DAL;
using SoporteTecnico_JoshuaValverde.CapaDatos;

namespace SoporteTecnico_JoshuaValverde.CapaLogica
{
    public class Equipos_BLL
    {
        public void InsertarEquipo(Equipos equipo)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_InsertarEquipo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TipoEquipo", equipo.TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", equipo.Modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", equipo.UsuarioID);
                cmd.ExecuteNonQuery();
            }
        }

        public SqlDataReader ConsultarEquipos()
        {
            SqlConnection conn = ConexionDAL.obtenerConexion();
            SqlCommand cmd = new SqlCommand("sp_ConsultarEquipos", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            return reader;
        }

        public void ActualizarEquipo(Equipos equipo)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ActualizarEquipo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", equipo.EquipoID);
                cmd.Parameters.AddWithValue("@TipoEquipo", equipo.TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", equipo.Modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", equipo.UsuarioID);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarEquipo(int equipoID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_EliminarEquipo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", equipoID);
                cmd.ExecuteNonQuery();
            }
        }

        public Equipos ObtenerEquipoPorID(int equipoID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerEquipoPorID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", equipoID);

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        Equipos equipo = new Equipos();
                        equipo.EquipoID = rdr.GetInt32(rdr.GetOrdinal("EquipoID"));
                        equipo.TipoEquipo = rdr["TipoEquipo"]?.ToString();
                        equipo.Modelo = rdr["Modelo"]?.ToString();
                        equipo.UsuarioID = rdr.GetInt32(rdr.GetOrdinal("UsuarioID"));
                        return equipo;
                    }
                }
            }
            return null;
        }
    }
}
