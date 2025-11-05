using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{       const int sto = 100;
    static void Main()
    {
        
        
        bool exitProgram = false;

        while (!exitProgram)
        {
            Console.Clear();
            Console.WriteLine("=== Калькулятор стоимости поездки ===");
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

                string transportType = SelectTransport();

                string season = SelectSeason();

               
                double finalConsumption = CalculateFinalPrise(consumption, transportType, season);

                double totalFuel = CalculateTotalFuel(distance, finalConsumption);

                double fuelCost = CalculateFuelCost(totalFuel, price);

                double totalCost = CalculateTotalCost(fuelCost, season);

               
                ShowResults(totalFuel, fuelCost, season, totalCost);

                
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

    static string SelectTransport()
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
                case "1": 
                    return "Легковой";
                case "2": 
                    return "Грузовик";
                case "3": 
                    return "Мотоцикл";
                default: 
                    Console.WriteLine("Неверный выбор! Введите 1, 2 или 3"); 
                    break;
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
                case "1": 
                    return "Лето";
                case "2": 
                    return "Зима";
                default: 
                    Console.WriteLine("Неверный выбор! Введите 1 или 2"); 
                    break;
            }
        }
    }

    static double CalculateFinalPrise(double baseConsumption, string transport, string season)
    {
        double consumption = baseConsumption;

        if (transport == "Грузовик")
        {
            consumption *= 1.20;
        }

        else if (transport == "Мотоцикл")
        {
            consumption *= 0.85;
        }

        
        if (season == "Зима")
        { 
            consumption *= 1.10;
        }
        return consumption;
    }

    static double CalculateTotalFuel(double distance, double consumption)
    {
        return (distance * consumption) / sto;
    }

    static double CalculateFuelCost(double totalFuel, double price)
    {
        return totalFuel *price;
    }

    static double CalculateTotalCost(double fuelCost, string season)
    {
        if (season == "Зима")
        {
            return fuelCost * 1.10;
        }
        else
        {
            return fuelCost;
        }
            
    }

    static void ShowResults(double totalFuel, double fuelCost, string season, double totalCost)
    {
        Console.WriteLine("\n=== Результаты расчета ===");
        Console.WriteLine($"Расход топлива: {totalFuel:F2} л");
        Console.WriteLine($"Стоимость топлива: {fuelCost:F2} руб");

        if (season == "Зима")
        {
            Console.WriteLine("Сезонный коэффициент: +10%");
        }

        else
        {
            Console.WriteLine("Сезонный коэффициент: нет");
        }
        Console.WriteLine($"Итоговая стоимость: {totalCost:F2} руб");
    }

    static bool exitСalculation()
    {
        

        while (true)
        {
            Console.Write("\nХотите сделать еще один расчет? (y/n): ");
        string answer = Console.ReadLine().ToLower();
            switch (answer)
            {
                case "y":
                    return true;
                case "n":
                     return false;
                default:
                    Console.WriteLine("Выберите (y/n)");
                    break;
            } 
            
        }
    }
}
       
        //return answer == "да" || answer == "д" || answer == "yes" || answer == "y";
//if (yn == 'д' || yn == 'н')
            //{
            //    if (yn == 'д')
            //    {
            //        menu = false;
            //        vixod = false;
            //        Console.WriteLine("нажмите что-то чтобы закрыть");
            //    }
            //    else
            //    {
            //        vixod = true;
            //        BackToMenuTxt();
            //    }
            //}
            //else
            //{
            //    ConsoleWriteLineColor(false, "Введите д или н");
            //}