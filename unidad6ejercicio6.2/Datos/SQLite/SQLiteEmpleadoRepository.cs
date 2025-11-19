using PonchadoRRHH.Dominio;
using Microsoft.Data.Sqlite;

namespace PonchadoRRHH.Datos.SQLite
{
    public class SQLiteEmpleadoRepository : IEmpleadoRepository
    {
        private const string ConnectionString = "Data Source=empleados.db";

        public SQLiteEmpleadoRepository()
        {
            Inicializar();
        }

        private void Inicializar()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Empleados (
                    Cedula TEXT PRIMARY KEY,
                    NombreCompleto TEXT,
                    Departamento TEXT,
                    Cargo TEXT,
                    FechaIngreso TEXT,
                    Activo INTEGER
                );
            ";
            command.ExecuteNonQuery();
        }

        public void Agregar(Empleado empleado)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Empleados (Cedula, NombreCompleto, Departamento, Cargo, FechaIngreso, Activo)
                VALUES ($cedula, $nombre, $depto, $cargo, $fecha, $activo);
            ";
            command.Parameters.AddWithValue("$cedula", empleado.Cedula);
            command.Parameters.AddWithValue("$nombre", empleado.NombreCompleto);
            command.Parameters.AddWithValue("$depto", empleado.Departamento);
            command.Parameters.AddWithValue("$cargo", empleado.Cargo);
            command.Parameters.AddWithValue("$fecha", empleado.FechaIngreso.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("$activo", empleado.Activo ? 1 : 0);
            command.ExecuteNonQuery();
        }

        public void Eliminar(string cedula)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Empleados WHERE Cedula = $cedula;";
            command.Parameters.AddWithValue("$cedula", cedula);
            command.ExecuteNonQuery();
        }


        public void Actualizar(Empleado empleado)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Empleados
                SET NombreCompleto = $nombre, Departamento = $departamento, Cargo = $cargo,
                    FechaIngreso = $fecha, Activo = $activo
                WHERE Cedula = $cedula;
            ";
            command.Parameters.AddWithValue("$cedula", empleado.Cedula);
            command.Parameters.AddWithValue("$nombre", empleado.NombreCompleto);
            command.Parameters.AddWithValue("$departamento", empleado.Departamento);
            command.Parameters.AddWithValue("$cargo", empleado.Cargo);
            command.Parameters.AddWithValue("$fecha", empleado.FechaIngreso.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("$activo", empleado.Activo ? 1 : 0);
            command.ExecuteNonQuery();
        }

#pragma warning disable CS8766 // La nulabilidad de los tipos de referencia del tipo de valor devuelto no coincide con el miembro implementado de forma implícita (posiblemente debido a los atributos de nulabilidad).
        public Empleado? BuscarPorCedula(string cedula)
#pragma warning restore CS8766 // La nulabilidad de los tipos de referencia del tipo de valor devuelto no coincide con el miembro implementado de forma implícita (posiblemente debido a los atributos de nulabilidad).
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Empleados WHERE Cedula = $cedula;";
            command.Parameters.AddWithValue("$cedula", cedula);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Empleado
                {
                    Cedula = reader.GetString(0),
                    NombreCompleto = reader.GetString(1),
                    Departamento = reader.GetString(2),
                    Cargo = reader.GetString(3),
                    FechaIngreso = DateTime.Parse(reader.GetString(4)),
                    Activo = reader.GetInt32(5) == 1
                };
            }

            return null;
        }

        public List<Empleado> ObtenerTodos()
        {
            var empleados = new List<Empleado>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Empleados;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                empleados.Add(new Empleado
                {
                    Cedula = reader.GetString(0),
                    NombreCompleto = reader.GetString(1),
                    Departamento = reader.GetString(2),
                    Cargo = reader.GetString(3),
                    FechaIngreso = DateTime.Parse(reader.GetString(4)),
                    Activo = reader.GetInt32(5) == 1
                });
            }

            return empleados;
        }
    }
}