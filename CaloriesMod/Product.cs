using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;


namespace Model
{
    public class Product : IDomainObject
    {
        public int Id { get; set; }
        public string Name { get; private set; }
        public double Proteins { get; private set; }
        public double Fats { get; private set; }
        public double Carbs { get; private set; }
        public double Calories { get; private set; }
        /// <summary>
        /// Инициализация продукта
        /// </summary>
        public Product(int id, string name, double proteins, double fats, double carbs, double calories)
        {
            Validate(name, proteins, fats, carbs);

            Id = id;
            Name = name;
            Proteins = proteins;
            Fats = fats;
            Carbs = carbs;
            Calories = calories > 0 ? calories : CalculateCalories(proteins, fats, carbs);
        }
        public Product() { }
        /// <summary>
        /// Обновление продукта
        /// </summary>
        public void Update(string name, double proteins, double fats, double carbs, double calories)
        {
            Validate(name, proteins, fats, carbs);

            Name = name;
            Proteins = proteins;
            Fats = fats;
            Carbs = carbs;
            Calories = calories > 0 ? calories : CalculateCalories(proteins, fats, carbs);
        }
        /// <summary>
        /// Валидация данных
        /// </summary>
        private static void Validate(string name, double p, double f, double c)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add("Название не может быть пустым.");
            }
            if (p < 0 || p > 100)
            {
                errors.Add("Белки должны быть в диапазоне 0–100 г.");
            }
            if (f < 0 || f > 100)
            {
                errors.Add("Жиры должны быть в диапазоне 0–100 г.");
            }
            if (c < 0 || c > 100)
            {
                errors.Add("Углеводы должны быть в диапазоне 0–100 г.");
            }
            if (p + f + c > 100)
            {
                errors.Add($"Сумма БЖУ ({p + f + c:F1} г) не может превышать 100 г.");
            }

            if (errors.Count > 0)
            {
                throw new ArgumentException(string.Join("\n", errors));
            }
        }
        /// <summary>
        /// Расчёт КБЖУ на 100 грамм
        /// </summary>
        public static double CalculateCalories(double p, double f, double c) => p * 4 + f * 9 + c * 4;
        public override string ToString() => $"{Name} | Б:{Proteins} Ж:{Fats} У:{Carbs} | {Calories} ккал/100 г";

    }
}
