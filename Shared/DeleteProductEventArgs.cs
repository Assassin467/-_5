using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Содержит идентификатор продукта для события удаления.</summary>
    public sealed class DeleteProductEventArgs : EventArgs
    {
        /// <summary>Получает идентификатор удаляемого продукта.</summary>
        public int ProductId { get; private set; }

        /// <summary>Создаёт аргументы события удаления продукта.</summary>
        /// <param name="productId">Идентификатор удаляемого продукта.</param>
        public DeleteProductEventArgs(int productId)
        {
            ProductId = productId;
        }
    }
}
