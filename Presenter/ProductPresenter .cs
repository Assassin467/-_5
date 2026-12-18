using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Shared;

namespace Presenter
{
    /// <summary>Обрабатывает пользовательские действия с продуктами.</summary>
    public sealed class ProductPresenter : IDisposable
    {
        private readonly IProductView _view;
        private readonly IModel _model;
        private bool _disposed;
        /// <summary>Создаёт презентер продуктов и связывает события View с Model.</summary>
        /// <param name="view">Абстракция представления продуктов.</param>
        /// <param name="model">Абстракция бизнес-модели приложения.</param>
        public ProductPresenter(IProductView view, IModel model)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _model = model ?? throw new ArgumentNullException(nameof(model));

            _view.AddProductRequested += OnAddProduct;
            _view.UpdateProductRequested += OnUpdateProduct;
            _view.DeleteProductRequested += OnDeleteProduct;
            _model.DataChanged += OnModelChanged;

            Refresh();
        }
        /// <summary>Запрашивает актуальные продукты у модели и передаёт их представлению.</summary>
        public void Refresh()
        {
            _view.DisplayProducts(_model.GetProductsData());
        }
        private void OnAddProduct(ProductEventArgs e)
        {
            var result = _model.AddProductData(e.Product);
            if (!result.IsSuccess)
                _view.ShowError(result.Error);
            else
                _view.ShowMessage("Продукт добавлен.");
        }
        private void OnUpdateProduct(ProductEventArgs e)
        {
            var result = _model.UpdateProductData(e.Product);
            if (!result.IsSuccess)
                _view.ShowError(result.Error);
            else
                _view.ShowMessage("Продукт обновлён.");
        }
        private void OnDeleteProduct(DeleteProductEventArgs e)
        {
            if (!_model.DeleteProductData(e.ProductId))
                _view.ShowError("Продукт не найден или не удалось удалить его.");
            else
                _view.ShowMessage("Продукт и связанные записи о съеденном удалены.");
        }
        private void OnModelChanged(ModelChangedEventArgs e)
        {
            if ((e.Changes & ModelChangeKind.Products) != 0)
                _view.DisplayProducts(e.Products);
        }
        /// <summary>Отписывается от событий View и Model.</summary>
        public void Dispose()
        {
            if (_disposed) return;
            _view.AddProductRequested -= OnAddProduct;
            _view.UpdateProductRequested -= OnUpdateProduct;
            _view.DeleteProductRequested -= OnDeleteProduct;
            _model.DataChanged -= OnModelChanged;
            _disposed = true;
        }
    }
}
