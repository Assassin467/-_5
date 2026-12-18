# Счётчик калорий — референсный рефакторинг для практической работы №5

## Запуск

1. Откройте `Лаба_1.sln` в Visual Studio с установленной поддержкой .NET Framework 4.7.2 и WPF.
2. Выполните восстановление NuGet-пакетов.
3. Соберите решение. Запускаемым проектом остаётся `Presenter`.
4. Запустите приложение, выберите вариант доступа к БД, затем выберите представление `3. WPF (MVVM)`.

Варианты `1. Консольное (MVP)` и `2. Windows Forms (MVP)` оставлены для проверки прежней реализации.

## Структура MVVM

- `Presenter/ViewModels/ViewModelBase.cs` — базовая ViewModel и уведомления об изменениях собственных свойств.
- `Presenter/ViewModels/MainViewModel.cs` — каталог продуктов, список съеденного, пользовательские команды и синхронизация с Model.
- `Presenter/ViewModels/ProfileViewModel.cs` — создание и редактирование профиля.
- `Presenter/ViewModels/ProductEditViewModel.cs` — добавление и редактирование продукта.
- `Presenter/ViewModels/StatisticsViewModel.cs` — статистика за текущий день.
- `Presenter/ViewModels/ViewModelManager.cs` — создание и инициализация ViewModel, отправка события готовности.
- `Presenter/ViewModels/RelayCommand.cs` — реализация `ICommand` через делегаты.
- `WpfView/BaseView.cs` — общий базовый класс WPF-окон.
- `WpfView/ViewManager.cs` — выбор и создание соответствующего окна, установка `DataContext` и управление его жизненным циклом.
- `WpfView/Views/*.xaml` — пассивные представления без бизнес-логики в CodeBehind.
- `Shared/NotifyDto.cs` — общая реализация `INotifyPropertyChanged` для DTO.

## Принцип взаимодействия

1. `ViewModelManager` создаёт ViewModel и вызывает её `Initialize()`.
2. Подготовленная ViewModel передаётся через `IViewModelManager` / `ViewModelReadyEventArgs`.
3. `WpfView.ViewManager` выбирает окно по `ViewKind`, создаёт его, назначает `DataContext` и показывает.
4. WPF использует Binding и команды `ICommand`. Окна профиля и редактирования продукта открываются модально; статистика — немодально и обновляется при изменениях модели.
5. ViewModel вызывает операции `IModel` и подписывается на `DataChanged` для получения обновлённых DTO.

WPF-проект ссылается только на `Shared`, а не на `Presenter`. `Presenter` остаётся запускаемым проектом и собирает зависимости.

## Сохранение MVP

- `ConsoleUI` и `WinFormsView` не удалены.
- Старые презентеры и их интерфейсы сохранены.
- `Refresh()` в конструкторах презентеров оставлен.
- Удалена лишняя подписка `OpenStatisticsRequested += statisticsPresenter.Refresh`.
- Создание конкретных WinForms-форм перенесено в `WinFormsViewFactory`; `WinFormsApplication` работает через интерфейс `IWinFormsViewFactory`.
- Изменения `Logic.Mvp.PublishChanges()` из актуального пользовательского архива сохранены: при изменении продуктов формируются также данные съеденного и статистики; статистика формируется при изменении Products, Eaten, Profile или Statistics.

## Важное замечание о среде

Исходный проект использует .NET Framework 4.7.2, Entity Framework, Ninject и LocalDB. В среде подготовки архива не установлены .NET SDK / MSBuild / Mono, поэтому выполнить настоящую сборку WPF и запуск UI здесь не удалось. XML проектов и XAML проверены на корректность структуры, а ссылки на исходные файлы в проектах сверены. После открытия в Visual Studio обязательно выполните NuGet restore и Build.

Также в исходном `DataAccessLayer/DataContext.cs` сохранена прежняя абсолютная строка пути к MDF-файлу (`C:\Users\User-PC\OneDrive\Desktop\Лаба_1(2)\DataAccessLayer\CaloriesDatabase.mdf`). Это относится к существующему DAL, который по заданию не изменялся. Перед запуском на другом расположении проекта проверьте, что этот путь соответствует вашему компьютеру.
