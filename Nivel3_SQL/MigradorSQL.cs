using Microsoft.Data.SqlClient;

namespace Nivel3_SQL
{
    public class MigradorSql
    {
        private readonly string _connectionString;

        public MigradorSql(string connectionString)
        {
            _connectionString = connectionString;
        }

        // -------------------------------------------------------
        // TAREA 2: Lee el archivo binario e inserta en SQL Server
        // -------------------------------------------------------
        public async Task<int> MigrarDesdeArchivo(string archivoPath)
        {
            var gestor = new GestorArchivos(archivoPath);
            List<Ciudadano> ciudadanos = gestor.LeerTodos();

            int insertados = 0;

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            foreach (var c in ciudadanos)
            {
                // Evitar duplicados por llave primaria
                string checkQuery = "SELECT COUNT(*) FROM Ciudadanos WHERE Id = @Id";
                using var checkCmd = new SqlCommand(checkQuery, connection);
                checkCmd.Parameters.AddWithValue("@Id", c.Id);
                int existe = (int)await checkCmd.ExecuteScalarAsync();

                if (existe > 0) continue;

                // INSERT del registro
                string insertQuery = "INSERT INTO Ciudadanos (Id, Nombre, Edad) VALUES (@Id, @Nombre, @Edad)";
                using var insertCmd = new SqlCommand(insertQuery, connection);
                insertCmd.Parameters.AddWithValue("@Id", c.Id);
                insertCmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                insertCmd.Parameters.AddWithValue("@Edad", c.Edad);

                await insertCmd.ExecuteNonQueryAsync();
                insertados++;
            }

            return insertados;
        }

        // -------------------------------------------------------
        // TAREA 3: Consulta con SqlDataReader
        // -------------------------------------------------------
        public async Task<List<Ciudadano>> ConsultarTodos()
        {
            var lista = new List<Ciudadano>();

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            // no es necesario cerrar       la conexión explícitamente, el using lo hace automáticamente

            string query = "SELECT Id, Nombre, Edad FROM Ciudadanos ORDER BY Id";
            using var cmd = new SqlCommand(query, connection);
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                int id = reader.GetInt32(0);
                string nombre = reader.GetString(1);
                int edad = reader.GetInt32(2);

                lista.Add(new Ciudadano(id, nombre, edad));
            }

            return lista;
        }

        // Método para probar la conexión
        public async Task<bool> ProbarConexion()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}