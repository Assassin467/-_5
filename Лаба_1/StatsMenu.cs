using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ConsoleUi
{
    /// <summary>
    /// Статистика: КБЖУ за день, остаток до нормы, группировка.
    /// </summary>
    internal static class StatsMenu
    {
        public static void Run(ILogic logic)
        {
            Console.Clear();
            Console.WriteLine("=== Статистика за день ===\n");

            var total = logic.GetTotalKBJU();
            var remaining = logic.GetRemainingToNorm();

            Console.WriteLine("Съедено:");
            Console.WriteLine($"  Калории: {total.cal:F1} ккал");
            Console.WriteLine($"  Белки:   {total.p:F1} г");
            Console.WriteLine($"  Жиры:    {total.f:F1} г");
            Console.WriteLine($"  Углеводы:{total.c:F1} г");

            Console.WriteLine("\nНорма:");
            Console.WriteLine($"  Калории: {logic.DailyCalorieNorm:F1} ккал");
            Console.WriteLine($"  Белки:   {logic.DailyProteinNorm:F1} г");
            Console.WriteLine($"  Жиры:    {logic.DailyFatNorm:F1} г");
            Console.WriteLine($"  Углеводы:{logic.DailyCarbsNorm:F1} г");

            Console.WriteLine("\nОсталось до нормы:");
            Console.WriteLine($"  Калории: {remaining.cal:F1} ккал");
            Console.WriteLine($"  Белки:   {remaining.p:F1} г");
            Console.WriteLine($"  Жиры:    {remaining.f:F1} г");
            Console.WriteLine($"  Углеводы:{remaining.c:F1} г");
            var grouped = logic.GetEatenGroupedById();
            if (grouped.Count > 0)
            {
                Console.WriteLine("\nСъедено по продуктам:");
                foreach (var kv in grouped)
                {
                    Console.WriteLine($"  [Id={kv.Key}] {kv.Value.Name}: {kv.Value.TotalWeight:F1} г");
                }
            }
            Console.WriteLine("\nEnter...");
            Console.ReadLine();
        }
    }
}
