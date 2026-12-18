using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Содержит методы записи сервиса профиля
    /// </summary>
    /// <summary>Определяет операции создания и изменения профиля пользователя.</summary>
    public interface IProfileWriteLogic
    {
        /// <summary>Рассчитывает дневные нормы и создаёт либо обновляет профиль пользователя.</summary>
        /// <param name="weight">Вес пользователя в килограммах.</param>
        /// <param name="height">Рост пользователя в сантиметрах.</param>
        /// <param name="age">Возраст пользователя.</param>
        /// <param name="isMale">Признак мужского пола.</param>
        /// <param name="activityLevel">Уровень активности от 1 до 5.</param>
        /// <param name="goal">Цель: -1 — дефицит, 0 — поддержание, 1 — профицит.</param>
        /// <returns>Кортеж: success — признак успеха, error — описание ошибки или null.</returns>
        (bool success, string error) SetUserProfile(double weight, double height, int age, bool isMale, int activityLevel, int goal);
    }
}
