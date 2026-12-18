using System;
using Model;
using Shared;

namespace Presenter
{
    /// <summary>Связывает Model с абстракциями WinForms-представлений, не создавая конкретные формы.</summary>
    public sealed class WinFormsApplication
    {
        private readonly IModel _model;
        private readonly IWinFormsViewFactory _viewFactory;

        /// <summary>Создаёт координатор WinForms-приложения.</summary>
        /// <param name="model">Абстракция модели приложения.</param>
        /// <param name="viewFactory">Фабрика, реализованная на стороне WinFormsView.</param>
        public WinFormsApplication(IModel model, IWinFormsViewFactory viewFactory)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _viewFactory = viewFactory ?? throw new ArgumentNullException(nameof(viewFactory));
        }

        /// <summary>Показывает профиль при первом запуске, затем запускает главное окно.</summary>
        /// <param name="profileAlreadyExists">Признак наличия сохранённого профиля.</param>
        public void Run(bool profileAlreadyExists)
        {
            if (!profileAlreadyExists && !ShowProfile())
                return;

            ProductPresenter productPresenter = null;
            EatenPresenter eatenPresenter = null;
            try
            {
                _viewFactory.RunMainView(view =>
                {
                    productPresenter = new ProductPresenter(view, _model);
                    eatenPresenter = new EatenPresenter(view, _model);
                    view.OpenProfileRequested += OpenProfile;
                    view.OpenStatisticsRequested += OpenStatistics;
                });
            }
            finally
            {
                if (eatenPresenter != null) eatenPresenter.Dispose();
                if (productPresenter != null) productPresenter.Dispose();
            }
        }

        private void OpenProfile()
        {
            ShowProfile();
        }

        private bool ShowProfile()
        {
            ProfilePresenter presenter = null;
            try
            {
                return _viewFactory.ShowProfileDialog(view =>
                {
                    presenter = new ProfilePresenter(view, _model);
                });
            }
            finally
            {
                if (presenter != null) presenter.Dispose();
            }
        }

        private void OpenStatistics()
        {
            StatisticsPresenter presenter = null;
            try
            {
                _viewFactory.ShowStatisticsDialog(view =>
                {
                    presenter = new StatisticsPresenter(view, _model);
                });
            }
            finally
            {
                if (presenter != null) presenter.Dispose();
            }
        }
    }
}
