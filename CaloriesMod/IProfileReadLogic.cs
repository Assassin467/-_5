using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>Определяет операции чтения и получения рассчитанных норм профиля.</summary>
    public interface IProfileReadLogic
    {
        /// <summary>Загружает профиль пользователя из хранилища, если он существует.</summary>
        /// <returns>true, если профиль найден и загружен; иначе false.</returns>
        bool LoadProfileIfExists();

        /// <summary>Возвращает сохранённый профиль пользователя.</summary>
        /// <returns>Профиль пользователя или null, если он ещё не создан.</returns>
        UserProfile GetProfile();

        /// <summary>Получает дневную норму калорий.</summary>
        double DailyCalorieNorm { get; }
        /// <summary>Получает дневную норму белков в граммах.</summary>
        double DailyProteinNorm { get; }
        /// <summary>Получает дневную норму жиров в граммах.</summary>
        double DailyFatNorm { get; }
        /// <summary>Получает дневную норму углеводов в граммах.</summary>
        double DailyCarbsNorm { get; }
    }
}
