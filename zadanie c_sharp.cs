using System;
using System.Collections.Generic;

class FoodItem
{
    public string Name;
    public int Calories;

    public FoodItem(string name, int calories)
    {
        Name = name;
        Calories = calories;
    }
}

class Meal
{
    public string Name;
    public List<FoodItem> Items = new List<FoodItem>();

    public Meal(string name)
    {
        Name = name;
    }

    public void AddFood(FoodItem item)
    {
        Items.Add(item);
    }

    public int GetCalories()
    {
        int sum = 0;
        foreach (var item in Items)
        {
            sum += item.Calories;
        }
        return sum;
    }
}

class DailyIntake
{
    public List<Meal> Meals = new List<Meal>();

    public void AddMeal(Meal meal)
    {
        Meals.Add(meal);
    }

    public int GetTotalCalories()
    {
        int sum = 0;
        foreach (var meal in Meals)
        {
            sum += meal.GetCalories();
        }
        return sum;
    }
}

class Program
{
    static void Main()
    {
        // 1. Tworzenie produktów (obiekty FoodItem)
        FoodItem oats = new FoodItem("Płatki owsiane", 300);
        FoodItem banana = new FoodItem("Banan", 105);
        FoodItem chicken = new FoodItem("Kurczak z ryżem", 650);

        // 2. Tworzenie posiłków i dodawanie produktów (obiekty Meal)
        Meal breakfast = new Meal("Śniadanie");
        breakfast.AddFood(oats);
        breakfast.AddFood(banana);

        Meal lunch = new Meal("Obiad");
        lunch.AddFood(chicken);

        // 3. Dzienny bilans i liczenie kalorii (obiekt DailyIntake)
        DailyIntake today = new DailyIntake();
        today.AddMeal(breakfast);
        today.AddMeal(lunch);

        Console.WriteLine($"Śniadanie: {breakfast.GetCalories()} kcal");
        Console.WriteLine($"Obiad: {lunch.GetCalories()} kcal");
        Console.WriteLine($"Całkowite spożycie: {today.GetTotalCalories()} kcal");
    }
}