namespace PonchadoRRHH.Dominio
{
    public class RegistroFichaje
    {
        public string? CedulaEmpleado { get; set; }
        public DateTime FechaHora { get; set; }
        public TipoFichaje Tipo { get; set; } // Entrada o Salida
    }

    public enum TipoFichaje
    {
        Entrada,
        Salida
    }
}