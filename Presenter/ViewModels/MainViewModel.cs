using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using Model;
using Shared;

namespace Presenter.ViewModels
{
    /// <summary>Модель представления главного окна: управляет каталогом, съеденным и переходами к другим окнам.</summary>
    public sealed class MainViewModel : ViewModelBase
    {
        private readonly IModel _model;
        private BindingList<ProductDto> _products;
        private BindingList<EatenEntryDto> _eatenEntries;
        private ProductDto _selectedProduct;
        private EatenEntryDto _selectedEatenEntry;
        private string _eatenWeightText = "100";
        private string _statusMessage;
        private StatisticsDto _statistics;
        private ProfileDto _profile;

        /// <summary>Запрашивает у ViewModelManager создание другой модели представления.</summary>
        public event EventHandler<ViewModelNavigationRequestEventArgs> NavigationRequested;

        public override ViewKind ViewKind { get { return Shared.ViewKind.Main; } }
        public BindingList<ProductDto> Products { get { return _products; } private set { SetProperty(ref _products, value); } }
        public BindingList<EatenEntryDto> EatenEntries { get { return _eatenEntries; } private set { SetProperty(ref _eatenEntries, value); } }
        public ProductDto SelectedProduct
        {
            get { return _selectedProduct; }
            set
            {
                if (SetProperty(ref _selectedProduct, value))
                {
                    EditProductCommand.RaiseCanExecuteChanged();
                    DeleteProductCommand.RaiseCanExecuteChanged();
                    AddEatenCommand.RaiseCanExecuteChanged();
                }
            }
        }
        public EatenEntryDto SelectedEatenEntry
        {
            get { return _selectedEatenEntry; }
            set
            {
                if (SetProperty(ref _selectedEatenEntry, value))
                    RemoveEatenCommand.RaiseCanExecuteChanged();
            }
        }
        public string EatenWeightText
        {
            get { return _eatenWeightText; }
            set
            {
                if (SetProperty(ref _eatenWeightText, value))
                    AddEatenCommand.RaiseCanExecuteChanged();
            }
        }
        public string StatusMessage { get { return _statusMessage; } set { SetProperty(ref _statusMessage, value); } }
        public StatisticsDto Statistics { get { return _statistics; } private set { SetProperty(ref _statistics, value); } }
        public ProfileDto Profile { get { return _profile; } private set { SetProperty(ref _profile, value); } }

        public RelayCommand AddProductCommand { get; private set; }
        public RelayCommand EditProductCommand { get; private set; }
        public RelayCommand DeleteProductCommand { get; private set; }
        public RelayCommand AddEatenCommand { get; private set; }
        public RelayCommand RemoveEatenCommand { get; private set; }
        public RelayCommand ResetDayCommand { get; private set; }
        public RelayCommand OpenProfileCommand { get; private set; }
        public RelayCommand OpenStatisticsCommand { get; private set; }

        public MainViewModel(IModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            Products = new BindingList<ProductDto>();
            EatenEntries = new BindingList<EatenEntryDto>();

            AddProductCommand = new RelayCommand(RequestAddProduct);
            EditProductCommand = new RelayCommand(RequestEditProduct, () => SelectedProduct != null);
            DeleteProductCommand = new RelayCommand(DeleteSelectedProduct, () => SelectedProduct != null);
            AddEatenCommand = new RelayCommand(AddEaten, CanAddEaten);
            RemoveEatenCommand = new RelayCommand(RemoveSelectedEaten, () => SelectedEatenEntry != null);
            ResetDayCommand = new RelayCommand(ResetDay, () => EatenEntries.Count > 0);
            OpenProfileCommand = new RelayCommand(() => RequestNavigation(Shared.ViewKind.Profile));
            OpenStatisticsCommand = new RelayCommand(() => RequestNavigation(Shared.ViewKind.Statistics));
        }

        /// <summary>Загружает начальные данные и начинает отслеживать изменения модели.</summary>
        public void Initialize()
        {
            RefreshAll();
            _model.DataChanged += OnModelChanged;
        }

        private void RefreshAll()
        {
            ReplaceItems(Products, _model.GetProductsData());
            ReplaceItems(EatenEntries, _model.GetEatenData());
            Statistics = _model.GetStatisticsData();
            Profile = _model.GetProfileData();
            ResetDayCommand.RaiseCanExecuteChanged();
        }

        private void OnModelChanged(ModelChangedEventArgs e)
        {
            if ((e.Changes & ModelChangeKind.Products) != 0)
            {
                SelectedProduct = null;
                ReplaceItems(Products, e.Products);
            }

            if ((e.Changes & (ModelChangeKind.Eaten | ModelChangeKind.Products)) != 0)
            {
                SelectedEatenEntry = null;
                ReplaceItems(EatenEntries, e.Eaten);
            }

            if ((e.Changes & ModelChangeKind.Profile) != 0)
                Profile = e.Profile;

            if ((e.Changes & (ModelChangeKind.Products | ModelChangeKind.Eaten |
                              ModelChangeKind.Profile | ModelChangeKind.Statistics)) != 0)
                Statistics = e.Statistics;

            ResetDayCommand.RaiseCanExecuteChanged();
        }

        private static void ReplaceItems<T>(BindingList<T> target, System.Collections.Generic.IList<T> source)
        {
            target.RaiseListChangedEvents = false;
            target.Clear();
            if (source != null)
            {
                foreach (var item in source)
                    target.Add(item);
            }
            target.RaiseListChangedEvents = true;
            target.ResetBindings();
        }

        private void RequestAddProduct()
        {
            RequestNavigation(Shared.ViewKind.ProductEditor);
        }

        private void RequestEditProduct()
        {
            RequestNavigation(Shared.ViewKind.ProductEditor, SelectedProduct);
        }

        private void DeleteSelectedProduct()
        {
            if (SelectedProduct == null)
                return;

            string name = SelectedProduct.Name;
            if (_model.DeleteProductData(SelectedProduct.Id))
                StatusMessage = "Продукт «" + name + "» и связанные записи удалены.";
            else
                StatusMessage = "Не удалось удалить продукт.";
        }

        private bool CanAddEaten()
        {
            double weight;
            return SelectedProduct != null && double.TryParse(EatenWeightText, NumberStyles.Number,
                CultureInfo.CurrentCulture, out weight) && weight > 0 && weight <= 100000;
        }

        private void AddEaten()
        {
            double weight;
            if (!double.TryParse(EatenWeightText, NumberStyles.Number, CultureInfo.CurrentCulture, out weight))
                return;

            var result = _model.AddEatenData(SelectedProduct.Id, weight);
            StatusMessage = result.IsSuccess ? "Запись о съеденном добавлена." : result.Error;
        }

        private void RemoveSelectedEaten()
        {
            if (SelectedEatenEntry == null)
                return;

            int index = EatenEntries.IndexOf(SelectedEatenEntry);
            if (index >= 0 && _model.RemoveEatenData(index))
                StatusMessage = "Запись о съеденном удалена.";
            else
                StatusMessage = "Не удалось удалить выбранную запись.";
        }

        private void ResetDay()
        {
            _model.ResetDayData();
            StatusMessage = "Начат новый день. Список съеденного очищен.";
        }

        private void RequestNavigation(ViewKind kind, ProductDto product = null)
        {
            var handler = NavigationRequested;
            if (handler != null)
                handler(this, new ViewModelNavigationRequestEventArgs(kind, product));
        }

        public override void Dispose()
        {
            _model.DataChanged -= OnModelChanged;
            base.Dispose();
        }
    }
}
