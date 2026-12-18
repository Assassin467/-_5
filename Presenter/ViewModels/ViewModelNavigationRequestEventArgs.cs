using System;
using Shared;

namespace Presenter.ViewModels
{
    /// <summary>Описывает запрос одной ViewModel на создание другой модели представления.</summary>
    public sealed class ViewModelNavigationRequestEventArgs : EventArgs
    {
        /// <summary>Тип требуемого окна.</summary>
        public ViewKind ViewKind { get; private set; }
        /// <summary>Продукт для окна редактора; null для остальных окон и добавления нового продукта.</summary>
        public ProductDto Product { get; private set; }

        /// <summary>Создаёт запрос навигации.</summary>
        public ViewModelNavigationRequestEventArgs(ViewKind viewKind, ProductDto product = null)
        {
            ViewKind = viewKind;
            Product = product;
        }
    }
}
