using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Предоставляет согласованный доступ к репозиториям основных сущностей приложения.</summary>
    /// <typeparam name="TProduct">Тип доменного объекта продукта.</typeparam>
    /// <typeparam name="TEatenEntry">Тип доменного объекта записи о съеденном.</typeparam>
    /// <typeparam name="TUserProfile">Тип доменного объекта профиля пользователя.</typeparam>
    public interface IUnitOfWork<TProduct, TEatenEntry, TUserProfile>
        where TProduct : IDomainObject, new()
        where TEatenEntry : IDomainObject, new()
        where TUserProfile : IDomainObject, new()
    {
        /// <summary>Получает репозиторий продуктов.</summary>
        IRepository<TProduct> Products { get; }
        /// <summary>Получает репозиторий записей о съеденном.</summary>
        IRepository<TEatenEntry> EatenEntries { get; }
        /// <summary>Получает репозиторий профилей пользователей.</summary>
        IRepository<TUserProfile> UserProfiles { get; }
    }
}
