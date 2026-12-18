using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Shared;

namespace Presenter.ViewModels
{
    /// <summary>Базовый класс ViewModel: уведомляет об изменениях собственных свойств и может запросить закрытие окна.</summary>
    public abstract class ViewModelBase : IViewModel, INotifyPropertyChanged
    {
        /// <summary>Возникает при изменении свойства модели представления.</summary>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>Возникает при запросе закрытия соответствующего представления.</summary>
        public event EventHandler CloseRequested;

        /// <summary>Тип представления, которое должен создать ViewManager.</summary>
        public abstract ViewKind ViewKind { get; }

        /// <summary>Отправляет уведомление об изменении свойства.</summary>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>Обновляет поле и отправляет уведомление, если значение изменилось.</summary>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value))
                return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>Просит ViewManager закрыть окно, связанное с данной ViewModel.</summary>
        protected void RequestClose()
        {
            var handler = CloseRequested;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        /// <summary>Освобождает ресурсы модели представления.</summary>
        public virtual void Dispose() { }
    }
}
