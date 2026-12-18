using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;


namespace Model
{
    /// <summary>
    /// Фасад бизнес-логики приложения.
    /// Сохраняет публичные методы, которыми пользуется View,
    /// и координирует сценарии, затрагивающие несколько сервисов.
    /// </summary>
    public partial class Logic : ILogic, IModel
    {
        private readonly ProductService _productService;
        private readonly EatenService _eatenService;
        private readonly ProfileService _profileService;
        private readonly StatisticsService _statisticsService;

        public double DailyCalorieNorm => _profileService.DailyCalorieNorm;
        public double DailyProteinNorm => _profileService.DailyProteinNorm;
        public double DailyFatNorm => _profileService.DailyFatNorm;
        public double DailyCarbsNorm => _profileService.DailyCarbsNorm;

        public Logic(ProductService productService, EatenService eatenService, ProfileService profileService, StatisticsService statisticsService)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _eatenService = eatenService ?? throw new ArgumentNullException(nameof(eatenService));
            _profileService = profileService ?? throw new ArgumentNullException(nameof(profileService));
            _statisticsService = statisticsService ?? throw new ArgumentNullException(nameof(statisticsService));
        }

        /// <summary>Загружает профиль из БД при старте.</summary>
        public bool LoadProfileIfExists()
        {
            return _profileService.LoadProfileIfExists();
        }


        /// <summary>
        /// Рассчитывает норму через UserStats и сохраняет профиль в БД.
        /// </summary>
        /// <param name="weight"></param>
        /// <param name="height"></param>
        /// <param name="age"></param>
        /// <param name="isMale"></param>
        /// <param name="activityLevel"></param>
        /// <param name="goal"></param>
        /// <returns></returns>
        public (bool success, string error) SetUserProfile(double weight, double height, int age, bool isMale, int activityLevel, int goal)
        {
            return _profileService.SetUserProfile(weight, height, age, isMale, activityLevel, goal);
        }
        /// <summary>
        /// Создание продукта и добавление его в базу
        /// </summary>
        public (bool success, string error) AddProduct(string name, double p, double f, double c, double cal)
        {
            return _productService.AddProduct(name, p, f, c, cal);
        }
        /// <summary>
        /// Получение списка продуктов из базы
        /// </summary>
        public List<Product> GetAllProducts()
        {
            return _productService.GetAllProducts();
        }
        /// <summary>
        /// Поиск продукта по id
        /// </summary>
        public Product GetProductById(int id)
        {
            return _productService.GetProductById(id);
        }
        /// <summary>
        /// Обновляет данные продукта и проверяет корректность КБЖУ.
        /// </summary>
        public (bool success, string error) UpdateProduct(int id, string name, double p, double f, double c, double cal)
        {
            return _productService.UpdateProduct(id, name, p, f, c, cal);
        }
        /// <summary>
        /// Затрагивает два сервиса, поэтому его координирует фасад:
        /// сначала удаляет связанные записи о съеденном, затем сам продукт.
        /// </summary>
        public bool DeleteProduct(int id)
        {
            var product = _productService.GetProductById(id);
            if (product == null)
                return false;

            _eatenService.RemoveByProductId(id);
            return _productService.DeleteProduct(id);
        }
        /// <summary>
        /// Добавление съеденного в базу
        /// </summary>
        public (bool success, string error) AddEaten(int productId, double weightGrams)
        {
            return _eatenService.AddEaten(productId, weightGrams);
        }
        /// <summary>
        /// Получение списка съеденного и привязка продукта
        /// </summary>
        public List<EatenEntry> GetEaten()
        {
            return _eatenService.GetEaten();
        }
        /// <summary>
        /// Удаление съеденного
        /// </summary>
        public bool RemoveEaten(int index)
        {
            return _eatenService.RemoveEaten(index);
        }

        /// <summary>Создаёт новый день (очищает всё съеденное из БД).</summary>
        public void ResetDay()
        {
            _eatenService.ResetDay();
        }
        /// <summary>
        /// Считает КБЖУ съеденное за день
        /// </summary>
        public (double p, double f, double c, double cal) GetTotalKBJU()
        {
            var eaten = _eatenService.GetEaten();
            return _statisticsService.GetTotalKBJU(eaten);
        }
        /// <summary>
        /// Считает КБЖУ которое осталось съесть до нормы
        /// </summary>
        public (double p, double f, double c, double cal) GetRemainingToNorm()
        {
            var eaten = _eatenService.GetEaten();
            var total = _statisticsService.GetTotalKBJU(eaten);

            return _statisticsService.GetRemainingToNorm(total, DailyCalorieNorm, DailyProteinNorm, DailyFatNorm, DailyCarbsNorm);
        }

        public Dictionary<int, (string Name, double TotalWeight)> GetEatenGroupedById()
        {
            var eaten = _eatenService.GetEaten();
            return _statisticsService.GetEatenGroupedById(eaten);
        }
        public UserProfile GetProfile()
        {
            return _profileService.GetProfile();
        }
    }
}
