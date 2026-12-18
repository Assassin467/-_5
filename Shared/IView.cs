using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Базовый контракт представления. Содержит общие способы показа сообщений.
    /// </summary>
    public interface IView
    {
        /// <summary>Показывает пользователю информационное сообщение.</summary>
        /// <param name="message">Текст информационного сообщения.</param>
        void ShowMessage(string message);

        /// <summary>Показывает пользователю сообщение об ошибке.</summary>
        /// <param name="error">Текст ошибки.</param>
        void ShowError(string error);
    }
}
