using System;
using System.Windows.Input;

namespace Presenter.ViewModels
{
    /// <summary>Простая реализация ICommand на основе делегатов выполнения и проверки возможности выполнения.</summary>
    public sealed class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        /// <summary>Возникает, когда необходимо повторно проверить доступность команды.</summary>
        public event EventHandler CanExecuteChanged;

        /// <summary>Создаёт команду.</summary>
        /// <param name="execute">Действие, выполняемое командой.</param>
        /// <param name="canExecute">Проверка возможности выполнения; может быть null.</param>
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>Проверяет, разрешено ли сейчас выполнение команды.</summary>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute();
        }

        /// <summary>Выполняет действие команды.</summary>
        public void Execute(object parameter)
        {
            _execute();
        }

        /// <summary>Уведомляет WPF о необходимости повторно проверить CanExecute.</summary>
        public void RaiseCanExecuteChanged()
        {
            var handler = CanExecuteChanged;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }
    }
}
