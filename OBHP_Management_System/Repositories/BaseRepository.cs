using Microsoft.Data.Sqlite;
using OBHP_Management_System.Repositories.Interfaces;

// This BaseRepository class provides the common database operations for all data types
// in the system (such as getting records, adding new ones, updating them, or marking
// them as deleted). 
//
// It uses a SQLite database and handles all the repeat work such as opening connections,
// running SQL queries, and converting database rows into C# objects.
//
// Other repositories (like VisitorRepository or EventRepository) inherit from this class
// and simply specify their table name, the insert/update SQL, and how to map database
// data into their model. This avoids repeating the same database code everywhere and
// keeps the project cleaner, easier to maintain, and less error-prone.


namespace OBHP_Management_System.Repositories
{
    public abstract class BaseRepository<T> : IRepository<T> where T : class
    {
        protected readonly string _connectionString;

        protected BaseRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Abstract methods that concrete repositories must implement
        protected abstract T MapFromReader(SqliteDataReader reader);
        protected abstract string TableName { get; }
        protected abstract string InsertQuery { get; }
        protected abstract string UpdateQuery { get; }
        protected abstract void AddParameters(SqliteCommand command, T entity);

        public virtual async Task<List<T>> GetAllAsync()
        {
            var items = new List<T>();
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = $"SELECT * FROM {TableName} WHERE IsActive = 1";
            using var command = new SqliteCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                items.Add(MapFromReader(reader));
            }
            return items;
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = $"SELECT * FROM {TableName} WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapFromReader(reader);
            }
            return null;
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqliteCommand(InsertQuery, connection);
            AddParameters(command, entity);

            var result = await command.ExecuteScalarAsync();
            var id = Convert.ToInt32(result);

            return await GetByIdAsync(id) ?? entity;
        }

        public virtual async Task<bool> UpdateAsync(T entity)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqliteCommand(UpdateQuery, connection);
            AddParameters(command, entity);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = $"UPDATE {TableName} SET IsActive = 0 WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
    }
}
