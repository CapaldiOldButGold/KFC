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
    public partial class Form2 : Form
    {
        private Logic logic = new Logic();
        public Form2()
        {
            InitializeComponent();
            InitializeMenu();
            UpdateDishesList();

        }


        private void InitializeMenu()
        {
            // тестовые данные
            logic.CreateDish("Оливье", 250, 200, DishCategory.Salad, Country.Russian);
            logic.CreateDish("Цезарь", 350, 180, DishCategory.Salad, Country.Italian);
            logic.CreateDish("Стейк", 1200, 350, DishCategory.MainCourse, Country.Eastern);
            logic.CreateDish("Паста", 450, 300, DishCategory.MainCourse, Country.Italian);
            logic.CreateDish("Тирамису", 280, 150, DishCategory.Dessert, Country.Italian);
            logic.CreateDish("Борщ", 300, 350, DishCategory.MainCourse, Country.Russian);
        }
        private void UpdateDishesList()
        {
            listBoxDishes.Items.Clear();
            var dishes = logic.GetAllDishes();
            foreach (var dish in dishes)
            {
                listBoxDishes.Items.Add($"{dish.Id}. {dish.Name} - {dish.Price} руб. - {dish.Grams}г - {dish.Category} - {dish.country}");
            }
        }


        private void listBoxDishes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtDishId_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtDishId.Text, out int id))
            {
                var dish = logic.GetDishById(id);
                if (dish != null)
                {
                    MessageBox.Show($"{dish.Name} - {dish.Price} руб. - {dish.Grams}г - {dish.Category} - {dish.country}");
                }
                else
                {
                    MessageBox.Show("Блюдо не найдено!");
                }
            }
            else
            {
                MessageBox.Show("Введите корректный ID!");
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            UpdateDishesList();
        }

        private void btnAddDish_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditDishForm(); 
            if (addForm.ShowDialog() == DialogResult.OK)
            {
               logic.CreateDish(addForm.DishName, addForm.Price, addForm.Grams, addForm.Category, addForm.Country);
               UpdateDishesList();
            }
        }

        private void btnFindById_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtDishId.Text, out int id))
            {
                var dish = logic.GetDishById(id);
                if (dish != null)
                {
                    MessageBox.Show($"{dish.Name} - {dish.Price} руб. - {dish.Grams}г - {dish.Category} - {dish.country}");
                }
                else
                {
                    MessageBox.Show("Блюдо не найдено!");
                }
            }
            else
            {
                MessageBox.Show("Введите корректный ID!");
            }
        }

        private void btnByCategory_Click(object sender, EventArgs e)
        {
            listBoxDishes.Items.Clear();
            foreach (var dish in logic.GetAllDishes())
            {
                if (dish.Category == DishCategory.MainCourse)
                    listBoxDishes.Items.Add($"{dish.Id}. {dish.Name} - {dish.Price} руб. - {dish.Grams}г - {dish.Category} - {dish.country}");
            }
        }

        private void btnByCountry_Click(object sender, EventArgs e)
        {
            listBoxDishes.Items.Clear();
            foreach (var dish in logic.GetAllDishes())
            {
                if (dish.country == Country.Russian)
                    listBoxDishes.Items.Add($"{dish.Id}. {dish.Name} - {dish.Price} руб. - {dish.Grams}г - {dish.Category} - {dish.country}");
            }
        }

        private void btnByWeight_Click(object sender, EventArgs e)
        {
            var weightForm = new FormWeightFilter();
            if (weightForm.ShowDialog() == DialogResult.OK)
            {
                int maxWeight = weightForm.MaxWeight;
                listBoxDishes.Items.Clear();

                foreach (var dish in logic.GetAllDishes())
                {
                    if (dish.Grams <= maxWeight)
                        listBoxDishes.Items.Add($"{dish.Id}. {dish.Name} - {dish.Price} руб. - {dish.Grams}г - {dish.Category} - {dish.country}");
                }
            }
        }

        private void btnUpdateDish_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtDishId.Text, out int id))
            {
                var dish = logic.GetDishById(id);
                if (dish != null)
                {
                    
                    var editForm = new AddEditDishForm(dish);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        
                        logic.UpdateDish(
                            id,
                            editForm.DishName,
                            editForm.Price,
                            editForm.Grams,
                            editForm.Category,
                            editForm.Country
                        );

                        UpdateDishesList();
                        MessageBox.Show("Блюдо обновлено.");
                    }
                }
                else
                {
                    MessageBox.Show("Блюдо не найдено!");
                }
            }
            else
            {
                MessageBox.Show("Введите корректный ID!");
            }
        }

        private void btnDeleteDish_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtDishId.Text, out int id))
            {
                logic.DeleteDish(id);
                UpdateDishesList();
                MessageBox.Show("Блюдо удалено.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
