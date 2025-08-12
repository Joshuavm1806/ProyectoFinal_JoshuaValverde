using System;
using System.Data;
using System.Data.SqlClient;
using SoporteTecnico_JoshuaValverde.DAL;
using SoporteTecnico_JoshuaValverde.CapaDatos;

namespace SoporteTecnico_JoshuaValverde.CapaLogica
{
    public class UsuariosSistema_BLL
    {
        public int InsertarUsuarioSistema(string correo, string contrasena, string tipoCuenta, int? tecnicoId, int? usuarioId)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_InsertarUsuarioSistema", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Correo", correo);
                cmd.Parameters.AddWithValue("@Contrasena", contrasena);
                cmd.Parameters.AddWithValue("@TipoCuenta", tipoCuenta);

                var pTec = new SqlParameter("@TecnicoID", SqlDbType.Int) { Value = (object)tecnicoId ?? DBNull.Value };
                var pUsr = new SqlParameter("@UsuarioID", SqlDbType.Int) { Value = (object)usuarioId ?? DBNull.Value };
                cmd.Parameters.Add(pTec);
                cmd.Parameters.Add(pUsr);

                object result = cmd.ExecuteScalar();
                return (result != null && int.TryParse(result.ToString(), out int newId)) ? newId : 0;
            }
        }

        public UsuarioSistema ObtenerPorCorreo(string correo)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerUsuarioSistemaPorCorreo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Correo", correo);

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read()) return null;

                    return Mapear(rdr);
                }
            }
        }

        public UsuarioSistema ValidarLogin(string correo, string contrasena)
        {
            UsuarioSistema user = ObtenerPorCorreo(correo);
            if (user == null) return null;

            if (!string.Equals(user.Contrasena, contrasena, StringComparison.Ordinal))
                return null;

            return user;
        }

        private UsuarioSistema Mapear(SqlDataReader rdr)
        {
            UsuarioSistema u = new UsuarioSistema();
            u.UsuarioSistemaID = Convert.ToInt32(rdr["UsuarioSistemaID"]);
            u.Correo = rdr["Correo"]?.ToString();
            u.Contrasena = rdr["Contrasena"]?.ToString();
            u.TipoCuenta = rdr["TipoCuenta"]?.ToString();
            u.TecnicoID = rdr["TecnicoID"] == DBNull.Value ? (int?)null : Convert.ToInt32(rdr["TecnicoID"]);
            u.UsuarioID = rdr["UsuarioID"] == DBNull.Value ? (int?)null : Convert.ToInt32(rdr["UsuarioID"]);
            return u;
        }

        public void EliminarUsuarioSistema(int usuarioSistemaID)
        {
            using (SqlConnection conn = ConexionDAL.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_EliminarUsuarioSistema", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UsuarioSistemaID", usuarioSistemaID);
                cmd.ExecuteNonQuery();
            }
        }

    }
}
