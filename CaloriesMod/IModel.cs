using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    /// <summary>
    /// Контракт модели приложения для Presenter. Предоставляет высокоуровневые
    /// операции и DTO, не раскрывая внутренние доменные классы и сервисы.
    /// </summary>
    public interface IModel
    {
        /// <summary>Возникает после успешного изменения данных модели.</summary>
        event Action<ModelChangedEventArgs> DataChanged;
        /// <summary>Загружает сохранённый профиль пользователя, если он существует.</summary>
        /// <returns>true, если профиль найден и загружен; иначе false.</returns>
        bool LoadProfileIfExists();

        /// <summary>Возвращает список продуктов в формате DTO.</summary>
        /// <returns>Список DTO продуктов.</returns>
        List<ProductDto> GetProductsData();

        /// <summary>Возвращает записи о съеденном в формате DTO.</summary>
        /// <returns>Список DTO записей о съеденном.</returns>
        List<EatenEntryDto> GetEatenData();

        /// <summary>Возвращает профиль пользователя в формате DTO.</summary>
        /// <returns>DTO профиля или null, если профиль ещё не создан.</returns>
        ProfileDto GetProfileData();

        /// <summary>Формирует статистику питания за текущий день.</summary>
        /// <returns>DTO со съеденным КБЖУ, дневными нормами, остатком и группировкой.</returns>
        StatisticsDto GetStatisticsData();

        /// <summary>Создаёт новый продукт и сохраняет его.</summary>
        /// <param name="product">DTO с названием и показателями нового продукта.</param>
        /// <returns>Результат операции: признак успеха и текст ошибки.</returns>
        OperationResultDto AddProductData(ProductDto product);

        /// <summary>Изменяет существующий продукт и сохраняет новые значения.</summary>
        /// <param name="product">DTO с идентификатором и обновлёнными данными продукта.</param>
        /// <returns>Результат операции: признак успеха и текст ошибки.</returns>
        OperationResultDto UpdateProductData(ProductDto product);

        /// <summary>Удаляет продукт и связанные с ним записи о съеденном.</summary>
        /// <param name="productId">Идентификатор удаляемого продукта.</param>
        /// <returns>true, если продукт был найден и удалён; иначе false.</returns>
        bool DeleteProductData(int productId);

        /// <summary>Добавляет запись о съеденном продукте.</summary>
        /// <param name="productId">Идентификатор продукта.</param>
        /// <param name="weightGrams">Масса съеденного продукта в граммах.</param>
        /// <returns>Результат операции: признак успеха и текст ошибки.</returns>
        OperationResultDto AddEatenData(int productId, double weightGrams);

        /// <summary>Удаляет запись о съеденном по её позиции в текущем списке.</summary>
        /// <param name="index">Нулевой индекс записи в списке съеденного.</param>
        /// <returns>true, если запись была найдена и удалена; иначе false.</returns>
        bool RemoveEatenData(int index);

        /// <summary>Начинает новый день, удаляя все записи о съеденном.</summary>
        void ResetDayData();

        /// <summary>Рассчитывает и сохраняет новый профиль пользователя.</summary>
        /// <param name="profile">DTO с весом, ростом, возрастом, полом, активностью и целью.</param>
        /// <returns>Результат операции: признак успеха и текст ошибки.</returns>
        OperationResultDto SaveProfileData(ProfileDto profile);
    }
}
