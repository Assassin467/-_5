using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>Определяет бизнес-функции расчёта и представления статистики питания.</summary>
    public interface IStatisticsLogic
    {
        /// <summary>Рассчитывает суммарное КБЖУ всех записей о съеденном за день.</summary>
        /// <returns>Кортеж с количеством белков, жиров, углеводов и калорий.</returns>
        (double p, double f, double c, double cal) GetTotalKBJU();

        /// <summary>Рассчитывает остаток до установленной дневной нормы КБЖУ.</summary>
        /// <returns>Кортеж с остатком белков, жиров, углеводов и калорий.</returns>
        (double p, double f, double c, double cal) GetRemainingToNorm();

        /// <summary>Группирует съеденное по идентификаторам продуктов и суммирует вес.</summary>
        /// <returns>Словарь: ключ — Id продукта, значение — его название и суммарный вес в граммах.</returns>
        Dictionary<int, (string Name, double TotalWeight)> GetEatenGroupedById();
    }
}
