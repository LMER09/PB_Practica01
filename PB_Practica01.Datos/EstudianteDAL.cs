using Microsoft.Data.SqlClient;
using System.Collections.Generic;


namespace PB_Practica01.Datos
{
    public class EstudianteDAL
    {
        
        public bool Insertar(Estudiante e)
        {
            using (var con = ConexionDB.ObtenerConexion())
            using (var cmd = new SqlCommand(@"
                INSERT INTO Estudiantes (Nombre, Apellido, Matricula, Carrera)
                VALUES (@Nombre, @Apellido, @Matricula, @Carrera)", con))
            {
                
                cmd.Parameters.AddWithValue("@Nombre", e.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", e.Apellido);
                cmd.Parameters.AddWithValue("@Matricula", e.Matricula);
                cmd.Parameters.AddWithValue("@Carrera", e.Carrera);

                int filas = cmd.ExecuteNonQuery();
                return filas > 0;  
            }
        }

        
        public List<Estudiante> ObtenerTodos()
        {
            var lista = new List<Estudiante>();

            using (var con = ConexionDB.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT Id, Nombre, Apellido, Matricula, Carrera FROM Estudiantes", con))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(new Estudiante
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Apellido = reader.GetString(2),
                        Matricula = reader.GetString(3),
                        Carrera = reader.GetString(4)
                    });
                }
            }
            return lista;
        }
    }
}
