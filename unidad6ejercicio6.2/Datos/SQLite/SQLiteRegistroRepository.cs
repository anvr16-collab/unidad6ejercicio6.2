using PonchadoRRHH.Dominio;
using Microsoft.Data.Sqlite;

namespace PonchadoRRHH.Datos.SQLite
{
    public class SQLiteRegistroRepository : IRegistroRepository
    {
        private const string ConnectionString = "Data Source=empleados.db";

        public SQLiteRegistroRepository()
        {
            Inicializar();
        }

        private void Inicializar()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Fichajes (
                    CedulaEmpleado TEXT,
                    FechaHora TEXT,
                    Tipo TEXT
                );
            ";
            command.ExecuteNonQuery();
        }

        public void RegistrarFichaje(RegistroFichaje fichaje)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Fichajes (CedulaEmpleado, FechaHora, Tipo)
                VALUES ($cedula, $fechaHora, $tipo);
            ";
            command.Parameters.AddWithValue("$cedula", fichaje.CedulaEmpleado);
            command.Parameters.AddWithValue("$fechaHora", fichaje.FechaHora.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("$tipo", fichaje.Tipo.ToString());
            command.ExecuteNonQuery();
        }

        public void EliminarFichaje(string cedula, DateTime fechaHora)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                DELETE FROM Fichajes
                WHERE CedulaEmpleado = $cedula AND FechaHora = $fechaHora;
            ";
            command.Parameters.AddWithValue("$cedula", cedula);
            command.Parameters.AddWithValue("$fechaHora", fechaHora.ToString("yyyy-MM-dd HH:mm:ss"));
            command.ExecuteNonQuery();
        }

        public List<RegistroFichaje> ObtenerPorEmpleado(string cedula)
        {
            var lista = new List<RegistroFichaje>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT FechaHora, Tipo FROM Fichajes
                WHERE CedulaEmpleado = $cedula
                ORDER BY FechaHora;
            ";
            command.Parameters.AddWithValue("$cedula", cedula);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new RegistroFichaje
                {
                    CedulaEmpleado = cedula,
                    FechaHora = DateTime.Parse(reader.GetString(0)),
                    Tipo = Enum.Parse<TipoFichaje>(reader.GetString(1))
                });
            }

            return lista;
        }

        public List<RegistroFichaje> ObtenerPorMes(string cedula, int mes, int anio)
        {
            return ObtenerPorEmpleado(cedula)
                .Where(r => r.FechaHora.Month == mes && r.FechaHora.Year == anio)
                .ToList();
        }
    }
}