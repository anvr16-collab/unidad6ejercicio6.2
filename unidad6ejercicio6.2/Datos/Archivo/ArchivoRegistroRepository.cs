using PonchadoRRHH.Dominio;
using System.Text.Json;

namespace PonchadoRRHH.Datos.Archivo
{
    public class ArchivoRegistroRepository : IRegistroRepository
    {
        private const string RutaArchivo = "fichajes.json";

        public void RegistrarFichaje(RegistroFichaje fichaje)
        {
            var registros = ObtenerTodos();
            registros.Add(fichaje);
            Guardar(registros);
        }

        public void EliminarFichaje(string cedula, DateTime fechaHora)
        {
            var registros = ObtenerTodos();
            registros.RemoveAll(r => r.CedulaEmpleado == cedula && r.FechaHora == fechaHora);
            Guardar(registros);
        }

        public List<RegistroFichaje> ObtenerPorEmpleado(string cedula)
        {
            return ObtenerTodos().Where(r => r.CedulaEmpleado == cedula).ToList();
        }

        public List<RegistroFichaje> ObtenerPorMes(string cedula, int mes, int anio)
        {
            return ObtenerPorEmpleado(cedula)
                .Where(r => r.FechaHora.Month == mes && r.FechaHora.Year == anio)
                .ToList();
        }

        private List<RegistroFichaje> ObtenerTodos()
        {
            if (!File.Exists(RutaArchivo)) return new List<RegistroFichaje>();
            var json = File.ReadAllText(RutaArchivo);
            return JsonSerializer.Deserialize<List<RegistroFichaje>>(json) ?? new List<RegistroFichaje>();
        }

        private void Guardar(List<RegistroFichaje> registros)
        {
            var json = JsonSerializer.Serialize(registros, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(RutaArchivo, json);
        }
    }
}