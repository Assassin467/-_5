using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ConsoleUi
{
    internal static class ProductMenu
    {
        public static void Run(ILogic logic)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Управление продуктами ===");
                Console.WriteLine("1. Показать все продукты");
                Console.WriteLine("2. Добавить продукт");
                Console.WriteLine("3. Редактировать продукт");
                Console.WriteLine("4. Удалить продукт");
                Console.WriteLine("0. Назад");
                Console.Write("\nВыбор: ");

                switch (Console.ReadLine())
                {
                    case "1": ShowAll(logic); break;
                    case "2": Add(logic); break;
                    case "3": Edit(logic); break;
                    case "4": Delete(logic); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Неверный выбор. Enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }
        /// <summary>
        /// Показывает все продукты
        /// </summary>
        private static void ShowAll(ILogic logic)
        {
            Console.Clear();
            Console.WriteLine("=== Все продукты ===\n");

            var products = logic.GetAllProducts();
            if (products.Count == 0)
            {
                Console.WriteLine("Список пуст.");
            }
            else
            {
                Console.WriteLine($"{"Id",-4} {"Название",-20} {"Б",-6} {"Ж",-6} {"У",-6} {"Ккал",-6}");
                Console.WriteLine(new string('-', 55));
                foreach (var p in products)
                {
                    Console.WriteLine($"{p.Id,-4} {p.Name,-20} {p.Proteins,-6:F1} {p.Fats,-6:F1} {p.Carbs,-6:F1} {p.Calories,-6:F1}");
                }
            }
            Console.WriteLine("\nEnter...");
            Console.ReadLine();
        }
        /// <summary>
        /// Добавляет новый продукт
        /// </summary>
        private static void Add(ILogic logic)
        {
            Console.Clear();
            Console.WriteLine("=== Добавить продукт ===\n");

            string name = ReadString("Название: ");
            double p = ReadDouble("Белки (на 100 г): ");
            double f = ReadDouble("Жиры (на 100 г): ");
            double c = ReadDouble("Углеводы (на 100 г): ");
            double cal = ReadDouble("Калорийность (0 — рассчитать автоматически): ", Zero: true);

            var (ok, err) = logic.AddProduct(name, p, f, c, cal);
            Console.WriteLine(ok ? "\n Продукт добавлен." : $"\n Ошибка: {err}");
            Console.WriteLine("\nEnter...");
            Console.ReadLine();
        }
        /// <summary>
        /// Изменение продукта
        /// </summary>
        private static void Edit(ILogic logic)
        {
            Console.Clear();
            Console.WriteLine("=== Редактировать продукт ===\n");
            var products = logic.GetAllProducts();
            if (products.Count == 0) 
            {
                Console.WriteLine("Список пуст. Enter...");
                Console.ReadLine();
                return;
            }
            Console.WriteLine($"{"Id",-4} {"Название",-20}");
            foreach (var i in products)
            {
                Console.WriteLine($"{i.Id,-4} {i.Name,-20}");
            }
            int id = ReadInt("\nВведите Id продукта, который хотите изменить: ");
            var existing = logic.GetProductById(id);
            if (existing == null)
            {
                Console.WriteLine("Продукт не найден. Enter...");
                Console.ReadLine();
                return;
            }
            Console.WriteLine($"\nТекущее имя: {existing.Name}");
            string name = ReadString("Новое имя (Enter — оставить): ", Empty: true);
            if (string.IsNullOrWhiteSpace(name))
            {
                name = existing.Name;
            }
            Console.WriteLine($"\nТекущие Б: {existing.Proteins}, Ж: {existing.Fats}, У: {existing.Carbs}");
            double p = ReadDoubleOrKeep("Новые белки", existing.Proteins);
            double f = ReadDoubleOrKeep("Новые жиры", existing.Fats);
            double c = ReadDoubleOrKeep("Новые углеводы", existing.Carbs);

            Console.WriteLine($"\nТекущая калорийность: {existing.Calories:F1} ккал");
            Console.Write("Новая калорийность (Enter — оставить, 0 — рассчитать): ");
            string calInput = Console.ReadLine();
            double cal;
            if (string.IsNullOrWhiteSpace(calInput))
                cal = existing.Calories;
            else if (double.TryParse(calInput, out cal) && cal >= 0) { }

            else
            {
                Console.WriteLine("Ошибка: некорректное число. Enter...");
                Console.ReadLine();
                return;
            }
            var (ok, err) = logic.UpdateProduct(id, name, p, f, c, cal);
            Console.WriteLine(ok ? "\nОбновлено." : $"\nОшибка: {err}");
            Console.WriteLine("\nEnter...");
            Console.ReadLine();
        }
        /// <summary>
        /// Удаление продукта из базы
        /// </summary>
        private static void Delete(ILogic logic)
        {
            Console.Clear();
            Console.WriteLine("=== Удалить продукт ===\n");
            var products = logic.GetAllProducts();
            if (products.Count == 0)
            {
                Console.WriteLine("Список пуст. Enter...");
                Console.ReadLine();
                return;
            }
            Console.WriteLine($"{"Id",-4} {"Название",-20}");
            foreach (var i in products)
            {
                Console.WriteLine($"{i.Id,-4} {i.Name,-20}");
            }

            int id = ReadInt("\nВведите Id для удаления: ");
            var ok = logic.DeleteProduct(id);
            Console.WriteLine(ok ? "\nУдалено." : "\nПродукт не найден.");
            Console.WriteLine("\nEnter...");
            Console.ReadLine();

        }

        /// <summary>
        /// Вспомогательный метод
        /// </summary>
        private static string ReadString(string text, bool Empty = false)
        {
            while (true)
            {
                Console.Write(text);
                string s = Console.ReadLine();
                if (Empty || !string.IsNullOrWhiteSpace(s))
                {
                    return s;
                }
                Console.WriteLine("Ошибка: пустое значение недопустимо.");
            }
        }
        /// <summary>
        /// Вспомогательный метод
        /// </summary>
        private static double ReadDouble(string text, bool Zero = false)
        {
            Console.Write(text);
            while (true)
            {
                if (double.TryParse(Console.ReadLine(), out double v) && (v > 0 || (Zero && v >= 0)))
                {
                    return v;
                }
                Console.WriteLine("Введите число!");
            }
        }
        /// <summary>
        /// Вспомогательный метод
        /// </summary>
        private static int ReadInt(string text)
        {
            while(true)
            {
                Console.Write(text);
                if (int.TryParse(Console.ReadLine(), out int v))
                {
                    return v;
                }
                Console.WriteLine("Введите целое число!");
            }
        }
        private static double ReadDoubleOrKeep(string text, double defaultValue, bool Zero = false)
        {
            while (true)
            {
                Console.Write($"{text} (Enter — оставить {defaultValue}): ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    return defaultValue;
                }
                if (double.TryParse(input, out double value) && (value > 0 || (Zero && value >= 0)))
                {
                    return value;
                }
                Console.WriteLine("Ошибка: введите положительное число или Enter.");
            }
        }
    }
}
