using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Бизнес-функции статистики.
    /// </summary>
    public class StatisticsService
    {
        private readonly DailyStats _dailyStats;
        public StatisticsService()
        {
            _dailyStats = new DailyStats();
        }
        /// <summary>
        /// Считает КБЖУ съеденное за день
        /// </summary>
        public (double p, double f, double c, double cal) GetTotalKBJU(List<EatenEntry> eaten)
        {
            return _dailyStats.CalculateTotal(eaten);
        }

        /// <summary>
        /// Считает КБЖУ которое осталось съесть до нормы
        /// </summary>
        public (double p, double f, double c, double cal) GetRemainingToNorm((double p, double f, double c, double cal) total, double normCal, double normP, double normF, double normC)
        {
            return _dailyStats.CalculateRemaining(total, normCal, normP, normF, normC);
        }
        public Dictionary<int, (string Name, double TotalWeight)> GetEatenGroupedById(List<EatenEntry> eaten)
        {
            return eaten.GroupBy(entry => entry.ProductId).ToDictionary(group => group.Key, group => (group.First().Product?.Name ?? "Неизвестно", group.Sum(entry => entry.WeightGrams)));
        }
    }
}
