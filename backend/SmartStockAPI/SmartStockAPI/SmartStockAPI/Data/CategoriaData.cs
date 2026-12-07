using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SmartStockAPI.Models;

namespace SmartStockAPI.Data
{
    public class CategoriaData
    {
        public static bool Registrar(Categoria o)
        {
            SqlCommand cmd = new SqlCommand("usp_registrar_categoria");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Nombre", o.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", o.Descripcion ?? "");
            return ConexionBD.EjecutarSentencia(cmd);
        }

        public static bool Actualizar(Categoria o)
        {
            SqlCommand cmd = new SqlCommand("usp_actualizar_categoria");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdCategoria", o.IdCategoria);
            cmd.Parameters.AddWithValue("@Nombre", o.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", o.Descripcion ?? "");
            return ConexionBD.EjecutarSentencia(cmd);
        }

        public static bool Eliminar(int id)
        {
            SqlCommand cmd = new SqlCommand("usp_eliminar_categoria");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdCategoria", id);
            return ConexionBD.EjecutarSentencia(cmd);
        }

        public static List<Categoria> Listar()
        {
            List<Categoria> lista = new List<Categoria>();
            using (SqlConnection con = new SqlConnection(ConexionBD.cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_listar_categorias", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Categoria()
                        {
                            IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                            Nombre = dr["Nombre"].ToString(),
                            Descripcion = dr["Descripcion"].ToString(),
                            Estado = Convert.ToBoolean(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public static List<Categoria> Obtener(int id)
        {
            List<Categoria> lista = new List<Categoria>();
            using (SqlConnection con = new SqlConnection(ConexionBD.cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_obtener_categoria", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCategoria", id);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Categoria()
                        {
                            IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                            Nombre = dr["Nombre"].ToString(),
                            Descripcion = dr["Descripcion"].ToString(),
                            Estado = Convert.ToBoolean(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }
    }
}