using System;

namespace Shared
{
    /// <summary>Передаёт параметры профиля и рассчитанные дневные нормы.</summary>
    public sealed class ProfileDto : NotifyDto
    {
        private double _weightKg;
        private double _heightCm;
        private int _age;
        private bool _isMale;
        private int _activityLevel;
        private int _goal;
        private double _dailyCalorieNorm;
        private double _dailyProteinNorm;
        private double _dailyFatNorm;
        private double _dailyCarbsNorm;

        /// <summary>Получает или задаёт вес пользователя в килограммах.</summary>
        public double WeightKg
        {
            get { return _weightKg; }
            set { SetProperty(ref _weightKg, value); }
        }
        /// <summary>Получает или задаёт рост пользователя в сантиметрах.</summary>
        public double HeightCm
        {
            get { return _heightCm; }
            set { SetProperty(ref _heightCm, value); }
        }
        /// <summary>Получает или задаёт возраст пользователя.</summary>
        public int Age
        {
            get { return _age; }
            set { SetProperty(ref _age, value); }
        }
        /// <summary>Получает или задаёт признак мужского пола.</summary>
        public bool IsMale
        {
            get { return _isMale; }
            set { SetProperty(ref _isMale, value); }
        }
        /// <summary>Получает или задаёт уровень активности от 1 до 5.</summary>
        public int ActivityLevel
        {
            get { return _activityLevel; }
            set { SetProperty(ref _activityLevel, value); }
        }
        /// <summary>Получает или задаёт цель: -1 — дефицит, 0 — поддержание, 1 — профицит.</summary>
        public int Goal
        {
            get { return _goal; }
            set { SetProperty(ref _goal, value); }
        }
        /// <summary>Получает рассчитанную дневную норму калорий.</summary>
        public double DailyCalorieNorm
        {
            get { return _dailyCalorieNorm; }
            private set { SetProperty(ref _dailyCalorieNorm, value); } 
        }
        /// <summary>Получает рассчитанную дневную норму белков.</summary>
        public double DailyProteinNorm
        {
            get { return _dailyProteinNorm; }
            private set { SetProperty(ref _dailyProteinNorm, value); }
        }
        /// <summary>Получает рассчитанную дневную норму жиров.</summary>
        public double DailyFatNorm
        {
            get { return _dailyFatNorm; }
            private set { SetProperty(ref _dailyFatNorm, value); }
        }
        /// <summary>Получает рассчитанную дневную норму углеводов.</summary>
        public double DailyCarbsNorm
        {
            get { return _dailyCarbsNorm; }
            private set { SetProperty(ref _dailyCarbsNorm, value); }
        }

        /// <summary>Создаёт DTO для передачи введённых данных профиля.</summary>
        public ProfileDto(double weightKg, double heightCm, int age, bool isMale, int activityLevel, int goal)
            : this(weightKg, heightCm, age, isMale, activityLevel, goal, 0, 0, 0, 0) { }

        /// <summary>Создаёт DTO профиля вместе с рассчитанными дневными нормами.</summary>
        public ProfileDto(double weightKg, double heightCm, int age, bool isMale, int activityLevel, int goal,
            double dailyCalorieNorm, double dailyProteinNorm, double dailyFatNorm, double dailyCarbsNorm)
        {
            _weightKg = weightKg;
            _heightCm = heightCm;
            _age = age;
            _isMale = isMale;
            _activityLevel = activityLevel;
            _goal = goal;
            _dailyCalorieNorm = dailyCalorieNorm;
            _dailyProteinNorm = dailyProteinNorm;
            _dailyFatNorm = dailyFatNorm;
            _dailyCarbsNorm = dailyCarbsNorm;
        }
    }
}
