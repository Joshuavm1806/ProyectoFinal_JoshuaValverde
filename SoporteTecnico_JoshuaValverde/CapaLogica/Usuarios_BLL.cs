using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using SoporteTecnico_JoshuaValverde.DAL;
using SoporteTecnico_JoshuaValverde.CapaDatos;
using System.Data;

namespace SoporteTecnico_JoshuaValverde.CapaLogica
{
    public class Usuarios_BLL
    {
        public void InsertarUsuario(Usuarios usuario)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertarUsuario", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@CorreoElectronico", usuario.CorreoElectronico);
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono ?? (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public SqlDataReader ConsultarUsuarios()
        {
            SqlConnection conn = ConexionDAL.obtenerConexion();
            SqlCommand cmd = new SqlCommand("sp_ConsultarUsuarios", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            return reader;
        }


        public void ActualizarUsuario(Usuarios usuario)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_ActualizarUsuario", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UsuarioID", usuario.UsuarioID);
                    cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@CorreoElectronico", usuario.CorreoElectronico);
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono ?? (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void EliminarUsuario(int usuarioID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_EliminarUsuario", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UsuarioID", usuarioID);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Usuarios ObtenerUsuarioPorID(int usuarioID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerUsuarioPorID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UsuarioID", usuarioID);

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        Usuarios usuario = new Usuarios();

                        usuario.UsuarioID = rdr.GetInt32(rdr.GetOrdinal("UsuarioID"));
                        usuario.Nombre = rdr["Nombre"]?.ToString();
                        usuario.CorreoElectronico = rdr["CorreoElectronico"]?.ToString();
                        usuario.Telefono = rdr["Telefono"]?.ToString();

                        return usuario;
                    }
                }
            }
            return null;
        }
    }
}
