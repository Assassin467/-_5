using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Класс для выполнения расчетов КБЖУ за день.
    /// </summary>
    public class DailyStats
    {
        /// <summary>
        /// Считает суммарное КБЖУ на основе списка съеденных продуктов.
        /// </summary>
        public (double p, double f, double c, double cal) CalculateTotal(List<EatenEntry> eaten)
        {
            double cal = 0, p = 0, f = 0, c = 0;

            foreach (var e in eaten)
            {
                double k = e.WeightGrams / 100.0;
                p += e.Product.Proteins * k;
                f += e.Product.Fats * k;
                c += e.Product.Carbs * k;
                cal += e.Product.Calories * k;
            }

            return (p, f, c, cal);
        }

        /// <summary>
        /// Считает остаток до дневной нормы.
        /// </summary>
        public (double p, double f, double c, double cal) CalculateRemaining((double p, double f, double c, double cal) total, double normCal, double normP, double normF, double normC)
        {
            return (Math.Max(0, normP - total.p), Math.Max(0, normF - total.f), Math.Max(0, normC - total.c), Math.Max(0, normCal - total.cal));
        }
    }
}
