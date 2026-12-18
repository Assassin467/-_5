using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Data.Entity;
using Shared;

namespace DataAccessLayer
{
    /// <summary>
    /// Универсальный репозиторий для работы с базой данных через Entity Framework.
    /// </summary>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        private readonly DataContext _context;
        /// <summary>
        /// Инициализирует новый экземпляр репозитория.
        /// </summary>
        public EntityRepository(DataContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));

        }
        /// <summary>
        /// Добавляет новую сущность в базу данных.
        /// </summary>
        public void Create(T obj)
        {
            _context.Set<T>().Add(obj);
            _context.SaveChanges();
        }
        /// <summary>
        /// Возвращает список всех сущностей из базы данных.
        /// </summary>
        public IEnumerable<T> ReadAll()
        {
            return _context.Set<T>().ToList();
        }
        /// <summary>
        /// Находит сущность по её уникальному идентификатору.
        /// </summary>
        public T ReadById(int id)
        {
            return _context.Set<T>().FirstOrDefault(x => x.Id == id);
        }
        /// <summary>
        /// Обновляет данные существующей сущности в базе данных.
        /// </summary>
        public void Update(T obj)
        {
            var origin = _context.Set<T>().FirstOrDefault(x => x.Id == obj.Id);
            if (origin != null)
            {
                _context.Entry(origin).CurrentValues.SetValues(obj);
                _context.SaveChanges();
            }
        }
        /// <summary>
        /// Удаляет сущность из базы данных.
        /// </summary>
        public void Delete(T obj)
        {
            var origin = _context.Set<T>().FirstOrDefault(x => x.Id == obj.Id);
            if (origin != null)
            {
                _context.Set<T>().Remove(origin);
                _context.SaveChanges();
            }
        }
    }
}
