using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Содержит данные события добавления или изменения продукта.</summary>
    public sealed class ProductEventArgs : EventArgs
    {
        /// <summary>Получает DTO продукта, переданного в событии.</summary>
        public ProductDto Product { get; private set; }

        /// <summary>Создаёт аргументы события продукта.</summary>
        /// <param name="product">Данные продукта.</param>
        public ProductEventArgs(ProductDto product)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
        }
    }
}
