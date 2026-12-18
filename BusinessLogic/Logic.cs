using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace BusinessLogic
{
    public class Logic
    {
        /// <summary>
        /// Список всех продуктов, созданных пользователем (база продуктов).
        /// </summary>
        private List<Product> _products = new List<Product>();
        /// <summary>
        /// Список всех продуктов, которые пользователь уже съел
        /// </summary>
        private List<EatenEntry> _eaten = new List<EatenEntry>();
        private int _nextId = 1;
        public double DailyCalorieNorm { get; private set; } = 2000;
        public double DailyProteinNorm { get; private set; } = 100;
        public double DailyFatNorm { get; private set; } = 70;
        public double DailyCarbsNorm { get; private set; } = 250;
        /// <summary>
        /// Устанавливает дневную норму каллорий
        /// </summary>
        public void SetDailyNorm(double cal, double p, double f, double c)
        {
            DailyCalorieNorm = cal;
            DailyProteinNorm = p;
            DailyFatNorm = f;
            DailyCarbsNorm = c;
        }
        /// <summary>
        /// Автоматический подсчёт каллорий
        /// </summary>
        public static double CalculateCalories(double p, double f, double c)
        {
            return p * 4 + f * 9 + c * 4;
        }

        /// <summary>
        /// Создаёт новый день (просто очищает список съеденных продуктов)
        /// </summary>
        public void ResetDay()
        {
            _eaten.Clear();
        }
        /// <summary>
        /// Пользователь создаёт продукт и тот добавляется в базу, если пройдёт проверки)
        /// </summary>
        public (bool success, string error) AddProduct(string name, double p, double f, double c, double cal)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return (false, "Название не может быть пустым.");
            }

            if (p < 0 || p > 100) return (false, "Белки должны быть в диапазоне 0–100 г.");
            if (f < 0 || f > 100) return (false, "Жиры должны быть в диапазоне 0–100 г.");
            if (c < 0 || c > 100) return (false, "Углеводы должны быть в диапазоне 0–100 г.");

            if (p + f + c > 100)
            {
                return (false, $"Сумма БЖУ ({p + f + c:F1} г) не может превышать 100 г.");
            }

            if (cal <= 0)
            {
                cal = CalculateCalories(p, f, c);
            }

            _products.Add(new Product(_nextId++, name, p, f, c, cal));
            return (true, null);
        }
        public List<Product> GetAllProducts() => _products.ToList();
        public Product GetProductById(int id) => _products.FirstOrDefault(p => p.Id == id);
        /// <summary>
        /// Обновляет данные продукта и проверяет корректность КБЖУ.
        /// </summary>
        public (bool success, string error) UpdateProduct(int id, string name, double p, double f, double c, double cal)
        {
            var product = GetProductById(id);
            if (product == null)
            {
                return (false, "Продукт не найден.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                return (false, "Название не может быть пустым.");
            }

            if (p < 0 || p > 100)
            {
                return (false, "Белки должны быть в диапазоне 0–100 г.");
            }
            if (f < 0 || f > 100)
            {
                return (false, "Жиры должны быть в диапазоне 0–100 г.");
            }
            if (c < 0 || c > 100)
            {
                return (false, "Углеводы должны быть в диапазоне 0–100 г.");
            }

            if (p + f + c > 100)
            {
                return (false, $"Сумма БЖУ ({p + f + c:F1} г) не может превышать 100 г.");
            }

            if (cal <= 0)
            {
                cal = CalculateCalories(p, f, c);
            }

            product.Name = name;
            product.Proteins = p;
            product.Fats = f;
            product.Carbs = c;
            product.Calories = cal;
            return (true, null);
        }
        /// <summary>
        /// Удаляет продукт и связанные с ним записи о съеденном.
        /// </summary>
        public bool DeleteProduct(int id)
        {
            var product = GetProductById(id);
            if (product == null)
            {
                return false;
            }
            _products.Remove(product);
            _eaten.RemoveAll(e => e.Product.Id == id);
            return true;
        }
        /// <summary>
        /// Добавляет продукт в список съеденного
        /// </summary>
        public (bool success, string error) AddEaten(int productId, double weightGrams)
        {
            var product = GetProductById(productId);
            if (product == null)
                return (false, "Продукт не найден.");

            if (weightGrams <= 0)
                return (false, "Вес должен быть больше 0.");

            _eaten.Add(new EatenEntry(product, weightGrams));
            return (true, null);
        }
        /// <summary>
        /// Возвращает списот съеденного (копию)
        /// </summary>
        public List<EatenEntry> GetEaten() => _eaten.ToList();
        /// <summary>
        /// Удаляет продукт из списка съеденных
        /// </summary>
        public bool RemoveEaten(int index)
        {
            if (index < 0 || index >= _eaten.Count)
            {  
                return false; 
            }
            _eaten.RemoveAt(index);
            return true;
        }
        /// <summary>
        /// Считает КБЖУ съеденное за день
        /// </summary>
        public (double p, double f, double c, double cal) GetTotalKBJU()
        {
            double cal = 0, p = 0, f = 0, c = 0;
            foreach (EatenEntry e in _eaten)
            {
                double k = e.WeightGrams / 100;
                p += e.Product.Proteins * k;
                f += e.Product.Fats * k;
                c += e.Product.Carbs * k;
                cal += e.Product.Calories * k;
            }
            return (p, f, c, cal);

        }
        /// <summary>
        /// Считает КБЖУ которое осталось съесть до нормы
        /// </summary>
        public (double p, double f, double c, double cal) GetRemainingToNorm()
        {
            var t = GetTotalKBJU();
            return (DailyProteinNorm - t.p, DailyFatNorm - t.f, DailyCarbsNorm - t.c, DailyCalorieNorm - t.cal);
        }
        /// <summary>
        /// Группирует продукты по id и преобразует в словарь с ключём id и значением (Имя, Всего съеденно)
        /// </summary>
        public Dictionary<int, (string Name, double TotalWeight)> GetEatenGroupedById()
        {
            return _eaten.GroupBy(e => e.Product.Id).ToDictionary(g => g.Key, g => (g.First().Product.Name, g.Sum(e => e.WeightGrams)));
        }
    }

}
