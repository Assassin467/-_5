using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>Определяет операции создания, изменения и удаления продуктов.</summary>
    public interface IProductWriteLogic
    {
        /// <summary>Создаёт продукт и сохраняет его в хранилище.</summary>
        /// <param name="name">Название продукта.</param>
        /// <param name="p">Количество белков на 100 граммов.</param>
        /// <param name="f">Количество жиров на 100 граммов.</param>
        /// <param name="c">Количество углеводов на 100 граммов.</param>
        /// <param name="cal">Калорийность на 100 граммов; 0 означает автоматический расчёт.</param>
        /// <returns>Кортеж: success — признак успеха, error — описание ошибки или null.</returns>
        (bool success, string error) AddProduct(string name, double p, double f, double c, double cal);

        /// <summary>Изменяет данные существующего продукта.</summary>
        /// <param name="id">Идентификатор изменяемого продукта.</param>
        /// <param name="name">Новое название продукта.</param>
        /// <param name="p">Новое количество белков на 100 граммов.</param>
        /// <param name="f">Новое количество жиров на 100 граммов.</param>
        /// <param name="c">Новое количество углеводов на 100 граммов.</param>
        /// <param name="cal">Новая калорийность; 0 означает автоматический расчёт.</param>
        /// <returns>Кортеж: success — признак успеха, error — описание ошибки или null.</returns>
        (bool success, string error) UpdateProduct(int id, string name, double p, double f, double c, double cal);

        /// <summary>Удаляет продукт и связанные с ним записи о съеденном.</summary>
        /// <param name="id">Идентификатор удаляемого продукта.</param>
        /// <returns>true, если продукт найден и удалён; иначе false.</returns>
        bool DeleteProduct(int id);
    }
}
