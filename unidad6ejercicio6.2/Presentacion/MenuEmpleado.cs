using System;
using PonchadoRRHH.LogicaNegocio;
using PonchadoRRHH.Dominio;

namespace PonchadoRRHH.Presentacion
{
    public class MenuEmpleado
    {
        private readonly EmpleadoService servicio;

        public MenuEmpleado(EmpleadoService servicio)
        {
            this.servicio = servicio;
        }

        public void Mostrar()
        {
            string opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== Menú de Gestión de Empleados ===");
                Console.WriteLine("1. Registrar nuevo empleado");
                Console.WriteLine("2. Actualizar datos de empleado");
                Console.WriteLine("3. Eliminar empleado");
                Console.WriteLine("4. Buscar empleado por cédula");
                Console.WriteLine("5. Listar todos los empleados");
                Console.WriteLine("6. Volver al menú principal");
                Console.Write("Seleccione una opción: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        RegistrarEmpleado();
                        break;
                    case "2":
                        ActualizarEmpleado();
                        break;
                    case "3":
                        EliminarEmpleado();
                        break;
                    case "4":
                        BuscarEmpleado();
                        break;
                    case "5":
                        ListarEmpleados();
                        break;
                }

                if (opcion != "6")
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != "6");
        }

        private void RegistrarEmpleado()
        {
            Console.WriteLine("\n--- Registro de Empleado ---");
            Console.Write("Cédula: ");
            string cedula = Console.ReadLine();
            Console.Write("Nombre completo: ");
            string nombre = Console.ReadLine();
            Console.Write("Departamento: ");
            string departamento = Console.ReadLine();
            Console.Write("Cargo: ");
            string cargo = Console.ReadLine();
            Console.Write("Fecha de ingreso (yyyy-MM-dd): ");
            string fechaTexto = Console.ReadLine();
            Console.Write("¿Está activo? (s/n): ");
            bool activo = Console.ReadLine().ToLower() == "s";

            if (!DateTime.TryParse(fechaTexto, out DateTime fechaIngreso))
            {
                Console.WriteLine("Fecha inválida.");
                return;
            }

            var empleado = new Empleado
            {
                Cedula = cedula,
                NombreCompleto = nombre,
                Departamento = departamento,
                Cargo = cargo,
                FechaIngreso = fechaIngreso,
                Activo = activo
            };

            try
            {
                servicio.RegistrarEmpleado(empleado);
                Console.WriteLine("Empleado registrado exitosamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void ActualizarEmpleado()
        {
            Console.WriteLine("\n--- Actualización de Empleado ---");
            Console.Write("Ingrese la cédula del empleado: ");
            string cedula = Console.ReadLine();

            var existente = servicio.BuscarPorCedula(cedula);
            if (existente == null)
            {
                Console.WriteLine("Empleado no encontrado.");
                return;
            }

            Console.Write($"Nombre completo ({existente.NombreCompleto}): ");
            string nombre = Console.ReadLine();
            Console.Write($"Departamento ({existente.Departamento}): ");
            string departamento = Console.ReadLine();
            Console.Write($"Cargo ({existente.Cargo}): ");
            string cargo = Console.ReadLine();
            Console.Write($"Fecha de ingreso ({existente.FechaIngreso:yyyy-MM-dd}): ");
            string fechaTexto = Console.ReadLine();
            Console.Write($"¿Está activo? ({(existente.Activo ? "s" : "n")}): ");
            bool activo = Console.ReadLine().ToLower() == "s";

            if (!DateTime.TryParse(fechaTexto, out DateTime fechaIngreso))
            {
                fechaIngreso = existente.FechaIngreso;
            }

            var actualizado = new Empleado
            {
                Cedula = cedula,
                NombreCompleto = string.IsNullOrWhiteSpace(nombre) ? existente.NombreCompleto : nombre,
                Departamento = string.IsNullOrWhiteSpace(departamento) ? existente.Departamento : departamento,
                Cargo = string.IsNullOrWhiteSpace(cargo) ? existente.Cargo : cargo,
                FechaIngreso = fechaIngreso,
                Activo = activo
            };

            servicio.ActualizarEmpleado(actualizado);
            Console.WriteLine("Empleado actualizado correctamente.");
        }

        private void EliminarEmpleado()
        {
            Console.WriteLine("\n--- Eliminación de Empleado ---");
            Console.Write("Ingrese la cédula del empleado a eliminar: ");
            string cedula = Console.ReadLine();

            servicio.EliminarEmpleado(cedula);
        }

        private void BuscarEmpleado()
        {
            Console.WriteLine("\n--- Búsqueda de Empleado ---");
            Console.Write("Ingrese la cédula: ");
            string cedula = Console.ReadLine();

            var empleado = servicio.BuscarPorCedula(cedula);
            if (empleado == null)
            {
                Console.WriteLine("Empleado no encontrado.");
                return;
            }

            Console.WriteLine($"\nCédula: {empleado.Cedula}");
            Console.WriteLine($"Nombre: {empleado.NombreCompleto}");
            Console.WriteLine($"Departamento: {empleado.Departamento}");
            Console.WriteLine($"Cargo: {empleado.Cargo}");
            Console.WriteLine($"Fecha de ingreso: {empleado.FechaIngreso:yyyy-MM-dd}");
            Console.WriteLine($"Activo: {(empleado.Activo ? "Sí" : "No")}");
        }

        private void ListarEmpleados()
        {
            Console.WriteLine("\n--- Lista de Empleados ---");
            var lista = servicio.ListarEmpleados();

            if (lista.Count == 0)
            {
                Console.WriteLine("No hay empleados registrados.");
                return;
            }

            foreach (var emp in lista)
            {
                Console.WriteLine($"- {emp.Cedula} | {emp.NombreCompleto} | {emp.Departamento} | {emp.Cargo} | {emp.FechaIngreso:yyyy-MM-dd} | {(emp.Activo ? "Activo" : "Inactivo")}");
            }
        }
    }
}