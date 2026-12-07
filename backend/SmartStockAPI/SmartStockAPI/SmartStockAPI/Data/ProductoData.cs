using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SmartStockAPI.Models;

namespace SmartStockAPI.Data
{
    public class ProductoData
    {
        public static bool Registrar(Producto o)
        {
            SqlCommand cmd = new SqlCommand("usp_registrar_producto");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdCategoria", o.IdCategoria);
            cmd.Parameters.AddWithValue("@Nombre", o.Nombre);
            cmd.Parameters.AddWithValue("@Precio", o.Precio);
            cmd.Parameters.AddWithValue("@StockActual", o.StockActual);
            cmd.Parameters.AddWithValue("@PromedioVentaDiaria", o.PromedioVentaDiaria);
            cmd.Parameters.AddWithValue("@DiasReposicion", o.DiasReposicion);
            cmd.Parameters.AddWithValue("@StockSeguridad", o.StockSeguridad);
            return ConexionBD.EjecutarSentencia(cmd);
        }

        public static bool Actualizar(Producto o)
        {
            SqlCommand cmd = new SqlCommand("usp_actualizar_producto");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdProducto", o.IdProducto);
            cmd.Parameters.AddWithValue("@IdCategoria", o.IdCategoria);
            cmd.Parameters.AddWithValue("@Nombre", o.Nombre);
            cmd.Parameters.AddWithValue("@Precio", o.Precio);
            cmd.Parameters.AddWithValue("@StockActual", o.StockActual);
            cmd.Parameters.AddWithValue("@PromedioVentaDiaria", o.PromedioVentaDiaria);
            cmd.Parameters.AddWithValue("@DiasReposicion", o.DiasReposicion);
            cmd.Parameters.AddWithValue("@StockSeguridad", o.StockSeguridad);
            return ConexionBD.EjecutarSentencia(cmd);
        }

        public static bool Eliminar(int id)
        {
            SqlCommand cmd = new SqlCommand("usp_eliminar_producto");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdProducto", id);
            return ConexionBD.EjecutarSentencia(cmd);
        }

        public static List<Producto> Listar()
        {
            List<Producto> lista = new List<Producto>();
            using (SqlConnection con = new SqlConnection(ConexionBD.cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_listar_productos", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read()) { lista.Add(Mapear(dr)); }
                }
            }
            return lista;
        }

        public static List<Producto> Obtener(int id)
        {
            List<Producto> lista = new List<Producto>();
            using (SqlConnection con = new SqlConnection(ConexionBD.cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("usp_obtener_producto", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", id);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read()) { lista.Add(Mapear(dr)); }
                }
            }
            return lista;
        }

        private static Producto Mapear(SqlDataReader dr)
        {
            return new Producto()
            {
                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                NombreCategoria = dr["NombreCategoria"].ToString(),
                Nombre = dr["Nombre"].ToString(),
                Precio = Convert.ToDecimal(dr["Precio"]),
                StockActual = Convert.ToInt32(dr["StockActual"]),
                PromedioVentaDiaria = Convert.ToDecimal(dr["PromedioVentaDiaria"]),
                DiasReposicion = Convert.ToInt32(dr["DiasReposicion"]),
                StockSeguridad = Convert.ToInt32(dr["StockSeguridad"]),
                PuntoReorden = Convert.ToInt32(dr["PuntoReorden"]),
                EstadoStock = dr["EstadoStock"].ToString(),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }
    }
}