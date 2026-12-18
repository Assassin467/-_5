using System;
using Model;
using Shared;

namespace Presenter.ViewModels
{
    /// <summary>Создаёт и инициализирует ViewModel, а затем сообщает ViewManager о готовности.</summary>
    public sealed class ViewModelManager : IViewModelManager
    {
        private readonly IModel _model;
        private bool _started;

        /// <summary>Возникает после подготовки очередной модели представления.</summary>
        public event EventHandler<ViewModelReadyEventArgs> ViewModelReady;

        public ViewModelManager(IModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
        }

        /// <summary>Создаёт профиль при первом запуске, затем подготавливает главную ViewModel.</summary>
        public void Start()
        {
            if (_started)
                throw new InvalidOperationException("ViewModelManager уже запущен.");
            _started = true;

            if (_model.GetProfileData() == null)
            {
                var profileViewModel = new ProfileViewModel(_model);
                profileViewModel.Initialize();
                PublishReady(profileViewModel);

                // ShowDialog в ViewManager возвращает управление только после закрытия окна профиля.
                if (_model.GetProfileData() == null)
                    return;
            }

            CreateMainViewModel();
        }

        private void CreateMainViewModel()
        {
            var viewModel = new MainViewModel(_model);
            viewModel.NavigationRequested += OnNavigationRequested;
            viewModel.Initialize();
            PublishReady(viewModel);
        }

        private void OnNavigationRequested(object sender, ViewModelNavigationRequestEventArgs e)
        {
            switch (e.ViewKind)
            {
                case ViewKind.Profile:
                    var profile = new ProfileViewModel(_model);
                    profile.Initialize();
                    PublishReady(profile);
                    break;
                case ViewKind.Statistics:
                    var statistics = new StatisticsViewModel(_model);
                    statistics.Initialize();
                    PublishReady(statistics);
                    break;
                case ViewKind.ProductEditor:
                    var productEditor = new ProductEditViewModel(_model, e.Product);
                    PublishReady(productEditor);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(e.ViewKind));
            }
        }

        private void PublishReady(IViewModel viewModel)
        {
            var handler = ViewModelReady;
            if (handler != null)
                handler(this, new ViewModelReadyEventArgs(viewModel));
        }
    }
}
