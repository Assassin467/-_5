using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Содержит данные для добавления записи о съеденном продукте.</summary>
    public sealed class AddEatenEventArgs : EventArgs
    {
        /// <summary>Получает идентификатор продукта.</summary>
        public int ProductId { get; private set; }
        /// <summary>Получает вес продукта в граммах.</summary>
        public double WeightGrams { get; private set; }

        /// <summary>Создаёт аргументы события добавления съеденного.</summary>
        /// <param name="productId">Идентификатор продукта.</param>
        /// <param name="weightGrams">Вес съеденного продукта в граммах.</param>
        public AddEatenEventArgs(int productId, double weightGrams)
        {
            ProductId = productId;
            WeightGrams = weightGrams;
        }
    }
}
