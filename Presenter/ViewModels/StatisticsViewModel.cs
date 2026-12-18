using System;
using System.ComponentModel;
using System.Collections.Generic;
using Model;
using Shared;

namespace Presenter.ViewModels
{
    /// <summary>Модель представления статистики питания за текущий день.</summary>
    public sealed class StatisticsViewModel : ViewModelBase
    {
        private readonly IModel _model;
        private StatisticsDto _statistics;
        private BindingList<EatenGroupDto> _groups;

        public override ViewKind ViewKind
        {
            get { return Shared.ViewKind.Statistics; }
        }
        public StatisticsDto Statistics
        {
            get { return _statistics; }
            private set { SetProperty(ref _statistics, value); }
        }
        public BindingList<EatenGroupDto> Groups
        {
            get { return _groups; }
            private set { SetProperty(ref _groups, value); }
        }
        public RelayCommand CloseCommand { get; private set; }

        public StatisticsViewModel(IModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            Groups = new BindingList<EatenGroupDto>();
            CloseCommand = new RelayCommand(RequestClose);
        }

        /// <summary>Загружает статистику и подписывается на уведомления модели.</summary>
        public void Initialize()
        {
            UpdateStatistics(_model.GetStatisticsData());
            _model.DataChanged += OnModelChanged;
        }

        private void OnModelChanged(ModelChangedEventArgs e)
        {
            if ((e.Changes & (ModelChangeKind.Products | ModelChangeKind.Eaten |
                              ModelChangeKind.Profile | ModelChangeKind.Statistics)) != 0)
                UpdateStatistics(e.Statistics);
        }

        private void UpdateStatistics(StatisticsDto statistics)
        {
            Statistics = statistics;
            Groups.RaiseListChangedEvents = false;
            Groups.Clear();
            if (statistics != null && statistics.Groups != null)
            {
                foreach (var group in statistics.Groups)
                    Groups.Add(group);
            }
            Groups.RaiseListChangedEvents = true;
            Groups.ResetBindings();
        }

        public override void Dispose()
        {
            _model.DataChanged -= OnModelChanged;
            base.Dispose();
        }
    }
}
