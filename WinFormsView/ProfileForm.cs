using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccessLayer;
using Model;
using Shared;

namespace WinFormsView
{
    /// <summary>Пассивное представление для создания и изменения профиля пользователя.</summary>
    public partial class ProfileForm : Form, IProfileView
    {
        /// <summary>Возникает, когда пользователь подтверждает введённый профиль.</summary>
        public event Action<ProfileEventArgs> SaveProfileRequested;

        /// <summary>Создаёт форму профиля без зависимости от Model или Presenter.</summary>
        public ProfileForm()
        {
            InitializeComponent();
            PopulateComboBoxes();
        }

        /// <summary>Отображает данные текущего профиля в полях формы.</summary>
        /// <param name="profile">Профиль пользователя или null, если профиль отсутствует.</param>
        public void DisplayProfile(ProfileDto profile)
        {
            if (profile == null)
                return;

            txtWeight.Text = profile.WeightKg.ToString();
            txtHeight.Text = profile.HeightCm.ToString();
            txtAge.Text = profile.Age.ToString();
            rbMale.Checked = profile.IsMale;
            if (cmbActivity.Items.Count >= profile.ActivityLevel && profile.ActivityLevel >= 1)
                cmbActivity.SelectedIndex = profile.ActivityLevel - 1;
            int goalIndex = profile.Goal + 1;
            if (goalIndex >= 0 && goalIndex < cmbGoal.Items.Count)
                cmbGoal.SelectedIndex = goalIndex;
        }

        /// <summary>Показывает результат сохранения и закрывает форму при успехе.</summary>
        /// <param name="result">Результат операции сохранения.</param>
        /// <param name="updatedProfile">Сохранённый профиль при успехе.</param>
        public void DisplaySaveResult(OperationResultDto result, ProfileDto updatedProfile)
        {
            if (result == null || !result.IsSuccess)
            {
                ShowError(result == null ? "Не удалось сохранить профиль." : result.Error);
                return;
            }

            string message = "Профиль сохранён.\n\n";
            if (updatedProfile != null)
            {
                message += "Калории: " + updatedProfile.DailyCalorieNorm.ToString("F1") + " ккал\n";
                message += "Белки: " + updatedProfile.DailyProteinNorm.ToString("F1") + " г\n";
                message += "Жиры: " + updatedProfile.DailyFatNorm.ToString("F1") + " г\n";
                message += "Углеводы: " + updatedProfile.DailyCarbsNorm.ToString("F1") + " г";
            }

            MessageBox.Show(this, message, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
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

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            // Списки заполняются в конструкторе, чтобы Presenter мог сразу вызвать DisplayProfile.
        }

        private void PopulateComboBoxes()
        {
            cmbActivity.Items.Clear();
            cmbActivity.Items.Add("1 - Сидячий образ жизни");
            cmbActivity.Items.Add("2 - Лёгкая активность (1-3 тренировки)");
            cmbActivity.Items.Add("3 - Средняя активность (3-5 тренировок)");
            cmbActivity.Items.Add("4 - Высокая активность (6-7 тренировок)");
            cmbActivity.Items.Add("5 - Очень высокая (2 раза в день)");
            cmbActivity.SelectedIndex = 0;

            cmbGoal.Items.Clear();
            cmbGoal.Items.Add("Дефицит (-15%)");
            cmbGoal.Items.Add("Поддержание");
            cmbGoal.Items.Add("Профицит (+15%)");
            cmbGoal.SelectedIndex = 1;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            double weight, height;
            int age;

            if (!double.TryParse(txtWeight.Text, out weight) || weight <= 0 || weight > 500)
            {
                ShowError("Введите корректный вес (кг).");
                return;
            }
            if (!double.TryParse(txtHeight.Text, out height) || height <= 0 || height > 300)
            {
                ShowError("Введите корректный рост (см).");
                return;
            }
            if (!int.TryParse(txtAge.Text, out age) || age < 18 || age > 80)
            {
                ShowError("Возраст должен быть от 18 до 80 лет.");
                return;
            }

            bool isMale = rbMale.Checked;
            int activityLevel = cmbActivity.SelectedIndex + 1;
            int goal = cmbGoal.SelectedIndex - 1;

            SaveProfileRequested?.Invoke(new ProfileEventArgs(
                new ProfileDto(weight, height, age, isMale, activityLevel, goal)));
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}