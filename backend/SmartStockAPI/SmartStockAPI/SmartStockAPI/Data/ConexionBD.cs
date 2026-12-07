using System;
using System.Data.SqlClient;
using System.Diagnostics;

namespace SmartStockAPI.Data
{
    public class ConexionBD
    {
        public static string cadenaConexion = @"Data Source=FABIAN\SQLEXPRESS;Initial Catalog=SmartStockAI;Integrated Security=True;";

        public static bool EjecutarSentencia(SqlCommand cmd)
        {
            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                try
                {
                    cmd.Connection = con;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error SQL: " + ex.Message);
                    return false;
                }
            }
        }
    }
}