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
    /// Главная форма.
    /// Позволяет управлять блюдами
    /// </summary>
    public partial class Form2 : Form
    {
        private Logic logic = new Logic();

        public Form2()
        {
            InitializeComponent();
            InitializeMenu();
            SetupDataGridView();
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

        /// <summary>
        /// Настройка таблицы DataGridView
        /// </summary>
        private void SetupDataGridView()
        {
            dataGridViewDishes.AutoGenerateColumns = false;
            dataGridViewDishes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDishes.MultiSelect = false;
            dataGridViewDishes.AllowUserToAddRows = false;
            dataGridViewDishes.ReadOnly = true;

            dataGridViewDishes.Columns.Clear();

            dataGridViewDishes.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50
            });
            dataGridViewDishes.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Название",
                DataPropertyName = "Name",
                Width = 150
            });
            dataGridViewDishes.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Цена",
                DataPropertyName = "Price",
                Width = 80
            });
            dataGridViewDishes.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Вес (г)",
                DataPropertyName = "Grams",
                Width = 80
            });
            dataGridViewDishes.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Категория",
                DataPropertyName = "Category",
                Width = 100
            });
            dataGridViewDishes.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Страна",
                DataPropertyName = "country",
                Width = 100
            });
        }

        /// <summary>
        /// Обновить список блюд в таблице
        /// </summary>
        private void UpdateDishesList()
        {
            dataGridViewDishes.DataSource = null;
            dataGridViewDishes.DataSource = logic.GetAllDishes();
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
            var form = new FormCategoryFilter();
            if (form.ShowDialog() == DialogResult.OK)
            {
                var dishes = logic.GetDishesByCategory(form.SelectedCategory);

                if (dishes.Count == 0)
                {
                    MessageBox.Show("Блюд в этой категории нет.");
                }

                dataGridViewDishes.DataSource = null;
                dataGridViewDishes.DataSource = dishes;
            }
        }

        private void btnByCountry_Click(object sender, EventArgs e)
        {
            var form = new FormCountryFilter();
            if (form.ShowDialog() == DialogResult.OK)
            {
                var dishes = logic.GetDishesByCountry(form.SelectedCountry);

                if (dishes.Count == 0)
                {
                    MessageBox.Show("Блюд из этой страны нет.");
                }

                dataGridViewDishes.DataSource = null;
                dataGridViewDishes.DataSource = dishes;
            }
        }

        private void btnByWeight_Click(object sender, EventArgs e)
        {
            var weightForm = new FormWeightFilter();
            if (weightForm.ShowDialog() == DialogResult.OK)
            {
                int minWeight = weightForm.MinWeight;
                int maxWeight = weightForm.MaxWeight;

                try
                {
                    var dishes = logic.GetDishesByWeightRange(minWeight, maxWeight);

                    if (dishes.Count == 0)
                    {
                        MessageBox.Show("Блюд не найдено.");
                    }

                    dataGridViewDishes.DataSource = null;
                    dataGridViewDishes.DataSource = dishes;
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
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
    }
}
