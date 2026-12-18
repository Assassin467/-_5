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
    /// <summary>Диалог ввода данных продукта. Не обращается к Model или Presenter.</summary>
    public partial class ProductEditForm : Form
    {
        /// <summary>Получает введённое название продукта.</summary>
        public new string ProductName { get; private set; }
        /// <summary>Получает введённое количество белков на 100 граммов.</summary>
        public double Proteins { get; private set; }
        /// <summary>Получает введённое количество жиров на 100 граммов.</summary>
        public double Fats { get; private set; }
        /// <summary>Получает введённое количество углеводов на 100 граммов.</summary>
        public double Carbs { get; private set; }
        /// <summary>Получает введённую калорийность на 100 граммов.</summary>
        public double Calories { get; private set; }

        /// <summary>Создаёт пустую форму добавления продукта.</summary>
        public ProductEditForm()
        {
            InitializeComponent();
            Text = "Добавить продукт";
        }

        /// <summary>Создаёт форму редактирования с заполненными данными продукта.</summary>
        /// <param name="product">DTO продукта, значения которого требуется изменить.</param>
        public ProductEditForm(ProductDto product) : this()
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            Text = "Редактировать продукт";
            txtName.Text = product.Name;
            txtProteins.Text = product.Proteins.ToString();
            txtFats.Text = product.Fats.ToString();
            txtCarbs.Text = product.Carbs.ToString();
            txtCalories.Text = product.Calories.ToString();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var errors = new List<string>();
            string name = txtName.Text.Trim();
            double p, f, c, cal = 0;

            if (string.IsNullOrWhiteSpace(name))
                errors.Add("Название не может быть пустым.");
            if (!double.TryParse(txtProteins.Text, out p) || p < 0 || p > 100)
                errors.Add("Белки должны быть числом от 0 до 100.");
            if (!double.TryParse(txtFats.Text, out f) || f < 0 || f > 100)
                errors.Add("Жиры должны быть числом от 0 до 100.");
            if (!double.TryParse(txtCarbs.Text, out c) || c < 0 || c > 100)
                errors.Add("Углеводы должны быть числом от 0 до 100.");

            if (errors.Count == 0 && p + f + c > 100)
                errors.Add("Сумма БЖУ не может превышать 100 г на 100 г продукта.");

            if (!string.IsNullOrWhiteSpace(txtCalories.Text) &&
                (!double.TryParse(txtCalories.Text, out cal) || cal < 0))
                errors.Add("Калорийность должна быть неотрицательным числом.");

            if (errors.Count > 0)
            {
                MessageBox.Show(this, string.Join("\n", errors), "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProductName = name;
            Proteins = p;
            Fats = f;
            Carbs = c;
            Calories = cal;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
