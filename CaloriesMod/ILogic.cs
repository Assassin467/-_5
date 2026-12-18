using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Объединяет небольшие контракты фасада бизнес-логики приложения.
    /// Интерфейс наследуется представлением или другими клиентами, которым нужен весь набор операций.
    /// </summary>
    public interface ILogic : IProductReadLogic, IProductWriteLogic, IEatenReadLogic, IEatenWriteLogic, IProfileReadLogic, IProfileWriteLogic, IStatisticsLogic
    {
    }
}
