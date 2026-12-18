using System;
using System.Text;
using DataAccessLayer;
using Model;
using Ninject;
using ConsoleUi;
using WinFormsView;
using WpfView;
using Presenter.ViewModels;

namespace Presenter
{
    /// <summary>Единственная точка входа приложения и место сборки зависимостей.</summary>
    internal static class Program
    {
        private const string ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User-PC\OneDrive\Desktop\Лаба_1(2)\DataAccessLayer\CaloriesDatabase.mdf;Integrated Security=True";

        /// <summary>Запускает приложение и выбирает одно из доступных представлений.</summary>
        /// <param name="args">Аргументы командной строки; в текущей реализации не используются.</param>
        [STAThread]
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("ПОДКЛЮЧЕНИЕ К БАЗЕ ДАННЫХ");
            Console.WriteLine("1. Entity Framework");
            Console.WriteLine("2. Dapper");
            Console.Write("Выберите способ (1/2): ");
            bool useEf = Console.ReadLine() != "2";

            IKernel kernel = new StandardKernel(new AppConfigModule(useEf, ConnectionString));
            IModel model = kernel.Get<IModel>();
            bool profileExists = model.LoadProfileIfExists();

            Console.WriteLine();
            Console.WriteLine("Выберите представление:");
            Console.WriteLine("1. Консольное (MVP)");
            Console.WriteLine("2. Windows Forms (MVP)");
            Console.WriteLine("3. WPF (MVVM)");
            Console.Write("Выбор: ");
            string choice = Console.ReadLine();

            if (choice == "2")
            {
                var application = new WinFormsApplication(model, new WinFormsViewFactory());
                application.Run(profileExists);
            }
            else if (choice == "3")
            {
                var viewModelManager = new ViewModelManager(model);
                new WpfViewStarter().Run(viewModelManager);
            }
            else
            {
                RunConsoleView(model, profileExists);
            }

            kernel.Dispose();
        }

        private static void RunConsoleView(IModel model, bool profileExists)
        {
            var view = new ConsoleView();
            using (var productPresenter = new ProductPresenter(view, model))
            using (var eatenPresenter = new EatenPresenter(view, model))
            using (var profilePresenter = new ProfilePresenter(view, model))
            using (var statisticsPresenter = new StatisticsPresenter(view, model))
            {
                view.OpenProfileRequested += () => view.RunProfileEditor();

                if (!profileExists && !view.RunProfileEditor())
                    return;

                view.Run();
            }
        }
    }
}
