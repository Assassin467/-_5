using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Определяет стандартные операции доступа к хранилищу для объектов заданного типа.</summary>
    /// <typeparam name="T">Тип сохраняемого доменного объекта.</typeparam>
    public interface IRepository<T> where T : IDomainObject, new()
    {
        /// <summary>Добавляет объект в хранилище.</summary>
        /// <param name="obj">Объект, который необходимо сохранить.</param>
        void Create(T obj);

        /// <summary>Возвращает все объекты заданного типа из хранилища.</summary>
        /// <returns>Перечисление объектов; пустое перечисление, если данных нет.</returns>
        IEnumerable<T> ReadAll();

        /// <summary>Находит объект по уникальному идентификатору.</summary>
        /// <param name="id">Идентификатор объекта.</param>
        /// <returns>Найденный объект или null, если объект отсутствует.</returns>
        T ReadById(int id);

        /// <summary>Обновляет сохранённый объект.</summary>
        /// <param name="obj">Объект с идентификатором и новыми значениями свойств.</param>
        void Update(T obj);

        /// <summary>Удаляет объект из хранилища.</summary>
        /// <param name="obj">Объект, который необходимо удалить.</param>
        void Delete(T obj);
    }
}
