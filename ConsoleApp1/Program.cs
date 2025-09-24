using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Console1
{
    /// <summary>
    /// Консольное приложение
    /// работа с блюдами: создание, вывод, фильтрация..........................
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            var logic = new Logic();
            // Добавляем тестовые данные
            InitializeMenu(logic);

            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== РЕСТОРАННОЕ МЕНЮ ===");
                Console.WriteLine("1. Показать все блюда");
                Console.WriteLine("2. Добавить новое блюдо");
                Console.WriteLine("3. Найти блюдо по ID");
                Console.WriteLine("4. Обновить блюдо");
                Console.WriteLine("5. Удалить блюдо");
                Console.WriteLine("6. Блюда по категории");
                Console.WriteLine("7. Блюда по стране");
                Console.WriteLine("8. Блюда до указанного веса");
                Console.WriteLine("9. Выход");
                Console.Write("Выберите действие: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowAllDishes(logic);
                        break;
                    case "2":
                        AddNewDish(logic);
                        break;
                    case "3":
                        FindDishById(logic);
                        break;
                    case "4":
                        UpdateDish(logic);
                        break;
                    case "5":
                        DeleteDish(logic);
                        break;
                    case "6":
                        ShowDishesByCategory(logic);
                        break;
                    case "7":
                        ShowDishesByCountry(logic);
                        break;
                    case "8":
                        ShowDishesByWeight(logic);
                        break;
                    case "9":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        WaitForKey();
                        break;
                }
            }
        }

        static void InitializeMenu(Logic logic)
        {
          //пример меню
            logic.CreateDish("Оливье", 250, 200, DishCategory.Salad, Country.Russian);
            logic.CreateDish("Цезарь", 350, 180, DishCategory.Salad, Country.Italian);
            logic.CreateDish("Стейк", 1200, 350, DishCategory.MainCourse, Country.Eastern);
            logic.CreateDish("Паста", 450, 300, DishCategory.MainCourse, Country.Italian);
            logic.CreateDish("Тирамису", 280, 150, DishCategory.Dessert, Country.Italian);
            logic.CreateDish("Борщ", 300, 350, DishCategory.MainCourse, Country.Russian);
        }

        static void ShowAllDishes(Logic logic)
        {
            Console.WriteLine("\n=== ВСЕ БЛЮДА ===");
            var dishes = logic.GetAllDishes();

            if (dishes.Count == 0)
            {
                Console.WriteLine("Блюд нет в меню!");
            }
            else
            {
                foreach (var dish in dishes)
                {
                    PrintDishInfo(dish);
                }
                Console.WriteLine($"\nВсего блюд: {dishes.Count}");
            }
            WaitForKey();
        }

        static void AddNewDish(Logic logic)
        {
            Console.WriteLine("\n=== ДОБАВЛЕНИЕ БЛЮДА ===");

            try
            {
                Console.Write("Название: ");
                string name = Console.ReadLine();

                Console.Write("Цена: ");
                decimal price = decimal.Parse(Console.ReadLine());

                Console.Write("Вес (граммы): ");
                int grams = int.Parse(Console.ReadLine());

                Console.WriteLine("Категории: 0-Breakfast, 1-Salad, 2-MainCourse, 3-Dessert, 4-Drink");
                Console.Write("Категория: ");
                DishCategory category = (DishCategory)int.Parse(Console.ReadLine());

                Console.WriteLine("Страны: 0-Russian, 1-Italian, 2-Eastern");
                Console.Write("Страна: ");
                Country country = (Country)int.Parse(Console.ReadLine());

                var dish = logic.CreateDish(name, price, grams, category, country);
                Console.WriteLine($"\nБлюдо добавлено! ID: {dish.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            WaitForKey();
        }

        static void FindDishById(Logic logic)
        {
            Console.Write("\nВведите ID блюда: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var dish = logic.GetDishById(id);
                if (dish != null)
                {
                    PrintDishInfo(dish);
                }
                else
                {
                    Console.WriteLine("Блюдо не найдено!");
                }
            }
            else
            {
                Console.WriteLine("Неверный ID!");
            }
            WaitForKey();
        }

        static void UpdateDish(Logic logic)
        {
            Console.Write("\nВведите ID блюда для изменения: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var dish = logic.GetDishById(id);
                if (dish == null)
                {
                    Console.WriteLine("Блюдо не найдено!");
                    WaitForKey();
                    return;
                }

                Console.WriteLine("Текущие данные:");
                PrintDishInfo(dish);

                try
                {
                    Console.Write("Новое название: ");
                    string name = Console.ReadLine();

                    Console.Write("Новая цена: ");
                    decimal price = decimal.Parse(Console.ReadLine());

                    Console.Write("Новый вес: ");
                    int grams = int.Parse(Console.ReadLine());

                    Console.WriteLine("Категории: 0-Breakfast, 1-Salad, 2-MainCourse, 3-Dessert, 4-Drink");
                    Console.Write("Новая категория: ");
                    DishCategory category = (DishCategory)int.Parse(Console.ReadLine());

                    Console.WriteLine("Страны: 0-Russian, 1-Italian, 2-Eastern");
                    Console.Write("Новая страна: ");
                    Country country = (Country)int.Parse(Console.ReadLine());

                    bool success = logic.UpdateDish(id, name, price, grams, category, country);
                    if (success)
                    {
                        Console.WriteLine("Блюдо обновлено!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Неверный ID!");
            }
            WaitForKey();
        }

        static void DeleteDish(Logic logic)
        {
            Console.WriteLine("\n=== УДАЛЕНИЕ БЛЮДА ===");

            var dishes = logic.GetAllDishes();
            if (dishes.Count == 0)
            {
                Console.WriteLine("Меню пустое, нечего удалять!");
                WaitForKey();
                return;
            }

            Console.WriteLine("\nТекущее меню:");
            foreach (var dish in dishes)
            {
                PrintDishInfo(dish);
            }

            Console.Write("\nВведите ID блюда для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                bool success = logic.DeleteDish(id);
                if (success)
                {
                    Console.WriteLine("Блюдо удалено!");
                }
                else
                {
                    Console.WriteLine("Блюдо с таким ID не найдено!");
                }
            }
            else
            {
                Console.WriteLine("Неверный ID!");
            }
            WaitForKey();
        }

        static void ShowDishesByCategory(Logic logic)
        {
            Console.WriteLine("Категории: 0-Breakfast, 1-Salad, 2-MainCourse, 3-Dessert, 4-Drink");
            Console.Write("Выберите категорию: ");

            if (Enum.TryParse(Console.ReadLine(), out DishCategory category))
            {
                var dishes = logic.GetDishesByCategory(category);
                Console.WriteLine($"\n=== БЛЮДА В КАТЕГОРИИ {category} ===");

                if (dishes.Count == 0)
                {
                    Console.WriteLine("Блюд не найдено!");
                }
                else
                {
                    foreach (var dish in dishes)
                    {
                        PrintDishInfo(dish);
                    }
                    Console.WriteLine($"\nНайдено: {dishes.Count} блюд");
                }
            }
            else
            {
                Console.WriteLine("Неверная категория!");
            }
            WaitForKey();
        }

        static void ShowDishesByCountry(Logic logic)
        {
            Console.WriteLine("Страны: 0-Russian, 1-Italian, 2-Eastern");
            Console.Write("Выберите страну: ");

            if (Enum.TryParse(Console.ReadLine(), out Country country))
            {
                var dishes = logic.GetDishesByCountry(country);
                Console.WriteLine($"\n=== БЛЮДА СТРАНЫ {country} ===");

                if (dishes.Count == 0)
                {
                    Console.WriteLine("Блюд не найдено!");
                }
                else
                {
                    foreach (var dish in dishes)
                    {
                        PrintDishInfo(dish);
                    }
                    Console.WriteLine($"\nНайдено: {dishes.Count} блюд");
                }
            }
            else
            {
                Console.WriteLine("Неверная страна!");
            }
            WaitForKey();
        }

        static void ShowDishesByWeight(Logic logic)
        {
            Console.Write("\nВведите максимальный вес (в граммах): ");
            if (int.TryParse(Console.ReadLine(), out int maxGrams))
            {
                try
                {
                    var dishes = logic.GetDishesUnderGramLimit(maxGrams);
                    Console.WriteLine($"\n=== БЛЮДА ДО {maxGrams} ГРАММ ===");

                    if (dishes.Count == 0)
                    {
                        Console.WriteLine("Блюд не найдено!");
                    }
                    else
                    {
                        foreach (var dish in dishes)
                        {
                            PrintDishInfo(dish);
                        }
                        Console.WriteLine($"\nНайдено: {dishes.Count} блюд");
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Неверный вес!");
            }
            WaitForKey();
        }
        
        static void PrintDishInfo(Dish dish)
        {
            Console.WriteLine($"ID: {dish.Id}");
            Console.WriteLine($"Название: {dish.Name}");
            Console.WriteLine($"Цена: {dish.Price} руб.");
            Console.WriteLine($"Вес: {dish.Grams} г");
            Console.WriteLine($"Категория: {dish.Category}");
            Console.WriteLine($"Страна: {dish.country}");
            Console.WriteLine("---");
        }

        static void WaitForKey()
        {
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}