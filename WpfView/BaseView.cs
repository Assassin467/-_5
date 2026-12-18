using System.Windows;

namespace WpfView
{
    /// <summary>Общий базовый класс всех WPF-окон приложения.</summary>
    public class BaseView : Window
    {
        public BaseView()
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }
    }
}
