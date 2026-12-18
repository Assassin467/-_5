using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>Определяет операции добавления и удаления записей о съеденном.</summary>
    public interface IEatenWriteLogic
    {
        /// <summary>Добавляет запись о съеденном продукте.</summary>
        /// <param name="productId">Идентификатор продукта.</param>
        /// <param name="weightGrams">Масса съеденного продукта в граммах.</param>
        /// <returns>Кортеж: success — признак успеха, error — описание ошибки или null.</returns>
        (bool success, string error) AddEaten(int productId, double weightGrams);

        /// <summary>Удаляет запись о съеденном по её позиции в текущем списке.</summary>
        /// <param name="index">Нулевой индекс удаляемой записи.</param>
        /// <returns>true, если запись найдена и удалена; иначе false.</returns>
        bool RemoveEaten(int index);

        /// <summary>Начинает новый день, удаляя все записи о съеденном.</summary>
        void ResetDay();
    }
}
