using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Контракт представления для операций с продуктами.</summary>
    public interface IProductView : IView
    {
        /// <summary>Возникает, когда пользователь запрашивает добавление продукта.</summary>
        event Action<ProductEventArgs> AddProductRequested;
        /// <summary>Возникает, когда пользователь запрашивает изменение продукта.</summary>
        event Action<ProductEventArgs> UpdateProductRequested;
        /// <summary>Возникает, когда пользователь запрашивает удаление продукта.</summary>
        event Action<DeleteProductEventArgs> DeleteProductRequested;

        /// <summary>Отображает актуальный список продуктов.</summary>
        /// <param name="products">Список DTO продуктов для отображения.</param>
        void DisplayProducts(List<ProductDto> products);
    }
}
