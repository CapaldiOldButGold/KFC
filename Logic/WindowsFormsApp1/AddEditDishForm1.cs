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
    /// Форма для добавления и редакта блюда.
    /// Используется для создания блюда или изменения сущ
    /// </summary>
    public partial class AddEditDishForm : Form
    {
        public string DishName { get; private set; }
        public int Price { get; private set; }
        public int Grams { get; private set; }
        public DishCategory Category { get; private set; }
        public Country Country { get; private set; }
        public AddEditDishForm()
        {
            InitializeComponent();
           
        }

        public AddEditDishForm(Dish dish) : this()   // вызов конструктора
        {
            txtName.Text = dish.Name;
            txtPrice.Text = dish.Price.ToString();
            txtGrams.Text = dish.Grams.ToString();
            txtCategory.Text = dish.Category.ToString();
            txtCountry.Text = dish.country.ToString();
        }



        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                !int.TryParse(txtPrice.Text, out int price) ||
                !int.TryParse(txtGrams.Text, out int grams) ||
                !Enum.TryParse(txtCategory.Text, out DishCategory category) ||
                !Enum.TryParse(txtCountry.Text, out Country country))
            {
                MessageBox.Show("Заполните все поля корректно!\n" +
                    "Категория: Salad, MainCourse, Dessert\n" +
                    "Страна: Russian, Italian, Eastern");
                return;
            }

            DishName = txtName.Text;
            Price = price;
            Grams = grams;
            Category = category;
            Country = country;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGrams_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCategory_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCountry_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

}
