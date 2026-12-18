using System;

namespace Shared
{
    /// <summary>Контракт модели представления, который не раскрывает конкретную реализацию Presenter.</summary>
    public interface IViewModel : IDisposable
    {
        /// <summary>Определяет тип представления, соответствующего данной модели представления.</summary>
        ViewKind ViewKind { get; }
        /// <summary>Возникает, когда модель представления запрашивает закрытие своего окна.</summary>
        event EventHandler CloseRequested;
    }
}
