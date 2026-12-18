using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ninject.Modules;
using Model;
using Shared;

namespace DataAccessLayer
{
    /// <summary>
    /// Модуль конфигурации DI-контейнера Ninject.
    /// Отвечает за регистрацию зависимостей и выбор конкретной реализации 
    /// слоя доступа к данным (Entity Framework или Dapper).
    /// </summary>
    public class AppConfigModule : NinjectModule
    {
        private readonly string _connectionString;
        private readonly bool _useEntityFramework;
        public AppConfigModule(bool useEntityFramework, string connectionString = null)
        {
            _useEntityFramework = useEntityFramework;
            _connectionString = connectionString;
        }
        /// <summary>
        /// Загружает привязки зависимостей в контейнер.
        /// В зависимости от выбранной технологии (EF или Dapper) регистрирует
        /// соответствующую реализацию IUnitOfWork в качестве Singleton.
        /// </summary>
        public override void Load()
        {
            if (_useEntityFramework)
            {
                Bind<IUnitOfWork<Product, EatenEntry, UserProfile>>().To<EntityUnitOfWork>().InSingletonScope();
            }
            else
            {
                Bind<IUnitOfWork<Product, EatenEntry, UserProfile>>().ToConstructor(ctx => new DapperUnitOfWork(_connectionString)).InSingletonScope();
            }
            Bind<ILogic>().To<Logic>();
            Bind<IModel>().To<Logic>().InSingletonScope();
        }
    }
}
