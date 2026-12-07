using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SmartStockAPI.Models;

namespace SmartStockAPI.Data
{
    public class UsuarioData
    {
        public static Usuario Login(string correo, string clave)
        {
            Usuario obj = null;
            using (SqlConnection con = new SqlConnection(ConexionBD.cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_login_usuario", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Correo", correo);
                cmd.Parameters.AddWithValue("@Clave", clave);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        obj = new Usuario()
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            Nombre = dr["Nombre"].ToString(),
                            Correo = dr["Correo"].ToString(),
                            Rol = dr["Rol"].ToString(),
                            Estado = Convert.ToBoolean(dr["Estado"])
                        };
                    }
                }
            }
            return obj;
        }

        public static bool Registrar(Usuario o)
        {
            SqlCommand cmd = new SqlCommand("usp_registrar_usuario");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Nombre", o.Nombre);
            cmd.Parameters.AddWithValue("@Correo", o.Correo);
            cmd.Parameters.AddWithValue("@Clave", o.Clave);
            cmd.Parameters.AddWithValue("@Rol", o.Rol);
            return ConexionBD.EjecutarSentencia(cmd);
        }

        public static bool Actualizar(Usuario o)
        {
            SqlCommand cmd = new SqlCommand("usp_actualizar_usuario");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdUsuario", o.IdUsuario);
            cmd.Parameters.AddWithValue("@Nombre", o.Nombre);
            cmd.Parameters.AddWithValue("@Correo", o.Correo);
            cmd.Parameters.AddWithValue("@Clave", o.Clave);
            cmd.Parameters.AddWithValue("@Rol", o.Rol);
            return ConexionBD.EjecutarSentencia(cmd);
        }

        public static bool Eliminar(int id)
        {
            SqlCommand cmd = new SqlCommand("usp_eliminar_usuario");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdUsuario", id);
            return ConexionBD.EjecutarSentencia(cmd);
        }

        public static List<Usuario> Listar()
        {
            List<Usuario> lista = new List<Usuario>();
            using (SqlConnection con = new SqlConnection(ConexionBD.cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_listar_usuarios", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Usuario()
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            Nombre = dr["Nombre"].ToString(),
                            Correo = dr["Correo"].ToString(),
                            Clave = dr["Clave"].ToString(),
                            Rol = dr["Rol"].ToString(),
                            Estado = Convert.ToBoolean(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public static List<Usuario> Obtener(int id)
        {
            List<Usuario> lista = new List<Usuario>();
            using (SqlConnection con = new SqlConnection(ConexionBD.cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_obtener_usuario", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", id);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Usuario()
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            Nombre = dr["Nombre"].ToString(),
                            Correo = dr["Correo"].ToString(),
                            Clave = dr["Clave"].ToString(),
                            Rol = dr["Rol"].ToString(),
                            Estado = Convert.ToBoolean(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }
    }
}