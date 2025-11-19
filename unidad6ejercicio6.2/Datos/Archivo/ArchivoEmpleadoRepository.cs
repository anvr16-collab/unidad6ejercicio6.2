using PonchadoRRHH.Dominio;
using System.Text.Json;

namespace PonchadoRRHH.Datos.Archivo
{
    public class ArchivoEmpleadoRepository : IEmpleadoRepository
    {
        private const string RutaArchivo = "empleados.json";

        public void Agregar(Empleado empleado)
        {
            var empleados = ObtenerTodos();
            empleados.Add(empleado);
            Guardar(empleados);
        }

        public void Actualizar(Empleado empleado)
        {
            var empleados = ObtenerTodos();
            var index = empleados.FindIndex(e => e.Cedula == empleado.Cedula);
            if (index != -1)
            {
                empleados[index] = empleado;
                Guardar(empleados);
            }
        }

        public void Eliminar(string cedula)
        {
            var empleados = ObtenerTodos();
            empleados.RemoveAll(e => e.Cedula == cedula);
            Guardar(empleados);
        }

        public Empleado BuscarPorCedula(string cedula)
        {
            return ObtenerTodos().FirstOrDefault(e => e.Cedula == cedula);
        }

        public List<Empleado> ObtenerTodos()
        {
            if (!File.Exists(RutaArchivo)) return new List<Empleado>();
            var json = File.ReadAllText(RutaArchivo);
            return JsonSerializer.Deserialize<List<Empleado>>(json) ?? new List<Empleado>();
        }

        private void Guardar(List<Empleado> empleados)
        {
            var json = JsonSerializer.Serialize(empleados, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(RutaArchivo, json);
        }
    }
}