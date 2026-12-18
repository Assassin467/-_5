using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>Определяет операции чтения продуктов, доступные клиентам фасада.</summary>
    public interface IProductReadLogic
    {
        /// <summary>Возвращает все продукты, сохранённые в хранилище.</summary>
        /// <returns>Список продуктов; пустой список, если продуктов нет.</returns>
        List<Product> GetAllProducts();

        /// <summary>Находит продукт по его идентификатору.</summary>
        /// <param name="id">Уникальный идентификатор продукта.</param>
        /// <returns>Найденный продукт или null, если продукт отсутствует.</returns>
        Product GetProductById(int id);
    }
}
