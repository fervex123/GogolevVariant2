using System;
using Variant2;

class Program
{



   
        static TripCalculator tripCalculator = new TripCalculator();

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
                        tripCalculator.ShowTripHistory();
                        WaitForUser();
                        break;
                    case "3":
                        tripCalculator.AnalyzeTrips();
                        WaitForUser();
                        break;
                    case "4":
                        SearchByTransportType();
                        break;
                    case "5":
                        exitProgram = true;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный ввод!");
                        WaitForUser();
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

                    string vehicleType = SelectTransport();
                    string season = SelectSeason();

                    // Создаем объект поездки
                    TripData trip = new TripData
                    {
                        Distance = distance,
                        FuelPrice = price,
                        VehicleType = vehicleType,
                        Season = season
                    };

                    // Рассчитываем расход с учетом типа транспорта
                    double finalConsumption = tripCalculator.CalculateFinalPrice(consumption, vehicleType);

                    // Рассчитываем общую стоимость
                    double totalCost = trip.CalculateCost(finalConsumption);

                    // Добавляем поездку в историю
                    tripCalculator.AddTrip(trip);

                    // Показываем результаты
                    ShowResults(trip, finalConsumption, totalCost);

                    repeatCalculation = ExitCalculation();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    WaitForUser();
                }
            }
        }

        static double GetNumber(string text)
        {
            Console.Write(text);
            double number;

            while (true)
            {
                try
                {
                    if (!double.TryParse(Console.ReadLine(), out number))
                    {
                        throw new ArgumentException("Ошибка! Введите число.");
                    }

                    if (number < 0)
                    {
                        throw new ArgumentOutOfRangeException("Ошибка! Число не может быть отрицательным.");
                    }

                    return number;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.Write("Повторите ввод: ");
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

        static void ShowResults(TripData trip, double finalConsumption, double totalCost)
        {
            Console.WriteLine("\n=== Результаты расчета ===");
            Console.WriteLine($"Расход топлива (с учетом типа транспорта): {finalConsumption:F2} л/100км");
            Console.WriteLine($"Стоимость топлива: {trip.FuelPrice} руб/л");

            if (trip.Season == "Зима")
            {
                Console.WriteLine("Сезонный коэффициент: +10%");
            }
            else
            {
                Console.WriteLine("Сезонный коэффициент: нет");
            }

            Console.WriteLine($"Итоговая стоимость: {totalCost:F2} руб");
            Console.WriteLine($"Дата расчета: {trip.CalculationDate:dd.MM.yyyy HH:mm}");
        }

        static void SearchByTransportType()
        {
            string vehicleType = SelectTransport();
            tripCalculator.SearchByVehicleType(vehicleType);
            WaitForUser();
        }

        static void WaitForUser()
        {
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static bool ExitCalculation()
        {
            while (true)
            {
                Console.Write("\nХотите сделать еще один расчет? (y/n): ");
                string answer = Console.ReadLine().ToLower().Trim();

                switch (answer)
                {
                    case "y": return true;
                    case "n": return false;
                    default: Console.WriteLine("Выберите (y/n)"); break;
                }
            }
        }
    }
