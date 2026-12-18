using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Shared;

namespace Presenter
{
    /// <summary>Получает статистику из модели и обновляет соответствующее представление.</summary>
    public sealed class StatisticsPresenter : IDisposable
    {
        private readonly IStatisticsView _view;
        private readonly IModel _model;
        private bool _disposed;
        /// <summary>Создаёт презентер статистики и подписывается на изменения модели.</summary>
        /// <param name="view">Абстракция представления статистики.</param>
        /// <param name="model">Абстракция бизнес-модели приложения.</param>
        public StatisticsPresenter(IStatisticsView view, IModel model)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _model.DataChanged += OnModelChanged;
            Refresh();
        }
        /// <summary>Пересчитывает статистику и передаёт её представлению.</summary>
        public void Refresh()
        {
            _view.DisplayStatistics(_model.GetStatisticsData());
        }
        private void OnModelChanged(ModelChangedEventArgs e)
        {
            if ((e.Changes & (ModelChangeKind.Products | ModelChangeKind.Eaten | ModelChangeKind.Profile | ModelChangeKind.Statistics)) != 0)
                _view.DisplayStatistics(e.Statistics);
        }
        /// <summary>Отписывается от события изменения модели.</summary>
        public void Dispose()
        {
            if (_disposed) return;
            _model.DataChanged -= OnModelChanged;
            _disposed = true;
        }
    }
}
