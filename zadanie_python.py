class FoodItem:
    def __init__(self, name, calories):
        self.name = name
        self.calories = calories


class Meal:
    def __init__(self, name):
        self.name = name
        self.items = []

    def add_food(self, item):
        self.items.append(item)

    def get_calories(self):
        total = 0
        for item in self.items:
            total += item.calories
        return total


class DailyIntake:
    def __init__(self):
        self.meals = []

    def add_meal(self, meal):
        self.meals.append(meal)

    def get_total_calories(self):
        total = 0
        for meal in self.meals:
            total += meal.get_calories()
        return total


def main():
    # 1. Tworzenie produktów (obiekty FoodItem)
    oats = FoodItem("Płatki owsiane", 300)
    banana = FoodItem("Banan", 105)
    chicken = FoodItem("Kurczak z ryżem", 650)

    # 2. Tworzenie posiłków i dodawanie produktów (obiekty Meal)
    breakfast = Meal("Śniadanie")
    breakfast.add_food(oats)
    breakfast.add_food(banana)

    lunch = Meal("Obiad")
    lunch.add_food(chicken)

    # 3. Dzienny bilans i liczenie kalorii (obiekt DailyIntake)
    today = DailyIntake()
    today.add_meal(breakfast)
    today.add_meal(lunch)

    print(f"Śniadanie: {breakfast.get_calories()} kcal")
    print(f"Obiad: {lunch.get_calories()} kcal")
    print(f"Całkowite spożycie: {today.get_total_calories()} kcal")


if __name__ == "__main__":
    main()
