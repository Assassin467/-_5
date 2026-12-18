using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Shared;

namespace Presenter
{
    /// <summary>Обрабатывает пользовательские действия со списком съеденного.</summary>
    public sealed class EatenPresenter : IDisposable
    {
        private readonly IEatenView _view;
        private readonly IModel _model;
        private bool _disposed;
        /// <summary>Создаёт презентер съеденного и подписывается на события представления.</summary>
        /// <param name="view">Абстракция представления съеденных продуктов.</param>
        /// <param name="model">Абстракция бизнес-модели приложения.</param>
        public EatenPresenter(IEatenView view, IModel model)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _model = model ?? throw new ArgumentNullException(nameof(model));

            _view.AddEatenRequested += OnAddEaten;
            _view.RemoveEatenRequested += OnRemoveEaten;
            _view.ResetDayRequested += OnResetDay;
            _model.DataChanged += OnModelChanged;

            Refresh();
        }
        /// <summary>Запрашивает актуальные записи о съеденном и отображает их.</summary>
        public void Refresh()
        {
            _view.DisplayEaten(_model.GetEatenData());
        }
        private void OnAddEaten(AddEatenEventArgs e)
        {
            var result = _model.AddEatenData(e.ProductId, e.WeightGrams);
            if (!result.IsSuccess)
                _view.ShowError(result.Error);
            else
                _view.ShowMessage("Запись о съеденном добавлена.");
        }
        private void OnRemoveEaten(RemoveEatenEventArgs e)
        {
            if (!_model.RemoveEatenData(e.Index))
                _view.ShowError("Не удалось удалить выбранную запись.");
            else
                _view.ShowMessage("Запись удалена.");
        }
        private void OnResetDay()
        {
            _model.ResetDayData();
            _view.ShowMessage("Начат новый день. Список съеденного очищен.");
        }
        private void OnModelChanged(ModelChangedEventArgs e)
        {
            if ((e.Changes & (ModelChangeKind.Eaten | ModelChangeKind.Products)) != 0)
                _view.DisplayEaten(e.Eaten);
        }
        /// <summary>Отписывается от событий View и Model.</summary>
        public void Dispose()
        {
            if (_disposed) return;
            _view.AddEatenRequested -= OnAddEaten;
            _view.RemoveEatenRequested -= OnRemoveEaten;
            _view.ResetDayRequested -= OnResetDay;
            _model.DataChanged -= OnModelChanged;
            _disposed = true;
        }
    }
}
