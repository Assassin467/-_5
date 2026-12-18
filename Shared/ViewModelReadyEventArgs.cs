using System;

namespace Shared
{
    /// <summary>Содержит подготовленную модель представления.</summary>
    public sealed class ViewModelReadyEventArgs : EventArgs
    {
        /// <summary>Получает подготовленную модель представления.</summary>
        public IViewModel ViewModel { get; private set; }

        /// <summary>Создаёт аргументы события готовности модели представления.</summary>
        /// <param name="viewModel">Подготовленная модель представления.</param>
        public ViewModelReadyEventArgs(IViewModel viewModel)
        {
            ViewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }
    }
}
