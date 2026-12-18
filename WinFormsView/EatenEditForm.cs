using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Model;
using Shared;

namespace WinFormsView
{
    /// <summary>Диалог ввода веса съеденного продукта.</summary>
    public partial class EatenEditForm : Form
    {
        /// <summary>Получает подтверждённый вес продукта в граммах.</summary>
        public double WeightGrams { get; private set; }

        /// <summary>Создаёт форму ввода веса для указанного продукта.</summary>
        /// <param name="product">DTO продукта, который пользователь собирается съесть.</param>
        public EatenEditForm(ProductDto product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            InitializeComponent();
            Text = "Добавить съеденное";
            lblProductName.Text = product.Name;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            double weight;
            if (!double.TryParse(txtWeight.Text, out weight) || weight <= 0)
            {
                MessageBox.Show(this, "Вес должен быть положительным числом.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            WeightGrams = weight;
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
