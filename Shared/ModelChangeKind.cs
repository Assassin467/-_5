using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Определяет, какие части модели изменились.</summary>
    [Flags]
    public enum ModelChangeKind
    {
        /// <summary>Изменений нет.</summary>
        None = 0,
        /// <summary>Изменился список продуктов.</summary>
        Products = 1,
        /// <summary>Изменился список съеденного.</summary>
        Eaten = 2,
        /// <summary>Изменился профиль пользователя.</summary>
        Profile = 4,
        /// <summary>Изменилась статистика питания.</summary>
        Statistics = 8,
        /// <summary>Изменились все основные данные приложения.</summary>
        All = Products | Eaten | Profile | Statistics
    }
}
