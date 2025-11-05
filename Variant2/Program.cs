using System;

class Program
{       const int sto = 100;
    static void Main()
    {
        Console.WriteLine("=== Калькулятор стоимости поездки ===");
        
        bool exitProgram = false;

        while (!exitProgram)
        {
            ShowMainMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CalculateTrip();
                    break;
                case "2":
                    exitProgram = true;
                    Console.WriteLine("Все!");
                    break;
                default:
                    Console.WriteLine("Неверный вовод!");
                    break;
            }
        }
    }

    static void ShowMainMenu()
    {
        Console.WriteLine("\n1. Рассчитать поездку");
        Console.WriteLine("2. Выйти");
        Console.Write("Выберите действие: ");
    }

    static void CalculateTrip()
    {
        bool repeatCalculation = true;

        while (repeatCalculation)
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=== Расчет поездки ===\n");

                Console.WriteLine("Введите расстояние (км): ");
                double distance = GetNumber();

                Console.WriteLine("Введите расход топлива (л/100км): ");
                double consumption = GetNumber();

                Console.WriteLine("Введите цену топлива (руб/л): ");
                double price = GetNumber();

                string vehicleType = SelectVehicle();

                string season = SelectSeason();

                // Расчет
                double finalConsumption = CalculateFinalConsumption(consumption, vehicleType, season);
                double totalFuel = CalculateTotalFuel(distance, finalConsumption);
                double fuelCost = CalculateFuelCost(totalFuel, price);
                double totalCost = CalculateTotalCost(fuelCost, season);

                // Вывод результатов
                ShowResults(totalFuel, fuelCost, season, totalCost);

                // Повтор расчета
                repeatCalculation = exitСalculation();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Расчет завершен.");
            }
        }
    }

    static double GetNumber()
    {
        while (true)
        {
            if (double.TryParse(Console.ReadLine(), out double number) && number > 0)
            {
                return number;
            }
            Console.WriteLine("Ошибка! Введите положительное число.");
        }
    }

    static string SelectVehicle()
    {
        Console.WriteLine("\nВыберите транспорт:");
        Console.WriteLine("1. Легковой");
        Console.WriteLine("2. Грузовик");
        Console.WriteLine("3. Мотоцикл");

        while (true)
        {
            Console.Write("Выбор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": return "Легковой";
                case "2": return "Грузовик";
                case "3": return "Мотоцикл";
                default: Console.WriteLine("Неверный выбор! Введите 1, 2 или 3"); break;
            }
        }
    }

    static string SelectSeason()
    {
        Console.WriteLine("\nВыберите сезон:");
        Console.WriteLine("1. Лето");
        Console.WriteLine("2. Зима");

        while (true)
        {
            Console.Write("Выбор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": return "Лето";
                case "2": return "Зима";
                default: Console.WriteLine("Неверный выбор! Введите 1 или 2"); break;
            }
        }
    }

    static double CalculateFinalConsumption(double baseConsumption, string vehicle, string season)
    {
        double consumption = baseConsumption;

        // Корректировка по типу транспорта
        if (vehicle == "Грузовик")
            consumption *= 1.20;  // +20%
        else if (vehicle == "Мотоцикл")
            consumption *= 0.85;  // -15%
                                  // Легковой - без изменений

        // Корректировка по сезону
        if (season == "Зима")
            consumption *= 1.10;  // +10%
                                  // Лето - без изменений

        return consumption;
    }

    static double CalculateTotalFuel(double distance, double consumption)
    {
        return (distance * consumption) / sto;
    }

    static double CalculateFuelCost(double totalFuel, double price)
    {
        return totalFuel * price;
    }

    static double CalculateTotalCost(double fuelCost, string season)
    {
        if (season == "Зима")
            return fuelCost * 1.10;  // +10% к стоимости зимой
        else
            return fuelCost;
    }

    static void ShowResults(double totalFuel, double fuelCost, string season, double totalCost)
    {
        Console.WriteLine("\n=== Результаты расчета ===");
        Console.WriteLine($"Расход топлива: {totalFuel:F1} л");
        Console.WriteLine($"Стоимость топлива: {fuelCost:F1} руб");

        if (season == "Зима")
            Console.WriteLine("Сезонный коэффициент: +10%");
        else
            Console.WriteLine("Сезонный коэффициент: нет");

        Console.WriteLine($"Итоговая стоимость: {totalCost:F2} руб");
    }

    static bool exitСalculation()
    {
        Console.Write("\nХотите сделать еще один расчет? (да/нет): ");
        string answer = Console.ReadLine().ToLower();

        return answer == "да" || answer == "д" || answer == "yes" || answer == "y";
    }
}