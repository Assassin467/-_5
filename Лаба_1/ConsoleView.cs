using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace ConsoleUi
{
    /// <summary>
    /// Единое консольное представление приложения. Отвечает только за ввод,
    /// вывод и генерацию событий; бизнес-операции выполняют Presenter и Model.
    /// </summary>
    public sealed class ConsoleView : IMainView, IProfileView, IStatisticsView
    {
        private List<ProductDto> _products = new List<ProductDto>();
        private List<EatenEntryDto> _eaten = new List<EatenEntryDto>();
        private ProfileDto _profile;
        private StatisticsDto _statistics;
        private bool _lastProfileSaveSucceeded;

        /// <summary>Возникает при запросе пользователя на добавление продукта.</summary>
        public event Action<ProductEventArgs> AddProductRequested;
        /// <summary>Возникает при запросе пользователя на изменение продукта.</summary>
        public event Action<ProductEventArgs> UpdateProductRequested;
        /// <summary>Возникает при запросе пользователя на удаление продукта.</summary>
        public event Action<DeleteProductEventArgs> DeleteProductRequested;
        /// <summary>Возникает при запросе пользователя на добавление съеденного.</summary>
        public event Action<AddEatenEventArgs> AddEatenRequested;
        /// <summary>Возникает при запросе пользователя на удаление записи о съеденном.</summary>
        public event Action<RemoveEatenEventArgs> RemoveEatenRequested;
        /// <summary>Возникает при запросе пользователя на начало нового дня.</summary>
        public event Action ResetDayRequested;
        /// <summary>Возникает при запросе пользователя на открытие профиля.</summary>
        public event Action OpenProfileRequested;
        /// <summary>Возникает при запросе пользователя на открытие статистики.</summary>
        public event Action OpenStatisticsRequested;
        /// <summary>Возникает при подтверждении введённых данных профиля.</summary>
        public event Action<ProfileEventArgs> SaveProfileRequested;

        /// <summary>Начинает основной цикл взаимодействия с пользователем через консоль.</summary>
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("ПРИЛОЖЕНИЕ ДЛЯ ПОДСЧЁТА КАЛОРИЙ");
                Console.WriteLine(_profile == null ? "Профиль не настроен" : "Дневная норма: " + _profile.DailyCalorieNorm.ToString("F0") + " ккал");
                Console.WriteLine();
                Console.WriteLine("1. Управление продуктами");
                Console.WriteLine("2. Управление съеденным");
                Console.WriteLine("3. Статистика за день");
                Console.WriteLine("4. Профиль пользователя");
                Console.WriteLine("5. Начать новый день");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": RunProductsMenu(); break;
                    case "2": RunEatenMenu(); break;
                    case "3": ShowStatisticsScreen(); break;
                    case "4": OpenProfileRequested?.Invoke(); break;
                    case "5": ConfirmResetDay(); break;
                    case "0": return;
                    default: Pause("Неверный пункт меню."); break;
                }
            }
        }

        /// <summary>Запрашивает у пользователя данные профиля и публикует событие сохранения.</summary>
        /// <returns>true, если профиль после работы формы существует; иначе false.</returns>
        public bool RunProfileEditor()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ПРОФИЛЬ ПОЛЬЗОВАТЕЛЯ ===");
                Console.WriteLine("Введите 0 в поле веса для отмены.\n");

                double weight = ReadDouble("Вес (кг): ", 0, 500);
                if (weight == 0)
                    return _profile != null;

                double height = ReadDouble("Рост (см): ", 1, 300);
                int age = ReadInt("Возраст: ", 18, 80);

                Console.Write("Пол (m — мужской, f — женский): ");
                bool isMale = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant() == "m";

                Console.WriteLine("Уровень активности:");
                Console.WriteLine("1 — сидячий; 2 — лёгкий; 3 — средний; 4 — высокий; 5 — очень высокий");
                int activityLevel = ReadInt("Выбор (1–5): ", 1, 5);

                Console.WriteLine("Цель: -1 — дефицит; 0 — поддержание; 1 — профицит");
                int goal = ReadInt("Выбор (-1/0/1): ", -1, 1);

                _lastProfileSaveSucceeded = false;
                SaveProfileRequested?.Invoke(new ProfileEventArgs(new ProfileDto(weight, height, age, isMale, activityLevel, goal)));

                if (_lastProfileSaveSucceeded)
                {
                    Pause("Нажмите Enter для продолжения.");
                    return true;
                }

                Console.Write("Повторить ввод профиля? (y/n): ");
                if ((Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant() != "y")
                    return _profile != null;
            }
        }

        /// <summary>Сохраняет полученный от Presenter список продуктов для последующего вывода.</summary>
        /// <param name="products">Актуальный список продуктов.</param>
        public void DisplayProducts(List<ProductDto> products)
        {
            _products = products ?? new List<ProductDto>();
        }

        /// <summary>Сохраняет полученный от Presenter список съеденного.</summary>
        /// <param name="eaten">Актуальный список записей о съеденном.</param>
        public void DisplayEaten(List<EatenEntryDto> eaten)
        {
            _eaten = eaten ?? new List<EatenEntryDto>();
        }

        /// <summary>Сохраняет данные профиля, полученные от Presenter.</summary>
        /// <param name="profile">Текущий профиль или null, если он отсутствует.</param>
        public void DisplayProfile(ProfileDto profile)
        {
            _profile = profile;
        }

        /// <summary>Отображает результат сохранения профиля и обновляет локальные данные.</summary>
        /// <param name="result">Результат сохранения профиля.</param>
        /// <param name="updatedProfile">Обновлённый профиль при успехе; иначе null.</param>
        public void DisplaySaveResult(OperationResultDto result, ProfileDto updatedProfile)
        {
            _lastProfileSaveSucceeded = result != null && result.IsSuccess;
            if (_lastProfileSaveSucceeded)
            {
                _profile = updatedProfile;
                Console.WriteLine("\nПрофиль сохранён.");
                if (_profile != null)
                {
                    Console.WriteLine("Дневная норма: " + _profile.DailyCalorieNorm.ToString("F1") + " ккал");
                    Console.WriteLine("Б: " + _profile.DailyProteinNorm.ToString("F1") + " г, Ж: " + _profile.DailyFatNorm.ToString("F1") + " г, У: " + _profile.DailyCarbsNorm.ToString("F1") + " г");
                }
            }
            else
            {
                ShowError(result == null ? "Не удалось сохранить профиль." : result.Error);
            }
        }

        /// <summary>Сохраняет статистику, полученную от Presenter.</summary>
        /// <param name="statistics">Статистика питания за текущий день.</param>
        public void DisplayStatistics(StatisticsDto statistics)
        {
            _statistics = statistics;
        }

        /// <summary>Выводит информационное сообщение в консоль.</summary>
        /// <param name="message">Текст сообщения.</param>
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        /// <summary>Выводит сообщение об ошибке в консоль.</summary>
        /// <param name="error">Текст ошибки.</param>
        public void ShowError(string error)
        {
            Console.WriteLine("Ошибка: " + error);
        }

        private void RunProductsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== УПРАВЛЕНИЕ ПРОДУКТАМИ ===");
                PrintProducts();
                Console.WriteLine();
                Console.WriteLine("1. Добавить продукт");
                Console.WriteLine("2. Изменить продукт");
                Console.WriteLine("3. Удалить продукт");
                Console.WriteLine("0. Назад");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": AddProduct(); break;
                    case "2": UpdateProduct(); break;
                    case "3": DeleteProduct(); break;
                    case "0": return;
                    default: Pause("Неверный пункт меню."); break;
                }
            }
        }

        private void AddProduct()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ ПРОДУКТА ===");
            string name = ReadText("Название: ");
            double proteins = ReadDouble("Белки на 100 г: ", 0, 100);
            double fats = ReadDouble("Жиры на 100 г: ", 0, 100);
            double carbs = ReadDouble("Углеводы на 100 г: ", 0, 100);
            double calories = ReadDouble("Калорийность (0 — рассчитать автоматически): ", 0, 2000);

            AddProductRequested?.Invoke(new ProductEventArgs(new ProductDto(0, name, proteins, fats, carbs, calories)));
            Pause("Нажмите Enter для продолжения.");
        }

        private void UpdateProduct()
        {
            if (_products.Count == 0)
            {
                Pause("Список продуктов пуст.");
                return;
            }

            int id = ReadInt("Id продукта для изменения: ", 1, int.MaxValue);
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                Pause("Продукт не найден.");
                return;
            }

            Console.WriteLine("Новые значения. Введите 0 для числового поля, чтобы оставить прежнее значение.");
            string name = ReadOptionalText("Название", product.Name);
            double proteins = ReadOptionalDouble("Белки", product.Proteins);
            double fats = ReadOptionalDouble("Жиры", product.Fats);
            double carbs = ReadOptionalDouble("Углеводы", product.Carbs);
            double calories = ReadOptionalDouble("Калорийность", product.Calories);

            UpdateProductRequested?.Invoke(new ProductEventArgs(new ProductDto(product.Id, name, proteins, fats, carbs, calories)));
            Pause("Нажмите Enter для продолжения.");
        }

        private void DeleteProduct()
        {
            if (_products.Count == 0)
            {
                Pause("Список продуктов пуст.");
                return;
            }

            int id = ReadInt("Id продукта для удаления: ", 1, int.MaxValue);
            DeleteProductRequested?.Invoke(new DeleteProductEventArgs(id));
            Pause("Нажмите Enter для продолжения.");
        }

        private void RunEatenMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== СЪЕДЕННОЕ ===");
                PrintEaten();
                Console.WriteLine();
                Console.WriteLine("1. Добавить съеденное");
                Console.WriteLine("2. Удалить запись");
                Console.WriteLine("0. Назад");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": AddEaten(); break;
                    case "2": RemoveEaten(); break;
                    case "0": return;
                    default: Pause("Неверный пункт меню."); break;
                }
            }
        }

        private void AddEaten()
        {
            if (_products.Count == 0)
            {
                Pause("Сначала добавьте хотя бы один продукт.");
                return;
            }

            PrintProducts();
            int productId = ReadInt("Id продукта: ", 1, int.MaxValue);
            if (!_products.Any(p => p.Id == productId))
            {
                Pause("Продукт с таким Id не найден.");
                return;
            }

            double weight = ReadDouble("Вес съеденного (г): ", 0.01, 100000);
            AddEatenRequested?.Invoke(new AddEatenEventArgs(productId, weight));
            Pause("Нажмите Enter для продолжения.");
        }

        private void RemoveEaten()
        {
            if (_eaten.Count == 0)
            {
                Pause("Список съеденного пуст.");
                return;
            }

            int number = ReadInt("Номер записи для удаления: ", 1, _eaten.Count);
            RemoveEatenRequested?.Invoke(new RemoveEatenEventArgs(number - 1));
            Pause("Нажмите Enter для продолжения.");
        }

        private void ConfirmResetDay()
        {
            Console.Write("Удалить все записи о съеденном и начать новый день? (y/n): ");
            if ((Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant() == "y")
                ResetDayRequested?.Invoke();
            Pause("Нажмите Enter для продолжения.");
        }

        private void ShowStatisticsScreen()
        {
            OpenStatisticsRequested?.Invoke();
            Console.Clear();
            Console.WriteLine("=== СТАТИСТИКА ЗА ДЕНЬ ===");
            if (_statistics == null)
            {
                Console.WriteLine("Статистика пока недоступна.");
            }
            else
            {
                PrintNutrition("Съедено", _statistics.Consumed);
                PrintNutrition("Дневная норма", _statistics.DailyNorm);
                PrintNutrition("Осталось до нормы", _statistics.Remaining);
                if (_statistics.Groups.Count > 0)
                {
                    Console.WriteLine("\nСъедено по продуктам:");
                    foreach (var group in _statistics.Groups)
                        Console.WriteLine("[Id=" + group.ProductId + "] " + group.ProductName + ": " + group.TotalWeight.ToString("F1") + " г");
                }
            }
            Pause("Нажмите Enter для продолжения.");
        }

        private void PrintProducts()
        {
            Console.WriteLine("\nId   Название                 Б       Ж       У       Ккал");
            if (_products.Count == 0)
            {
                Console.WriteLine("Список продуктов пуст.");
                return;
            }

            foreach (var p in _products)
                Console.WriteLine(string.Format("{0,-4} {1,-24} {2,-7:F1} {3,-7:F1} {4,-7:F1} {5,-7:F1}", p.Id, p.Name, p.Proteins, p.Fats, p.Carbs, p.Calories));
        }

        private void PrintEaten()
        {
            if (_eaten.Count == 0)
            {
                Console.WriteLine("Список съеденного пуст.");
                return;
            }

            for (int i = 0; i < _eaten.Count; i++)
                Console.WriteLine((i + 1) + ". " + _eaten[i].ProductName + " — " + _eaten[i].WeightGrams.ToString("F1") + " г");
        }

        private static void PrintNutrition(string title, NutritionDto value)
        {
            Console.WriteLine("\n" + title + ":");
            Console.WriteLine("Калории: " + value.Calories.ToString("F1") + " ккал");
            Console.WriteLine("Белки:   " + value.Proteins.ToString("F1") + " г");
            Console.WriteLine("Жиры:    " + value.Fats.ToString("F1") + " г");
            Console.WriteLine("Углеводы:" + value.Carbs.ToString("F1") + " г");
        }

        private static string ReadText(string text)
        {
            while (true)
            {
                Console.Write(text);
                string value = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
                Console.WriteLine("Значение не должно быть пустым.");
            }
        }

        private static string ReadOptionalText(string text, string current)
        {
            Console.Write(text + " (Enter — оставить '" + current + "'): ");
            string value = Console.ReadLine();
            return string.IsNullOrWhiteSpace(value) ? current : value.Trim();
        }

        private static double ReadDouble(string text, double min, double max)
        {
            while (true)
            {
                Console.Write(text);
                double value;
                if (double.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                    return value;
                Console.WriteLine("Введите число в диапазоне от " + min + " до " + max + ".");
            }
        }

        private static double ReadOptionalDouble(string text, double current)
        {
            while (true)
            {
                Console.Write(text + " (Enter — оставить " + current.ToString("F1") + "): ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) return current;
                double value;
                if (double.TryParse(input, out value) && value >= 0)
                    return value;
                Console.WriteLine("Введите неотрицательное число или нажмите Enter.");
            }
        }

        private static int ReadInt(string text, int min, int max)
        {
            while (true)
            {
                Console.Write(text);
                int value;
                if (int.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                    return value;
                Console.WriteLine("Введите целое число в диапазоне от " + min + " до " + max + ".");
            }
        }

        private static void Pause(string message)
        {
            Console.WriteLine(message);
            Console.ReadLine();
        }
    }
}
