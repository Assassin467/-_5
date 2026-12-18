using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Model;
using Shared;

namespace WinFormsView
{
    /// <summary>Пассивное представление статистики питания.</summary>
    public partial class StatsForm : Form, IStatisticsView
    {
        /// <summary>Создаёт окно статистики без прямой зависимости от Model.</summary>
        public StatsForm()
        {
            InitializeComponent();
        }

        /// <summary>Отображает показатели питания, полученные от StatisticsPresenter.</summary>
        /// <param name="statistics">DTO статистики за текущий день.</param>
        public void DisplayStatistics(StatisticsDto statistics)
        {
            if (statistics == null)
            {
                rtbStats.Text = "Статистика недоступна.";
                return;
            }

            var sb = new StringBuilder();
            AppendNutrition(sb, "Съедено", statistics.Consumed);
            AppendNutrition(sb, "Дневная норма", statistics.DailyNorm);
            AppendNutrition(sb, "Осталось до нормы", statistics.Remaining);

            if (statistics.Groups != null && statistics.Groups.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Съедено по продуктам:");
                foreach (var group in statistics.Groups)
                    sb.AppendLine("  [Id=" + group.ProductId + "] " + group.ProductName +
                                  ": " + group.TotalWeight.ToString("F1") + " г");
            }

            rtbStats.Text = sb.ToString();
        }

        /// <summary>Показывает информационное сообщение.</summary>
        /// <param name="message">Текст сообщения.</param>
        public void ShowMessage(string message)
        {
            MessageBox.Show(this, message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Показывает сообщение об ошибке.</summary>
        /// <param name="error">Текст ошибки.</param>
        public void ShowError(string error)
        {
            MessageBox.Show(this, error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void AppendNutrition(StringBuilder sb, string title, NutritionDto value)
        {
            sb.AppendLine(title + ":");
            sb.AppendLine("  Калории: " + value.Calories.ToString("F1") + " ккал");
            sb.AppendLine("  Белки:   " + value.Proteins.ToString("F1") + " г");
            sb.AppendLine("  Жиры:    " + value.Fats.ToString("F1") + " г");
            sb.AppendLine("  Углеводы:" + value.Carbs.ToString("F1") + " г");
            sb.AppendLine();
        }

        private void StatsForm_Load(object sender, EventArgs e)
        {
            // Данные передаются через IStatisticsView.DisplayStatistics.
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
