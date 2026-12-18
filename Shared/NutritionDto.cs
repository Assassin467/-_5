using System;

namespace Shared
{
    /// <summary>Хранит значения белков, жиров, углеводов и калорий.</summary>
    public sealed class NutritionDto : NotifyDto
    {
        private double _proteins;
        private double _fats;
        private double _carbs;
        private double _calories;
        /// <summary>Получает или задаёт количество белков в граммах.</summary>
        public double Proteins { get { return _proteins; } set { SetProperty(ref _proteins, value); } }
        /// <summary>Получает или задаёт количество жиров в граммах.</summary>
        public double Fats { get { return _fats; } set { SetProperty(ref _fats, value); } }
        /// <summary>Получает или задаёт количество углеводов в граммах.</summary>
        public double Carbs { get { return _carbs; } set { SetProperty(ref _carbs, value); } }
        /// <summary>Получает или задаёт количество калорий.</summary>
        public double Calories { get { return _calories; } set { SetProperty(ref _calories, value); } }
        /// <summary>Создаёт набор показателей КБЖУ.</summary>
        public NutritionDto(double proteins, double fats, double carbs, double calories)
        { _proteins = proteins; _fats = fats; _carbs = carbs; _calories = calories; }
    }
}
