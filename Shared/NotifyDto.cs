using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Shared
{
    /// <summary>Базовый класс DTO, уведомляющий представление об изменении своих свойств.</summary>
    public abstract class NotifyDto : INotifyPropertyChanged
    {
        /// <summary>Возникает после изменения значения свойства DTO.</summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>Заменяет значение поля и отправляет уведомление, если значение изменилось.</summary>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }
    }
}
