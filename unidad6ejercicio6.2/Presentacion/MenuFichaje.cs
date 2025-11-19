using PonchadoRRHH.LogicaNegocio;

namespace PonchadoRRHH.Presentacion
{
    public class MenuFichaje
    {
        private readonly FichajeService _servicio;

        public MenuFichaje(FichajeService servicio)
        {
            _servicio = servicio;
        }

        public void Mostrar()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== FICHAJE DE ENTRADA/SALIDA ===");
                Console.WriteLine("1. Fichar entrada");
                Console.WriteLine("2. Fichar salida");
                Console.WriteLine("3. Ver fichajes del mes");
                Console.WriteLine("4. Volver");
                Console.Write("Opción: ");
                var opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        FicharEntrada();
                        break;
                    case "2":
                        FicharSalida();
                        break;
                    case "3":
                        VerFichajesMensuales();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
            }
        }

        private void FicharEntrada()
        {
            Console.Write("Ingrese su cédula: ");
            var cedula = Console.ReadLine();

            try
            {
                _servicio.FicharEntrada(cedula);
                Console.WriteLine("Entrada registrada correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void FicharSalida()
        {
            Console.Write("Ingrese su cédula: ");
            var cedula = Console.ReadLine();

            try
            {
                _servicio.FicharSalida(cedula);
                Console.WriteLine("Salida registrada correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void VerFichajesMensuales()
        {
            Console.Write("Ingrese su cédula: ");
            var cedula = Console.ReadLine();
            Console.Write("Mes (1-12): ");
            var mes = int.Parse(Console.ReadLine());
            Console.Write("Año: ");
            var anio = int.Parse(Console.ReadLine());

            var registros = _servicio.ObtenerFichajesPorMes(cedula, mes, anio);
            if (registros.Count == 0)
            {
                Console.WriteLine("No hay registros para ese mes.");
                return;
            }

            foreach (var r in registros)
            {
                Console.WriteLine($"{r.FechaHora:yyyy-MM-dd HH:mm:ss} - {r.Tipo}");
            }
        }
    }
}