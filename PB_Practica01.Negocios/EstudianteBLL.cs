using PB_Practica01.Datos;
using System.Collections.Generic;

namespace PB_Practica01.Negocios
{
    public class EstudianteBLL
    {
        
        private readonly EstudianteDAL _dal = new EstudianteDAL();

        public string Registrar(Estudiante e)
        {
           
            if (string.IsNullOrWhiteSpace(e.Nombre) ||
                string.IsNullOrWhiteSpace(e.Apellido) ||
                string.IsNullOrWhiteSpace(e.Matricula) ||
                string.IsNullOrWhiteSpace(e.Carrera))
            {
                return "ERROR: Todos los campos son obligatorios.";
            }

            if (e.Matricula.Length < 5)
            {
                return "ERROR: La matrícula debe tener al menos 5 caracteres.";
            }

            bool ok = _dal.Insertar(e);
            return ok
                ? "OK: Estudiante registrado exitosamente."
                : "ERROR: No se pudo guardar en la base de datos.";
        }

        public List<Estudiante> ObtenerTodos()
        {
            return _dal.ObtenerTodos();
        }
    }
}