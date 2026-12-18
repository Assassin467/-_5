using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserStats
    {
        public double WeightKg { get; }
        public double HeightCm { get; }
        public int Age { get; }
        public bool IsMale { get; }
        public double ActivityFactor { get; }
        public int Goal { get; }
        /// <summary>
        /// конструктор со всеми проверками данных пользователя на валидность
        /// </summary>
        public UserStats(double weightKg, double heightCm, int age, bool isMale, int activityLevel, int goal)
        {
            var errors = new List<string>();

            if (age < 18 || age > 80)
            {
                errors.Add("Возраст должен быть от 18 до 80 лет.");
            }
            if (weightKg < 30 || weightKg > 300)
            {
                errors.Add("Вес должен быть от 30 до 300 кг.");
            }
            if (heightCm < 120 || heightCm > 250)
            {
                errors.Add("Рост должен быть от 120 до 250 см.");
            }
            if (activityLevel < 1 || activityLevel > 5)
            {
                errors.Add("Уровень активности должен быть от 1 до 5.");
            }

            if (errors.Count == 0)
            {
                double bmi = weightKg / Math.Pow(heightCm / 100, 2);
                if (bmi < 16)
                {
                    errors.Add($"ИМТ {bmi:F1} — слишком низкий. Проверьте вес и рост.");
                }
                if (bmi > 50)
                {
                    errors.Add($"ИМТ {bmi:F1} — слишком высокий. Проверьте вес и рост.");
                }
            }

            if (errors.Count > 0)
            {
                throw new ArgumentException(string.Join("\n", errors));
            }

            WeightKg = weightKg;
            HeightCm = heightCm;
            Age = age;
            IsMale = isMale;
            ActivityFactor = GetActivityFactor(activityLevel);
            Goal = goal;
        }
        /// <summary>
        /// Считает норму каллорий
        /// </summary>
        public double CalculateCalorieNorm()
        {
            double baseRate = IsMale? 10 * WeightKg + 6.25 * HeightCm - 5 * Age + 5 : 10 * WeightKg + 6.25 * HeightCm - 5 * Age - 161;
            double result = baseRate * ActivityFactor;

            switch (Goal)
            {
                case -1:
                    result *= 0.85;
                    break;
                case 1: 
                    result *= 1.15;
                    break;
            }

            result = Math.Round(result);

            if (result <= 0)
            {
                throw new ArgumentException("При данных параметрах норма калорий получается отрицательной. " + "Проверьте введённые значения.");
            }
            return result;
        }
        /// <summary>
        /// Считает количество БЖУ которое нужно съесть исходя из нормы каллорий
        /// </summary>
        public (double proteins, double fats, double carbs) CalculateNormPFC()
        {
            double cal = CalculateCalorieNorm();
            double proteins = Math.Round(cal * 0.20 / 4);
            double fats = Math.Round(cal * 0.30 / 9);
            double carbs = Math.Round(cal * 0.50 / 4);
            return (proteins, fats, carbs);
        }
        private static double GetActivityFactor(int level)
        {
            switch (level)
            {
                case 1: return 1.2;
                case 2: return 1.375;
                case 3: return 1.55;
                case 4: return 1.725;
                case 5: return 1.9;
                default: return 1.2;
            }
        }
    }
}
