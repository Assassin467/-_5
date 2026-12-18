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
    /// <summary>
    /// Главное WinForms-представление. Реализует два специализированных контракта:
    /// работу с продуктами и работу со съеденным.
    /// </summary>
    public partial class MainForm : Form, IMainView
    {
        /// <summary>Возникает при запросе пользователя на добавление продукта.</summary>
        public event Action<ProductEventArgs> AddProductRequested;
        /// <summary>Возникает при запросе пользователя на изменение продукта.</summary>
        public event Action<ProductEventArgs> UpdateProductRequested;
        /// <summary>Возникает при запросе пользователя на удаление продукта.</summary>
        public event Action<DeleteProductEventArgs> DeleteProductRequested;
        /// <summary>Возникает при запросе пользователя на добавление съеденного.</summary>
        public event Action<AddEatenEventArgs> AddEatenRequested;
        /// <summary>Возникает при запросе пользователя на удаление съеденного.</summary>
        public event Action<RemoveEatenEventArgs> RemoveEatenRequested;
        /// <summary>Возникает при запросе пользователя на начало нового дня.</summary>
        public event Action ResetDayRequested;
        /// <summary>Возникает при открытии формы профиля.</summary>
        public event Action OpenProfileRequested;
        /// <summary>Возникает при открытии формы статистики.</summary>
        public event Action OpenStatisticsRequested;

        /// <summary>Создаёт главное окно без зависимости от Model и Presenter.</summary>
        public MainForm()
        {
            InitializeComponent();
        }

        /// <summary>Отображает список продуктов в таблице главного окна.</summary>
        /// <param name="products">Список DTO продуктов.</param>
        public void DisplayProducts(List<ProductDto> products)
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = products;
        }

        /// <summary>Отображает список съеденных продуктов в таблице главного окна.</summary>
        /// <param name="eaten">Список DTO записей о съеденном.</param>
        public void DisplayEaten(List<EatenEntryDto> eaten)
        {
            dgvEaten.DataSource = null;
            dgvEaten.DataSource = eaten;
        }

        /// <summary>Показывает информационное сообщение в диалоговом окне.</summary>
        /// <param name="message">Текст сообщения.</param>
        public void ShowMessage(string message)
        {
            MessageBox.Show(this, message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Показывает сообщение об ошибке в диалоговом окне.</summary>
        /// <param name="error">Текст ошибки.</param>
        public void ShowError(string error)
        {
            MessageBox.Show(this, error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Первичное заполнение таблиц выполняют ProductPresenter и EatenPresenter.
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var form = new ProductEditForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                var dto = new ProductDto(0, form.ProductName, form.Proteins,
                    form.Fats, form.Carbs, form.Calories);
                AddProductRequested?.Invoke(new ProductEventArgs(dto));
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                ShowMessage("Выберите продукт.");
                return;
            }

            var product = dgvProducts.SelectedRows[0].DataBoundItem as ProductDto;
            if (product == null)
            {
                ShowError("Не удалось получить выбранный продукт.");
                return;
            }

            using (var form = new ProductEditForm(product))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                var updated = new ProductDto(product.Id, form.ProductName,
                    form.Proteins, form.Fats, form.Carbs, form.Calories);
                UpdateProductRequested?.Invoke(new ProductEventArgs(updated));
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                ShowMessage("Выберите продукт.");
                return;
            }

            var product = dgvProducts.SelectedRows[0].DataBoundItem as ProductDto;
            if (product == null)
            {
                ShowError("Не удалось получить выбранный продукт.");
                return;
            }

            if (MessageBox.Show(this, "Удалить «" + product.Name + "»?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            DeleteProductRequested?.Invoke(new DeleteProductEventArgs(product.Id));
        }

        private void btnAddEaten_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                ShowMessage("Выберите продукт в верхней таблице.");
                return;
            }

            var product = dgvProducts.SelectedRows[0].DataBoundItem as ProductDto;
            if (product == null)
            {
                ShowError("Не удалось получить выбранный продукт.");
                return;
            }

            using (var form = new EatenEditForm(product))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                AddEatenRequested?.Invoke(new AddEatenEventArgs(product.Id, form.WeightGrams));
            }
        }

        private void btnRemoveEaten_Click(object sender, EventArgs e)
        {
            if (dgvEaten.SelectedRows.Count == 0)
            {
                ShowMessage("Выберите запись о съеденном.");
                return;
            }

            RemoveEatenRequested?.Invoke(
                new RemoveEatenEventArgs(dgvEaten.SelectedRows[0].Index));
        }

        private void btnNewDay_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Удалить все записи о съеденном и начать новый день?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ResetDayRequested?.Invoke();
            }
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            OpenStatisticsRequested?.Invoke();
        }

        private void btn_ResetProfile_Click(object sender, EventArgs e)
        {
            OpenProfileRequested?.Invoke();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
