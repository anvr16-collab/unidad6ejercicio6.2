using PonchadoRRHH.Datos;
using PonchadoRRHH.LogicaNegocio;

namespace PonchadoRRHH.Presentacion
{
    public class MenuPrincipal
    {
        private readonly EmpleadoService _empleadoService;
        private readonly FichajeService _fichajeService;

        public MenuPrincipal((IEmpleadoRepository empleadoRepo, IRegistroRepository registroRepo) repos)
        {
            _empleadoService = new EmpleadoService(repos.empleadoRepo);
            _fichajeService = new FichajeService(repos.registroRepo, repos.empleadoRepo);
        }

        public void Mostrar()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE ASISTENCIA RRHH ===");
                Console.WriteLine("1. Gestión de Empleados");
                Console.WriteLine("2. Fichaje de Entrada/Salida");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                var opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        new MenuEmpleado(_empleadoService).Mostrar();
                        break;
                    case "2":
                        new MenuFichaje(_fichajeService).Mostrar();
                        break;
                    case "3":
                        Console.WriteLine("Saliendo del sistema...");
                        return;
                    default:
                        Console.WriteLine("Opción inválida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}