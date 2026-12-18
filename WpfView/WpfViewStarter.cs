using System;
using System.Windows;
using Shared;

namespace WpfView
{
    /// <summary>Точка запуска WPF-представления, вызываемая из существующего Presenter.</summary>
    public sealed class WpfViewStarter
    {
        /// <summary>Создаёт WPF Application и передаёт управление ViewManager.</summary>
        /// <param name="viewModelManager">Менеджер, который подготавливает модели представления.</param>
        public void Run(IViewModelManager viewModelManager)
        {
            if (viewModelManager == null)
                throw new ArgumentNullException(nameof(viewModelManager));

            var application = new Application
            {
                ShutdownMode = ShutdownMode.OnExplicitShutdown
            };

            var viewManager = new ViewManager(application, viewModelManager);
            viewManager.Run();
        }
    }
}
