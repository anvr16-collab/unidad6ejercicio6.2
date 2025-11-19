namespace PonchadoRRHH.Dominio
{
    public class Empleado
    {
        public string Cedula { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty ;
        public string Cargo { get; set; } = string.Empty ;
        public DateTime FechaIngreso { get; set; }
        public bool Activo { get; set; }
        public HorarioLaboral Horario { get; set; } = new HorarioLaboral();
    }
}