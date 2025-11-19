namespace PonchadoRRHH
{
    public static class AppConfig
    {
        public static string SeleccionarModoPersistencia()
        {
            Console.WriteLine("Seleccione el tipo de almacenamiento:");
            Console.WriteLine("1. Archivo plano (JSON)");
            Console.WriteLine("2. Base de datos SQLite");
            Console.Write("Opción: ");
            return Console.ReadLine();
        }
    }
}