using PonchadoRRHH.Dominio;

namespace PonchadoRRHH.Datos
{
    public interface IRegistroRepository
    {
        void RegistrarFichaje(RegistroFichaje fichaje);
        void EliminarFichaje(string cedula, DateTime fechaHora);
        List<RegistroFichaje> ObtenerPorEmpleado(string cedula);
        List<RegistroFichaje> ObtenerPorMes(string cedula, int mes, int anio);
    }
}