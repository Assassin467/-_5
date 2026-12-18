using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsView
{
    /// <summary>Запускает WinForms-представление из точки сборки Presenter.</summary>
    public static class Starter
    {
        private static bool _initialized;
        /// <summary>Подготавливает WinForms-инфраструктуру к показу окон.</summary>
        public static void Initialize()
        {
            if (_initialized) return;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            _initialized = true;
        }

        /// <summary>Запускает главное окно приложения.</summary>
        /// <param name="mainForm">Главная форма приложения.</param>
        public static void Run(MainForm mainForm)
        {
            Initialize();
            Application.Run(mainForm);
        }

        /// <summary>Показывает вспомогательную форму в модальном режиме.</summary>
        /// <param name="form">Форма, которую требуется показать.</param>
        /// <returns>Результат закрытия модального окна.</returns>
        public static DialogResult ShowDialog(Form form)
        {
            return form.ShowDialog();
        }
    }
}
