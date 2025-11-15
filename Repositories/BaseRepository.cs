using Microsoft.Data.Sqlite;
using OBHP_Management_System.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OBHP_Management_System.Repositories
{
    public abstract class BaseRepository<T> : IRepository<T> where T : class
    {
        protected readonly string _connectionString;

        protected BaseRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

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