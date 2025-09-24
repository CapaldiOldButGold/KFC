using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Бизнес-логика работы с блюдами.
    /// Содержит операции и методы фильтрации по категории, стране и весу.
    /// </summary>
    public class Logic
    {
        private List<Dish> _dishes = new List<Dish>();
        private int _nextId = 1;

        public Dish CreateDish(string name, decimal price, int grams, DishCategory category, Country country)
        {
            var dish = new Dish
            {
                Id = _nextId++,
                Name = name,
                Price = price,
                Grams = grams,
                Category = category,
                country = country
            };

            _dishes.Add(dish);
            return dish;
        }

        public List<Dish> GetAllDishes()
        {
            return new List<Dish>(_dishes);
        }

        public Dish GetDishById(int id)
        {
            return _dishes.FirstOrDefault(d => d.Id == id);
        }

        public bool UpdateDish(int id, string name, decimal price, int grams, DishCategory category, Country country)
        {
            var dish = GetDishById(id);
            if (dish == null)
                return false;

            dish.Name = name;
            dish.Price = price;
            dish.Grams = grams;
            dish.Category = category;
            dish.country = country;

            return true;
        }

        public bool DeleteDish(int id)
        {
            var dish = GetDishById(id);
            if (dish == null)
                return false;

            _dishes.Remove(dish);
            return true;
        }

        public List<Dish> GetDishesByCategory(DishCategory category)
        {
            return _dishes.Where(d => d.Category == category).ToList();
        }

        public List<Dish> GetDishesByCountry(Country country)
        {
            return _dishes.Where(d => d.country == country).ToList();
        }

        /// <summary>
        /// Возвращает список блюд, вес которых меньше или равен указанному пределу.
        /// </summary>
        public List<Dish> GetDishesUnderGramLimit(int maxGrams)
        {
            if (maxGrams <= 0)
            {
                throw new ArgumentException("Лимит граммов должен быть положительным числом");
            }

            return _dishes
                .Where(d => d.Grams <= maxGrams)
                .OrderBy(d => d.Grams)
                .ToList();
        }

        /// <summary>
        /// Возвращает список блюд, вес которых находится в заданном диапазоне (от min до max).
        /// </summary>
        public List<Dish> GetDishesByWeightRange(int minGrams, int maxGrams)
        {
            if (minGrams < 0 || maxGrams <= 0 || minGrams > maxGrams)
            {
                throw new ArgumentException("Некорректный диапазон веса.");
            }

            return _dishes
                .Where(d => d.Grams >= minGrams && d.Grams <= maxGrams)
                .OrderBy(d => d.Grams)
                .ToList();
        }
    }
}
