using PonchadoRRHH.Datos;
using PonchadoRRHH.Dominio;

namespace PonchadoRRHH.LogicaNegocio
{
    public class EmpleadoService
    {
        private readonly IEmpleadoRepository _repositorio;

        public EmpleadoService(IEmpleadoRepository repositorio)
        {
            _repositorio = repositorio;
        }



        public void RegistrarEmpleado(Empleado empleado)
        {
            if (_repositorio.BuscarPorCedula(empleado.Cedula) != null)
                throw new Exception("Ya existe un empleado con esa cédula.");

            _repositorio.Agregar(empleado);
        }

        public void ActualizarEmpleado(Empleado empleado)
        {
            _repositorio.Actualizar(empleado);
        }

        public void EliminarEmpleado(string cedula)
        {
         var empleado = _repositorio.BuscarPorCedula(cedula);
            if (empleado == null)
             {
                 Console.WriteLine("No se encontró un empleado con esa cédula.");
                 return;
            }

                _repositorio.Eliminar(cedula);
                Console.WriteLine("Empleado eliminado correctamente.");
        }


        public Empleado BuscarEmpleado(string cedula)
        {
            return _repositorio.BuscarPorCedula(cedula);
        }

        public List<Empleado> ListarEmpleados()
        {
            return _repositorio.ObtenerTodos();
        }

        public Empleado BuscarPorCedula(string cedula)
        {
             return _repositorio.BuscarPorCedula(cedula);
        }
    }
}