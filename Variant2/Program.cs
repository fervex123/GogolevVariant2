using System;

class Program
{       const int sto = 100;
    const int maxTrips = 10;

    
    static double[] distances = new double[maxTrips];
    static string[] transportTypes = new string[maxTrips];
    static string[] seasons = new string[maxTrips];
    static double[] totalCosts = new double[maxTrips];
    static int tripCount = 0;
    static int nextIndex = 0;
    static void Main()
    {
        
        
        bool exitProgram = false;

        while (!exitProgram)
        {
            Console.Clear();
            Console.WriteLine("=== Калькулятор стоимости поездки ===");
            ShowMainMenu();
            

            switch (Console.ReadLine().Trim())
            {
                case "1":
                    CalculateTrip();
                    break;
                case "2":
                    ShowTripHistory();
                    break;
                case "3":
                    ShowExpenseAnalysis();
                    break;
                case "4":
                    SearchByTransportType();
                    break;
                case "5":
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
        Console.WriteLine("2. История поездок");
        Console.WriteLine("3. Анализ расходов");
        Console.WriteLine("4. Поиск по типу транспорта");
        Console.WriteLine("5. Выйти");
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


                double distance = GetNumber("Введите расстояние (км): ");
                double consumption = GetNumber("Введите расход топлива (л/100км): ");
                double price = GetNumber("Введите цену топлива (руб/л): ");

                string transportType = SelectTransport();

                string season = SelectSeason();


                double finalConsumption = CalculateFinalPrice(consumption, transportType);

                double totalFuel = (distance * consumption) / sto;

                double fuelCost = totalFuel * price;

                double totalCost = CalculateTotalCost(fuelCost, season);




                SaveTripToHistory(distance, transportType, season, totalCost);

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

    static double GetNumber(string text)
    {
        Console.WriteLine(text);
        double number;
        while (true)
        {
            try
            {
                if (!double.TryParse(Console.ReadLine(), out number))
                {
                    throw new ArgumentNullException();
                }
                if (number < 0)
                {
                    throw new ArgumentOutOfRangeException();
                }
                if (double.IsInfinity(number))
                
                {
                    throw new OverflowException();
                }
                return number;


            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("Ошибка! Не число");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Ошибка! Отрицательное число");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка! переполнение ");
            }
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

    static double CalculateFinalPrice(double baseConsumption, string transport)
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

        
        //if (season == "Зима")
        //{ 
        //    consumption *= 1.10;
        //}
        return consumption;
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
        totalFuel = Math.Round(totalFuel, 2);
        fuelCost = Math.Round(fuelCost, 2);
        totalCost = Math.Round(totalCost, 2);
        Console.WriteLine("\n=== Результаты расчета ===");
        Console.WriteLine($"Расход топлива: {totalFuel} л");
        Console.WriteLine($"Стоимость топлива: {fuelCost} руб");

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

    static void SaveTripToHistory(double distance, string transportType, string season, double totalCost)
    {
        try
        {
            distances[nextIndex] = distance;
            transportTypes[nextIndex] = transportType;
            seasons[nextIndex] = season;
            totalCosts[nextIndex] = totalCost;

            nextIndex = (nextIndex + 1) % maxTrips;
            if (tripCount < maxTrips)
            {
                tripCount++;
            }
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Ошибка: переполнение массива истории поездок");
        }
    }
    static void ShowTripHistory()
    {
        try
        {
            Console.Clear();
            Console.WriteLine("=== История поездок ===\n");

            if (tripCount == 0)
            {
                Console.WriteLine("История поездок пуста.");
                WaitForUser();
                return;
            }

            for (int i = 0; i < tripCount; i++)
            {
                int index = (nextIndex - 1 - i + maxTrips) % maxTrips;
                Console.WriteLine($"{i + 1}. {distances[index]} км, {transportTypes[index]}, {seasons[index]}, {totalCosts[index]:F2} руб");
            }
        }
        catch (DivideByZeroException) 
        {
            Console.WriteLine("Деление на 0");
        }

        WaitForUser();
    }
    static void ShowExpenseAnalysis()
    {
        Console.Clear();
        Console.WriteLine("=== Анализ расходов ===\n");

        if (tripCount == 0)
        {
            Console.WriteLine("Нет данных для анализа.");
            WaitForUser();
            return;
        }

        double maxCost = double.MinValue;
        double minCost = double.MaxValue;
        int maxIndex = -1, minIndex = -1;

        double totalCost = 0;
        double totalDistance = 0;

        for (int i = 0; i < tripCount; i++)
        {
            int index = (nextIndex - 1 - i + maxTrips) % maxTrips;

            totalCost += totalCosts[index];
            totalDistance += distances[index];

            if (totalCosts[index] > maxCost)
            {
                maxCost = totalCosts[index];
                maxIndex = index;
            }

            if (totalCosts[index] < minCost)
            {
                minCost = totalCosts[index];
                minIndex = index;
            }
        }

        double averageCostPerKm;
        if (totalDistance > 0)
        {
            averageCostPerKm = totalCost / totalDistance;
        }
        else
        {
            averageCostPerKm = 0;
        }
        maxCost=Math.Round(maxCost, 2);
        minCost=Math.Round(minCost, 2);
        averageCostPerKm=Math.Max(averageCostPerKm, 2);
        Console.WriteLine($"Всего поездок: {tripCount}");
        Console.WriteLine($"Самая дорогая: {maxCost} руб ({distances[maxIndex]} км на {transportTypes[maxIndex]} {seasons[maxIndex]})");
        Console.WriteLine($"Самая дешёвая: {minCost} руб ({distances[minIndex]} км на {transportTypes[minIndex]} {seasons[minIndex]})");
        Console.WriteLine($"Средняя стоимость 1 км: {averageCostPerKm} руб");

       
        WaitForUser();
    }

    static void SearchByTransportType()
    {
        Console.Clear();
        Console.WriteLine("=== Поиск по типу транспорта ===\n");

        if (tripCount == 0)
        {
            Console.WriteLine("История поездок пуста.");
            WaitForUser();
            return;
        }

        string searchType = SelectTransport();
        bool found = false;

        Console.WriteLine($"\nПоездки на {searchType}:\n");

        for (int i = 0; i < tripCount; i++)
        {
            int index = (nextIndex - 1 - i + maxTrips) % maxTrips;
            if (transportTypes[index] == searchType)
            {
                Console.WriteLine($"{distances[index]} км, {seasons[index]}, {totalCosts[index]} руб");
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Поездок на выбранном транспорте не найдено.");
        }

        WaitForUser();
    }
    static void WaitForUser()
    {
        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
    static bool exitСalculation()
    {
        

        while (true)
        {
            Console.Write("\nХотите сделать еще один расчет? (y/n): ");
        string answer = Console.ReadLine().ToLower().Trim();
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