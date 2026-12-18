using System;
using System.Windows.Forms;
using Shared;

namespace WinFormsView
{
    /// <summary>Создаёт конкретные WinForms-формы внутри слоя View и предоставляет их через интерфейсы Shared.</summary>
    public sealed class WinFormsViewFactory : IWinFormsViewFactory
    {
        /// <summary>Создаёт главную форму, подключает презентеры и запускает её.</summary>
        public void RunMainView(Action<IMainView> configure)
        {
            Starter.Initialize();

            using (var view = new MainForm())
            {
                if (configure != null)
                    configure(view);

                Starter.Run(view);
            }
        }

        /// <summary>Создаёт и показывает модальную форму профиля.</summary>
        public bool ShowProfileDialog(Action<IProfileView> configure)
        {
            Starter.Initialize();
            using (var view = new ProfileForm())
            {
                if (configure != null)
                    configure(view);
                return Starter.ShowDialog(view) == DialogResult.OK;
            }
        }

        /// <summary>Создаёт и показывает модальную форму статистики.</summary>
        public void ShowStatisticsDialog(Action<IStatisticsView> configure)
        {
            Starter.Initialize();
            using (var view = new StatsForm())
            {
                if (configure != null)
                    configure(view);
                Starter.ShowDialog(view);
            }
        }
    }
}
