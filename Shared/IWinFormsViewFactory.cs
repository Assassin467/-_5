using System;

namespace Shared
{
    /// <summary>Фабрика на стороне WinFormsView, которая создаёт и запускает конкретные формы.</summary>
    public interface IWinFormsViewFactory
    {
        /// <summary>Создаёт главную форму, настраивает её и запускает цикл обработки сообщений.</summary>
        /// <param name="configure">Действие для подключения презентеров к абстракции главного представления.</param>
        void RunMainView(Action<IMainView> configure);
        /// <summary>Создаёт модальную форму профиля и настраивает её.</summary>
        /// <param name="configure">Действие для подключения презентера профиля.</param>
        /// <returns>true, если форма была закрыта с подтверждением.</returns>
        bool ShowProfileDialog(Action<IProfileView> configure);
        /// <summary>Создаёт модальную форму статистики и настраивает её.</summary>
        /// <param name="configure">Действие для подключения презентера статистики.</param>
        void ShowStatisticsDialog(Action<IStatisticsView> configure);
    }
}
