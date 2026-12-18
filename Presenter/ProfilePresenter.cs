using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Shared;

namespace Presenter
{
    /// <summary>Обрабатывает отображение и сохранение профиля пользователя.</summary>
    public sealed class ProfilePresenter : IDisposable
    {
        private readonly IProfileView _view;
        private readonly IModel _model;
        private bool _disposed;
        /// <summary>Создаёт презентер профиля, загружает профиль и связывает событие сохранения.</summary>
        /// <param name="view">Абстракция представления профиля.</param>
        /// <param name="model">Абстракция бизнес-модели приложения.</param>
        public ProfilePresenter(IProfileView view, IModel model)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _model = model ?? throw new ArgumentNullException(nameof(model));

            _view.SaveProfileRequested += OnSaveProfile;
            _model.DataChanged += OnModelChanged;
            _view.DisplayProfile(_model.GetProfileData());
        }
        private void OnSaveProfile(ProfileEventArgs e)
        {
            var result = _model.SaveProfileData(e.Profile);
            var updatedProfile = result.IsSuccess ? _model.GetProfileData() : null;
            _view.DisplaySaveResult(result, updatedProfile);
        }
        private void OnModelChanged(ModelChangedEventArgs e)
        {
            if ((e.Changes & ModelChangeKind.Profile) != 0)
                _view.DisplayProfile(e.Profile);
        }
        /// <summary>Отписывается от событий View и Model.</summary>
        public void Dispose()
        {
            if (_disposed) return;
            _view.SaveProfileRequested -= OnSaveProfile;
            _model.DataChanged -= OnModelChanged;
            _disposed = true;
        }
    }
}
