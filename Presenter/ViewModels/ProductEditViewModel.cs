using System;
using System.ComponentModel;
using System.Globalization;
using Model;
using Shared;

namespace Presenter.ViewModels
{
    /// <summary>Модель представления добавления и редактирования продукта.</summary>
    public sealed class ProductEditViewModel : ViewModelBase
    {
        private readonly IModel _model;
        private ProductDto _product;
        private string _statusMessage;
        private string _proteinsText;
        private string _fatsText;
        private string _carbsText;
        private string _caloriesText;
        private bool _isNew;

        public override ViewKind ViewKind 
        {
            get { return ViewKind.ProductEditor; } 
        }
        public ProductDto Product
        {
            get { return _product; }
            private set { SetProperty(ref _product, value); }
        }
        public bool IsNew
        {
            get { return _isNew; }
            private set { SetProperty(ref _isNew, value);
                OnPropertyChanged(nameof(WindowTitle));
            } 
        }
        public string WindowTitle
        {
            get { return IsNew ? "Добавление продукта" : "Редактирование продукта"; }
        }
        public string StatusMessage
        {
            get { return _statusMessage; }
            set { SetProperty(ref _statusMessage, value); }
        }
        public string ProteinsText
        {
            get { return _proteinsText; }
            set { if (SetProperty(ref _proteinsText, value))
                    SaveCommand.RaiseCanExecuteChanged(); }
        }
        public string FatsText
        {
            get { return _fatsText; }
            set { if (SetProperty(ref _fatsText, value))
                    SaveCommand.RaiseCanExecuteChanged(); }
        }
        public string CarbsText
        {
            get { return _carbsText; }
            set { if (SetProperty(ref _carbsText, value))
                    SaveCommand.RaiseCanExecuteChanged(); }
        }
        public string CaloriesText 
        {
            get { return _caloriesText; }
            set { if (SetProperty(ref _caloriesText, value))
                    SaveCommand.RaiseCanExecuteChanged(); }
        }
        public RelayCommand SaveCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }

        public ProductEditViewModel(IModel model, ProductDto product)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            IsNew = product == null;
            Product = product == null
                ? new ProductDto(0, string.Empty, 0, 0, 0, 0)
                : new ProductDto(product.Id, product.Name, product.Proteins, product.Fats, product.Carbs, product.Calories);

            _proteinsText = Product.Proteins.ToString(CultureInfo.CurrentCulture);
            _fatsText = Product.Fats.ToString(CultureInfo.CurrentCulture);
            _carbsText = Product.Carbs.ToString(CultureInfo.CurrentCulture);
            _caloriesText = Product.Calories.ToString(CultureInfo.CurrentCulture);

            Product.PropertyChanged += OnProductChanged;
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(RequestClose);
        }

        private void OnProductChanged(object sender, PropertyChangedEventArgs e)
        {
            SaveCommand.RaiseCanExecuteChanged();
        }

        private bool CanSave()
        {
            double proteins, fats, carbs, calories;
            return Product != null && !string.IsNullOrWhiteSpace(Product.Name) &&
                TryParseNonNegative(ProteinsText, out proteins) &&
                TryParseNonNegative(FatsText, out fats) &&
                TryParseNonNegative(CarbsText, out carbs) &&
                TryParseNonNegative(CaloriesText, out calories);
        }

        private static bool TryParseNonNegative(string value, out double result)
        {
            return double.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out result) &&
                   !double.IsNaN(result) && !double.IsInfinity(result) && result >= 0;
        }

        private void Save()
        {
            double proteins, fats, carbs, calories;
            if (!CanSave() || !TryParseNonNegative(ProteinsText, out proteins) ||
                !TryParseNonNegative(FatsText, out fats) || !TryParseNonNegative(CarbsText, out carbs) ||
                !TryParseNonNegative(CaloriesText, out calories))
                return;

            Product.Proteins = proteins;
            Product.Fats = fats;
            Product.Carbs = carbs;
            Product.Calories = calories;

            OperationResultDto result = IsNew
                ? _model.AddProductData(Product)
                : _model.UpdateProductData(Product);

            if (!result.IsSuccess)
            {
                StatusMessage = result.Error;
                return;
            }

            StatusMessage = IsNew ? "Продукт добавлен." : "Продукт обновлён.";
            RequestClose();
        }

        public override void Dispose()
        {
            if (Product != null)
                Product.PropertyChanged -= OnProductChanged;
            base.Dispose();
        }
    }
}
