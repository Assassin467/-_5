using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ConsoleUi
{
    internal static class EatenMenu
    {
        /// <summary>
        /// Добавление продукта в съеденное
        /// </summary>
        public static void Add(ILogic logic)
        {
            Console.Clear();
            Console.WriteLine("=== Добавить съеденное ===\n");

            var products = logic.GetAllProducts();
            if (products.Count == 0)
            {
                Console.WriteLine("Сначала добавьте продукты. Enter...");
                Console.ReadLine();
                return;
            }
            Console.WriteLine($"{"Id",-4} {"Название",-20} {"Б",-6} {"Ж",-6} {"У",-6} {"Ккал",-6}");
            foreach (var p in products)
            {
                Console.WriteLine($"{p.Id,-4} {p.Name,-20} {p.Proteins,-6:F1} {p.Fats,-6:F1} {p.Carbs,-6:F1} {p.Calories,-6:F1}/100г");
            }
            int id = ReadInt("\nId продукта: ");
            double weight = ReadDouble("Вес (г): ");

            var (ok, err) = logic.AddEaten(id, weight);
            Console.WriteLine(ok ? "\nДобавлено." : $"\nОшибка: {err}");
            Console.WriteLine("\nEnter...");
            Console.ReadLine();
        }
        /// <summary>
        /// Показать съеденное
        /// </summary>
        public static void Show(ILogic logic)
        {
            Console.Clear();
            Console.WriteLine("=== Съеденное ===\n");

            var eaten = logic.GetEaten();
            if (eaten.Count == 0)
            {
                Console.WriteLine("Список пуст.");
            }
            else
            {
                Console.WriteLine($"{"№",-4} {"Продукт",-20} {"Вес (г)",-10}");
                Console.WriteLine(new string('-', 36));
                for (int i = 0; i < eaten.Count; i++)
                {
                    Console.WriteLine($"{i + 1,-4} {eaten[i].Product.Name,-20} {eaten[i].WeightGrams,-10:F1}");
                }
            }

            Console.WriteLine("\nEnter...");
            Console.ReadLine();
        }
        /// <summary>
        /// Удаление съеденного продукта
        /// </summary>
        public static void Remove(ILogic logic)
        {
            Console.Clear();
            Console.WriteLine("=== Удалить съеденное ===\n");

            var eaten = logic.GetEaten();
            if (eaten.Count == 0)
            {
                Console.WriteLine("Список пуст. Enter...");
                Console.ReadLine();
                return;
            }

            Console.WriteLine($"{"№",-4} {"Продукт",-20} {"Вес (г)",-10}");
            Console.WriteLine(new string('-', 36));
            for (int i = 0; i < eaten.Count; i++)
            {
                Console.WriteLine($"{i + 1,-4} {eaten[i].Product.Name,-20} {eaten[i].WeightGrams,-10:F1}");
            }
            Console.Write("\nВведите номер для удаления (Enter — отмена): ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Отменено.");
            }
            else if (int.TryParse(input, out int userNumber) && userNumber >= 1 && userNumber <= eaten.Count)
            {
                if (logic.RemoveEaten(userNumber - 1))
                    Console.WriteLine("Удалено.");
                else
                    Console.WriteLine("Не удалось удалить.");
            }
            else
            {
                Console.WriteLine("Неверный номер.");
            }

            Console.WriteLine("\nEnter...");
            Console.ReadLine();
        }
        /// <summary>
        /// Вспомогательная функция
        /// </summary>
        private static int ReadInt(string text)
        {
            while (true)
            {
                Console.Write(text);
                if (int.TryParse(Console.ReadLine(), out int v)) return v;
                Console.WriteLine("Ошибка: целое число.");
            }
        }
        /// <summary>
        /// Вспомогательная функция
        /// </summary>
        private static double ReadDouble(string text)
        {
            while (true)
            {
                Console.Write(text);
                if (double.TryParse(Console.ReadLine(), out double v) && v > 0) return v;
                Console.WriteLine("Ошибка: положительное число.");
            }
        }
    }
}
