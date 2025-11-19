using PonchadoRRHH.Datos;
using PonchadoRRHH.Dominio;

namespace PonchadoRRHH.LogicaNegocio
{
    public class FichajeService
    {
        private readonly IRegistroRepository _registroRepo;
        private readonly IEmpleadoRepository _empleadoRepo;

        public FichajeService(IRegistroRepository registroRepo, IEmpleadoRepository empleadoRepo)
        {
            _registroRepo = registroRepo;
            _empleadoRepo = empleadoRepo;
        }

       public void FicharEntrada(string cedula)
{
    if (string.IsNullOrWhiteSpace(cedula) || cedula.Length < 1 || cedula.Length > 11 || !cedula.All(char.IsDigit))
        throw new Exception("La cédula debe tener entre 1 y 11 dígitos numéricos.");

    var empleado = _empleadoRepo.BuscarPorCedula(cedula);
    if (empleado == null || !empleado.Activo)
        throw new Exception("Empleado no válido o inactivo.");

    var ahora = DateTime.Now;
    if (!empleado.Horario.DiasLaborables.Contains(ahora.DayOfWeek))
        throw new Exception("Hoy no es día laborable para este empleado.");

    _registroRepo.RegistrarFichaje(new RegistroFichaje
    {
        CedulaEmpleado = cedula,
        FechaHora = ahora,
        Tipo = TipoFichaje.Entrada
    });
}

public void FicharSalida(string cedula)
{
    if (string.IsNullOrWhiteSpace(cedula) || cedula.Length < 1 || cedula.Length > 11 || !cedula.All(char.IsDigit))
        throw new Exception("La cédula debe tener entre 1 y 11 dígitos numéricos.");

    var empleado = _empleadoRepo.BuscarPorCedula(cedula);
    if (empleado == null || !empleado.Activo)
        throw new Exception("Empleado no válido o inactivo.");

    var ahora = DateTime.Now;
    _registroRepo.RegistrarFichaje(new RegistroFichaje
    {
        CedulaEmpleado = cedula,
        FechaHora = ahora,
        Tipo = TipoFichaje.Salida
    });
}

        public List<RegistroFichaje> ObtenerFichajesPorMes(string cedula, int mes, int anio)
        {
            return _registroRepo.ObtenerPorMes(cedula, mes, anio);
        }
    }
}