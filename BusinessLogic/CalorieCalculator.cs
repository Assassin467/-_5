using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    /// <summary>
    /// Считает дневную норму КБЖУ учитывая пол, вес, рост, возраст, уровень активности и цель пользователя.
    /// </summary>

    public static class CalorieCalculator
    {
        /// <summary>
        /// Рассчитывает дневную норму калорий.
        /// </summary>
        public static double CalculateCalorieNorm(double weightKg, double heightCm, int age, bool isMale, double activityFactor, int goal)
        {
            double gender = isMale ? 10 * weightKg + 6.25 * heightCm - 5 * age + 5 : 10 * weightKg + 6.25 * heightCm - 5 * age - 161;
            double main = gender * activityFactor;
            double result;
            switch (goal)
            {
                case -1:
                    result = main * 0.85;
                    break;
                case 1:
                    result = main * 1.15;
                    break;
                default:
                    result = main;
                    break;
            }
            return Math.Round(result);
        }
        /// <summary>
        /// Считает сколько именно нужно съесть БЖУ исходя из каллорийности за день
        /// </summary>
        public static (double proteins, double fats, double carbs) CalculateNormPFC(double calorieNorm)
        {
            double proteinCal = calorieNorm * 0.20;
            double fatCal = calorieNorm * 0.3;
            double carbCal = calorieNorm * 0.5;
            double proteins = Math.Round(proteinCal / 4);
            double fats = Math.Round(fatCal / 9);
            double carbs = Math.Round(carbCal / 4);

            return (proteins, fats, carbs);
        }
        /// <summary>
        /// Получаем коэффициент активности
        /// </summary>
        public static double GetActivityFactor(int level)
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
