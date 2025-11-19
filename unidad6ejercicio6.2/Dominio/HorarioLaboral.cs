namespace PonchadoRRHH.Dominio
{
   public class HorarioLaboral
{
    public TimeSpan HoraEntrada { get; set; } = new TimeSpan(8, 0, 0);
    public TimeSpan HoraSalida { get; set; } = new TimeSpan(17, 0, 0);

    public List<DayOfWeek> DiasLaborables { get; set; } = new List<DayOfWeek>
    {
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday
    };
}
}