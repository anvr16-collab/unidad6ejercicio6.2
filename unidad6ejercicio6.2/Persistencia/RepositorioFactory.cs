using PonchadoRRHH.Datos;
using PonchadoRRHH.Datos.Archivo;
using PonchadoRRHH.Datos.SQLite;
using PonchadoRRHH;

namespace PonchadoRRHH.Persistencia
{
    public class RepositorioFactory
    {
        public (IEmpleadoRepository empleadoRepo, IRegistroRepository registroRepo) SeleccionarRepositorio()
        {
            var opcion = AppConfig.SeleccionarModoPersistencia();

            return opcion switch
            {
                "1" => (
                    new ArchivoEmpleadoRepository(),
                    new ArchivoRegistroRepository()
                ),
                "2" => (
                    new SQLiteEmpleadoRepository(),
                    new SQLiteRegistroRepository()
                ),
                _ => throw new Exception("Opción inválida. Reinicie el programa.")
            };
        }
    }
}