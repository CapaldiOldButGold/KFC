using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Модель блюда. вся информация о блюде: название, цена, вес, категория и страна.
    /// </summary>
    
    public class Dish
    {
       
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Grams { get; set; }
        public DishCategory Category { get; set; }
        public Country country { get; set; }

    }

    /// <summary>
    /// Категории блюд 
    /// </summary>
    
    public enum DishCategory
    {
        Breakfast,
        Salad,
        MainCourse,
        Dessert,
        Drink
    }

    /// <summary>
    /// Страны блюд
    /// </summary>
    public enum Country
    {
        Russian,
        Italian,
        Eastern
    }
}

