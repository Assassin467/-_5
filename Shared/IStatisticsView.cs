using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Контракт представления для статистики питания.</summary>
    public interface IStatisticsView : IView
    {
        /// <summary>Отображает статистику питания за день.</summary>
        /// <param name="statistics">DTO со съеденным КБЖУ, нормой, остатком и группировкой.</param>
        void DisplayStatistics(StatisticsDto statistics);
    }
}
