using System;
using System.Collections.Generic;
using System.Windows;
using Shared;
using WpfView.Views;

namespace WpfView
{
    /// <summary>Создаёт и отображает конкретные WPF-окна для подготовленных ViewModel.</summary>
    public sealed class ViewManager
    {
        private readonly Application _application;
        private readonly IViewModelManager _viewModelManager;
        private readonly Dictionary<IViewModel, BaseView> _openViews = new Dictionary<IViewModel, BaseView>();
        private bool _mainViewStarted;

        /// <summary>Создаёт менеджер представлений.</summary>
        /// <param name="application">Экземпляр WPF Application.</param>
        /// <param name="viewModelManager">Абстракция менеджера моделей представления.</param>
        public ViewManager(Application application, IViewModelManager viewModelManager)
        {
            _application = application ?? throw new ArgumentNullException(nameof(application));
            _viewModelManager = viewModelManager ?? throw new ArgumentNullException(nameof(viewModelManager));
        }

        /// <summary>Подписывается на готовность ViewModel и запускает сценарий приложения.</summary>
        public void Run()
        {
            _viewModelManager.ViewModelReady += OnViewModelReady;
            _viewModelManager.Start();

            // При отмене первичного создания профиля главное окно не создаётся.
            if (!_mainViewStarted)
                _application.Shutdown();
        }

        private void OnViewModelReady(object sender, ViewModelReadyEventArgs e)
        {
            BaseView view = CreateView(e.ViewModel.ViewKind);
            view.DataContext = e.ViewModel;
            _openViews.Add(e.ViewModel, view);

            e.ViewModel.CloseRequested += OnCloseRequested;
            view.Closed += (s, args) => OnViewClosed(e.ViewModel, view);

            if (e.ViewModel.ViewKind == ViewKind.Main)
            {
                _mainViewStarted = true;
                _application.MainWindow = view;
                _application.ShutdownMode = ShutdownMode.OnMainWindowClose;
                _application.Run(view);
            }
            else
            {
                if (_application.MainWindow != null && !ReferenceEquals(_application.MainWindow, view))
                    view.Owner = _application.MainWindow;

                // Статистика остаётся открытой, пока пользователь работает с главным окном.
                // Это позволяет наглядно проверить обновление через DataChanged.
                if (e.ViewModel.ViewKind == ViewKind.Statistics)
                    view.Show();
                else
                    view.ShowDialog();
            }
        }

        private BaseView CreateView(ViewKind kind)
        {
            switch (kind)
            {
                case ViewKind.Main:
                    return new MainView();
                case ViewKind.Profile:
                    return new ProfileView();
                case ViewKind.ProductEditor:
                    return new ProductEditView();
                case ViewKind.Statistics:
                    return new StatisticsView();
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, "Неизвестный тип представления.");
            }
        }

        private void OnCloseRequested(object sender, EventArgs e)
        {
            var viewModel = sender as IViewModel;
            BaseView view;
            if (viewModel != null && _openViews.TryGetValue(viewModel, out view))
                view.Close();
        }

        private void OnViewClosed(IViewModel viewModel, BaseView view)
        {
            viewModel.CloseRequested -= OnCloseRequested;
            _openViews.Remove(viewModel);
            viewModel.Dispose();
        }
    }
}
