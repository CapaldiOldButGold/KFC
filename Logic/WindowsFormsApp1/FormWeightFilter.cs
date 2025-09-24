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

namespace WindowsFormsApp1
{
    /// <summary>
    /// Форма фильтрации блюд по весу.
    /// Пользователь вводит минимальный и максимальный вес.
    /// </summary>
    public partial class FormWeightFilter : Form
    {
        public int MinWeight { get; private set; }
        public int MaxWeight { get; private set; }

        
        public FormWeightFilter()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMinWeight.Text, out int min))
            {
                MessageBox.Show("Введите корректное минимальное значение веса!");
                return;
            }

            if (!int.TryParse(txtMaxWeight.Text, out int max))
            {
                MessageBox.Show("Введите корректное максимальное значение веса!");
                return;
            }

            if (min > max)
            {
                MessageBox.Show("Минимальный вес не может быть больше максимального!");
                return;
            }

            MinWeight = min;
            MaxWeight = max;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtMinWeight_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
