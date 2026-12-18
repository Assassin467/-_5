using System;

namespace Shared
{
    /// <summary>Контракт менеджера, который создаёт и подготавливает модели представления.</summary>
    public interface IViewModelManager
    {
        /// <summary>Возникает, когда модель представления подготовлена и может быть отображена.</summary>
        event EventHandler<ViewModelReadyEventArgs> ViewModelReady;
        /// <summary>Запускает сценарий создания и подготовки начальных моделей представления.</summary>
        void Start();
    }
}
