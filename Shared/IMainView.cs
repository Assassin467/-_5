using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Контракт главного экрана, объединяющего продукты и съеденное,
    /// а также предоставляющего переходы к профилю и статистике.
    /// </summary>
    public interface IMainView : IProductView, IEatenView
    {
        /// <summary>Возникает, когда пользователь открывает окно профиля.</summary>
        event Action OpenProfileRequested;
        /// <summary>Возникает, когда пользователь открывает окно статистики.</summary>
        event Action OpenStatisticsRequested;
    }
}
