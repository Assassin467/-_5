using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    public partial class Logic
    {
        /// <summary>Возникает после успешного изменения данных приложения.</summary>
        public event Action<ModelChangedEventArgs> DataChanged;
        /// <summary>Публикует уведомление об изменении соответствующей части модели.</summary>
        /// <param name="changes">Флаги изменившихся частей модели.</param>
        private void PublishChanges(ModelChangeKind changes)
        {
            var handler = DataChanged;

            if (handler != null)
            {
                var args = new ModelChangedEventArgs(
                    changes,
                    (changes & ModelChangeKind.Products) != 0 ? GetProductsData() : null,
                    ((changes & (ModelChangeKind.Eaten | ModelChangeKind.Products)) != 0) ? GetEatenData() : null,
                    (changes & ModelChangeKind.Profile) != 0 ? GetProfileData() : null,
                    ((changes & (ModelChangeKind.Products | ModelChangeKind.Eaten | ModelChangeKind.Profile | ModelChangeKind.Statistics)) != 0) ? GetStatisticsData() : null
                );

                handler(args);
            }
        }
        /// <summary>Получает продукты и преобразует доменные сущности в DTO.</summary>
        /// <returns>Список продуктов для отображения в представлении.</returns>
        public List<ProductDto> GetProductsData()
        {
            return GetAllProducts().Select(p => new ProductDto(p.Id, p.Name, p.Proteins, p.Fats, p.Carbs, p.Calories)).ToList();
        }
        /// <summary>Получает съеденное и преобразует доменные сущности в DTO.</summary>
        /// <returns>Список записей о съеденном для отображения в представлении.</returns>
        public List<EatenEntryDto> GetEatenData()
        {
            return GetEaten().Select(e => new EatenEntryDto(e.Id, e.ProductId, e.Product == null ? "Неизвестно" : e.Product.Name, e.WeightGrams)).ToList();
        }
        /// <summary>Получает профиль и преобразует его в DTO.</summary>
        /// <returns>DTO профиля или null, если профиль не сохранён.</returns>
        public ProfileDto GetProfileData()
        {
            var profile = GetProfile();
            if (profile == null)
                return null;

            return new ProfileDto(profile.WeightKg, profile.HeightCm, profile.Age, profile.IsMale, profile.ActivityLevel, profile.Goal, profile.DailyCalorieNorm, profile.DailyProteinNorm, profile.DailyFatNorm, profile.DailyCarbsNorm);
        }
        /// <summary>Получает показатели КБЖУ и объединяет их в DTO статистики.</summary>
        /// <returns>Статистика за текущий день.</returns>
        public StatisticsDto GetStatisticsData()
        {
            var total = GetTotalKBJU();
            var remaining = GetRemainingToNorm();

            var consumedDto = new NutritionDto(total.p, total.f, total.c, total.cal);
            var normDto = new NutritionDto(DailyProteinNorm, DailyFatNorm, DailyCarbsNorm, DailyCalorieNorm);
            var remainingDto = new NutritionDto(remaining.p, remaining.f, remaining.c, remaining.cal);

            var groups = GetEatenGroupedById().Select(g => new EatenGroupDto(g.Key, g.Value.Name, g.Value.TotalWeight)).ToList();

            return new StatisticsDto(consumedDto, normDto, remainingDto, groups);
        }
        /// <summary>Создаёт продукт через существующую бизнес-операцию фасада.</summary>
        /// <param name="product">DTO с данными нового продукта.</param>
        /// <returns>Результат добавления продукта.</returns>
        public OperationResultDto AddProductData(ProductDto product)
        {
            if (product == null)
                return new OperationResultDto(false, "Не переданы данные продукта.");

            var result = AddProduct(product.Name, product.Proteins, product.Fats, product.Carbs, product.Calories);

            if (result.success)
                PublishChanges(ModelChangeKind.Products);

            return new OperationResultDto(result.success, result.error);
        }
        /// <summary>Обновляет продукт через существующую бизнес-операцию фасада.</summary>
        /// <param name="product">DTO с идентификатором и новыми данными продукта.</param>
        /// <returns>Результат изменения продукта.</returns>
        public OperationResultDto UpdateProductData(ProductDto product)
        {
            if (product == null)
                return new OperationResultDto(false, "Не переданы данные продукта.");

            var result = UpdateProduct(product.Id, product.Name, product.Proteins, product.Fats, product.Carbs, product.Calories);

            if (result.success)
                PublishChanges(ModelChangeKind.Products | ModelChangeKind.Eaten | ModelChangeKind.Statistics);

            return new OperationResultDto(result.success, result.error);
        }
        /// <summary>Выполняет удаление продукта и уведомляет подписчиков модели.</summary>
        /// <param name="productId">Идентификатор удаляемого продукта.</param>
        /// <returns>true, если продукт удалён; иначе false.</returns>
        public bool DeleteProductData(int productId)
        {
            bool deleted = DeleteProduct(productId);
            if (deleted)
                PublishChanges(ModelChangeKind.Products | ModelChangeKind.Eaten | ModelChangeKind.Statistics);
            return deleted;
        }
        /// <summary>Добавляет запись о съеденном и уведомляет подписчиков.</summary>
        /// <param name="productId">Идентификатор продукта.</param>
        /// <param name="weightGrams">Вес съеденного в граммах.</param>
        /// <returns>Результат добавления записи.</returns>
        public OperationResultDto AddEatenData(int productId, double weightGrams)
        {
            var result = AddEaten(productId, weightGrams);
            if (result.success)
                PublishChanges(ModelChangeKind.Eaten | ModelChangeKind.Statistics);
            return new OperationResultDto(result.success, result.error);
        }
        /// <summary>Удаляет запись о съеденном и уведомляет подписчиков.</summary>
        /// <param name="index">Нулевой индекс записи в текущем списке.</param>
        /// <returns>true, если запись удалена; иначе false.</returns>
        public bool RemoveEatenData(int index)
        {
            bool removed = RemoveEaten(index);
            if (removed)
                PublishChanges(ModelChangeKind.Eaten | ModelChangeKind.Statistics);
            return removed;
        }
        /// <summary>Очищает записи о съеденном и уведомляет подписчиков.</summary>
        public void ResetDayData()
        {
            ResetDay();
            PublishChanges(ModelChangeKind.Eaten | ModelChangeKind.Statistics);
        }
        /// <summary>Сохраняет профиль пользователя и уведомляет подписчиков.</summary>
        /// <param name="profile">DTO с параметрами нового профиля.</param>
        /// <returns>Результат сохранения профиля.</returns>
        public OperationResultDto SaveProfileData(ProfileDto profile)
        {
            if (profile == null)
                return new OperationResultDto(false, "Не переданы данные профиля.");

            var result = SetUserProfile(profile.WeightKg, profile.HeightCm, profile.Age, profile.IsMale, profile.ActivityLevel, profile.Goal);

            if (result.success)
                PublishChanges(ModelChangeKind.Profile | ModelChangeKind.Statistics);

            return new OperationResultDto(result.success, result.error);
        }
    }
}
