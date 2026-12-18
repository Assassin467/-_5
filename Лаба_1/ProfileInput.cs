using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ConsoleUi
{
    internal static class ProfileInput
    {
        public static void Run(ILogic logic)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ОПРОСНИК ===\n");

                double weight = ReadDouble("Вес (кг): ");
                double height = ReadDouble("Рост (см): ");
                int age = ReadInt("Возраст: ");

                Console.Write("Пол (m — мужской, f — женский): ");
                bool isMale = Console.ReadLine()?.Trim().ToLower() == "m";

                Console.WriteLine("\nУровень активности:");
                Console.WriteLine("1 — сидячий");
                Console.WriteLine("2 — лёгкая активность (1–3 тренировки в неделю)");
                Console.WriteLine("3 — средняя (3–5 тренировок)");
                Console.WriteLine("4 — высокая (6–7 тренировок)");
                Console.WriteLine("5 — очень высокая (2 раза в день)");
                int activityLevel = ReadInt("Выбор (1–5): ", 1, 5);

                Console.WriteLine("\nЦель:");
                Console.WriteLine("-1 — дефицит (похудение)");
                Console.WriteLine(" 0 — поддержание");
                Console.WriteLine(" 1 — профицит (набор массы)");
                int goal = ReadInt("Выбор (-1/0/1): ", -1, 1);

                var (ok, err) = logic.SetUserProfile(weight, height, age, isMale, activityLevel, goal);

                if (ok)
                {
                    Console.WriteLine($"\nВаша дневная норма: {logic.DailyCalorieNorm} ккал");
                    Console.WriteLine($"Б: {logic.DailyProteinNorm} г, Ж: {logic.DailyFatNorm} г, У: {logic.DailyCarbsNorm} г");
                    Console.WriteLine("\nНажмите Enter...");
                    Console.ReadLine();
                    return;
                }
                else
                {
                    Console.WriteLine($"\nОшибка:\n{err}");
                    Console.WriteLine("\nНажмите Enter, чтобы пройти опрос заново...");
                    Console.ReadLine();
                }
            }
        }
        private static double ReadDouble(string text)
        {
            while (true)
            {
                Console.WriteLine(text);
                if (double.TryParse(Console.ReadLine(), out double value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Ошибка: введите положительное число.");
            }
        }
        private static int ReadInt(string text, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.WriteLine(text);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
            }
        }
    }
}
