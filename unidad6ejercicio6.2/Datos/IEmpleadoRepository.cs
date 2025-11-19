using PonchadoRRHH.Dominio;

namespace PonchadoRRHH.Datos
{
    public interface IEmpleadoRepository
    {
        void Agregar(Empleado empleado);
        void Actualizar(Empleado empleado);
        void Eliminar(string cedula);
        Empleado BuscarPorCedula(string cedula);
        List<Empleado> ObtenerTodos();
    }
}