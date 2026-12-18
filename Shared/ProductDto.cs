using System;

namespace Shared
{
    /// <summary>Передаёт данные продукта между Model, Presenter и View.</summary>
    /// <remarks>DTO не содержит бизнес-логики и не заменяет доменную сущность Product.</remarks>
    public sealed class ProductDto : NotifyDto
    {
        private string _name;
        private double _proteins;
        private double _fats;
        private double _carbs;
        private double _calories;

        /// <summary>Получает идентификатор продукта.</summary>
        public int Id { get; private set; }
        /// <summary>Получает или задаёт название продукта.</summary>
        public string Name { get { return _name; } set { SetProperty(ref _name, value); } }
        /// <summary>Получает или задаёт количество белков на 100 граммов.</summary>
        public double Proteins { get { return _proteins; } set { SetProperty(ref _proteins, value); } }
        /// <summary>Получает или задаёт количество жиров на 100 граммов.</summary>
        public double Fats { get { return _fats; } set { SetProperty(ref _fats, value); } }
        /// <summary>Получает или задаёт количество углеводов на 100 граммов.</summary>
        public double Carbs { get { return _carbs; } set { SetProperty(ref _carbs, value); } }
        /// <summary>Получает или задаёт калорийность на 100 граммов.</summary>
        public double Calories { get { return _calories; } set { SetProperty(ref _calories, value); } }

        /// <summary>Создаёт DTO с данными продукта.</summary>
        public ProductDto(int id, string name, double proteins, double fats, double carbs, double calories)
        {
            Id = id;
            _name = name;
            _proteins = proteins;
            _fats = fats;
            _carbs = carbs;
            _calories = calories;
        }
    }
}
