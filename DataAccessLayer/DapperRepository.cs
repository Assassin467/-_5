using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Model;
using Shared;

namespace DataAccessLayer
{
    /// <summary>
    /// Универсальный репозиторий для работы с базой данных через Dapper.
    /// </summary>
    public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        private readonly string _connectionString;
        private readonly string _tableName;
        /// <summary>
        /// Инициализирует новый экземпляр репозитория Dapper.
        /// </summary>
        public DapperRepository(string connectionString)
        {
            _connectionString = connectionString;
            if (typeof(T) == typeof(Product))
                _tableName = "Products";
            else if (typeof(T) == typeof(EatenEntry))
                _tableName = "EatenEntries";
            else if (typeof(T) == typeof(UserProfile))
                _tableName = "UserProfiles";
            else
                _tableName = typeof(T).Name + "s";
        }
        /// <summary>
        /// Выполняет SQL-скрипт без возврата данных.
        /// </summary>
        private void UseScript(string script)
        {
            if (!string.IsNullOrEmpty(script))
            {
                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    db.Execute(script);
                }
            }
        }
        /// <summary>
        /// Добавляет новую сущность в базу данных.
        /// </summary>
        public void Create(T obj)
        {
            var properties = typeof(T).GetProperties().Where(p => p.Name != "Id").Where(p => p.PropertyType.IsPrimitive || p.PropertyType == typeof(string)).ToList();

            var columnNames = string.Join(", ", properties.Select(p => p.Name));
            var parameterNames = string.Join(", ", properties.Select(p => "@" + p.Name));

            string script = $"INSERT INTO {_tableName} ({columnNames}) OUTPUT INSERTED.Id VALUES ({parameterNames})";

            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                int insertedId = db.Query<int>(script, obj).First();
                obj.Id = insertedId;
            }
        }
        /// <summary>
        /// Удаляет сущность из базы данных.
        /// </summary>
        public void Delete(T obj)
        {
            string script = "DELETE FROM " + _tableName + " WHERE Id = " + obj.Id;
            UseScript(script);
        }
        /// <summary>
        /// Возвращает список всех сущностей из базы данных.
        /// </summary>
        public IEnumerable<T> ReadAll()
        {
            List<T> entities;

            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                entities = db.Query<T>("SELECT * FROM " + _tableName).ToList();
            }

            return entities;
        }
        /// <summary>
        /// Находит сущность по её уникальному идентификатору.
        /// </summary>
        public T ReadById(int id)
        {
            T entity;

            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                entity = db.Query<T>("SELECT * FROM " + _tableName + " WHERE Id = " + id).FirstOrDefault();
            }

            return entity;
        }
        /// <summary>
        /// Обновляет данные существующей сущности в базе данных.
        /// </summary>
        public void Update(T obj)
        {
            var properties = typeof(T).GetProperties().Where(p => p.Name != "Id" && (p.PropertyType.IsPrimitive || p.PropertyType == typeof(string)));

            var updateParts = properties.Select(p => {
                var val = p.GetValue(obj);

                if (p.PropertyType == typeof(string))
                    return p.Name + " = N'" + val + "'";

                if (p.PropertyType == typeof(bool))
                    return p.Name + " = " + ((bool)val ? "1" : "0");

                return p.Name + " = " + val.ToString().Replace(',', '.');
            });

            string fieldsScript = string.Join(", ", updateParts);
            string script = "UPDATE " + _tableName + " SET " + fieldsScript + " WHERE Id = " + obj.Id;
            UseScript(script);
        }
    }
}
