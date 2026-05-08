using Microsoft.Data.SqlClient;

namespace PB_Practica01.Datos
{
    public class ConexionDB
    {
       
        private static readonly string _cadena =
            @"Server=.;Database=DB_Practica01;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            var conexion = new SqlConnection(_cadena);
            conexion.Open();
            return conexion;
        }
    }
}