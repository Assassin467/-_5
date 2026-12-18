using System;
using System.ComponentModel;
using System.Globalization;
using Model;
using Shared;

namespace Presenter.ViewModels
{
    /// <summary>Модель представления создания и редактирования профиля пользователя.</summary>
    public sealed class ProfileViewModel : ViewModelBase
    {
        private readonly IModel _model;
        private ProfileDto _profile;
        private string _statusMessage;
        private string _weightText;
        private string _heightText;
        private string _ageText;

        public override ViewKind ViewKind
        {
            get { return Shared.ViewKind.Profile; }
        }
        public ProfileDto Profile
        {
            get { return _profile; }
            private set { SetProperty(ref _profile, value);}
        }
        public string StatusMessage
        {
            get { return _statusMessage; }
            set { SetProperty(ref _statusMessage, value);
            }
        }
        public string WeightText
        {
            get { return _weightText; }
            set { if (SetProperty(ref _weightText, value))
                    SaveCommand.RaiseCanExecuteChanged();
            }
        }
        public string HeightText
        {
            get { return _heightText; }
            set { if (SetProperty(ref _heightText, value))
                    SaveCommand.RaiseCanExecuteChanged();
            }
        }
        public string AgeText
        {
            get { return _ageText; }
            set { if (SetProperty(ref _ageText, value))
                    SaveCommand.RaiseCanExecuteChanged();
            }
        }
        public ChoiceItem[] ActivityLevels { get; private set; }
        public ChoiceItem[] Goals { get; private set; }
        public RelayCommand SaveCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }

        public ProfileViewModel(IModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            ActivityLevels = new[]
            {
                new ChoiceItem(1, "1 — Сидячий образ жизни"),
                new ChoiceItem(2, "2 — Лёгкая активность"),
                new ChoiceItem(3, "3 — Средняя активность"),
                new ChoiceItem(4, "4 — Высокая активность"),
                new ChoiceItem(5, "5 — Очень высокая активность")
            };
            Goals = new[]
            {
                new ChoiceItem(-1, "Дефицит (-15%)"),
                new ChoiceItem(0, "Поддержание"),
                new ChoiceItem(1, "Профицит (+15%)")
            };
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(RequestClose);
        }

        /// <summary>Загружает профиль из модели или начальные значения для первого запуска.</summary>
        public void Initialize()
        {
            Profile = _model.GetProfileData() ?? new ProfileDto(0, 0, 18, true, 1, 0);
            _weightText = Profile.WeightKg > 0 ? Profile.WeightKg.ToString(CultureInfo.CurrentCulture) : string.Empty;
            _heightText = Profile.HeightCm > 0 ? Profile.HeightCm.ToString(CultureInfo.CurrentCulture) : string.Empty;
            _ageText = Profile.Age > 0 ? Profile.Age.ToString(CultureInfo.CurrentCulture) : string.Empty;
            OnPropertyChanged(nameof(WeightText));
            OnPropertyChanged(nameof(HeightText));
            OnPropertyChanged(nameof(AgeText));
            Profile.PropertyChanged += OnProfileChanged;
            SaveCommand.RaiseCanExecuteChanged();
        }

        private void OnProfileChanged(object sender, PropertyChangedEventArgs e)
        {
            SaveCommand.RaiseCanExecuteChanged();
        }

        private bool CanSave()
        {
            double weight, height;
            int age;
            return Profile != null &&
                double.TryParse(WeightText, NumberStyles.Number, CultureInfo.CurrentCulture, out weight) && weight > 0 && weight <= 500 &&
                double.TryParse(HeightText, NumberStyles.Number, CultureInfo.CurrentCulture, out height) && height > 0 && height <= 300 &&
                int.TryParse(AgeText, NumberStyles.Integer, CultureInfo.CurrentCulture, out age) && age >= 18 && age <= 80 &&
                Profile.ActivityLevel >= 1 && Profile.ActivityLevel <= 5 &&
                Profile.Goal >= -1 && Profile.Goal <= 1;
        }

        private void Save()
        {
            if (!CanSave())
            {
                StatusMessage = "Проверьте вес, рост, возраст и остальные параметры профиля.";
                return;
            }

            Profile.WeightKg = double.Parse(WeightText, CultureInfo.CurrentCulture);
            Profile.HeightCm = double.Parse(HeightText, CultureInfo.CurrentCulture);
            Profile.Age = int.Parse(AgeText, CultureInfo.CurrentCulture);

            var result = _model.SaveProfileData(Profile);
            if (!result.IsSuccess)
            {
                StatusMessage = result.Error;
                return;
            }

            var updatedProfile = _model.GetProfileData();
            if (updatedProfile != null)
            {
                Profile.PropertyChanged -= OnProfileChanged;
                Profile = updatedProfile;
                Profile.PropertyChanged += OnProfileChanged;
                StatusMessage = "Нормы рассчитаны: " + updatedProfile.DailyCalorieNorm.ToString("F1") +
                    " ккал; Б " + updatedProfile.DailyProteinNorm.ToString("F1") +
                    " г; Ж " + updatedProfile.DailyFatNorm.ToString("F1") +
                    " г; У " + updatedProfile.DailyCarbsNorm.ToString("F1") + " г.";
            }

            RequestClose();
        }

        public override void Dispose()
        {
            if (Profile != null)
                Profile.PropertyChanged -= OnProfileChanged;
            base.Dispose();
        }
    }
}
