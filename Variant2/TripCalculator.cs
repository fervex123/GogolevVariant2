using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Variant2
{
    internal class TripCalculator
    {
        private TripData[] trips;
        private int currentIndex;
        private int tripCount;
        private const int maxTrips = 10;
        public TripCalculator()
        {
            trips = new TripData[maxTrips];
            currentIndex = 0;
            tripCount = 0;
        }
        // Добавление новой поездки с валидацией
        public void AddTrip(TripData trip)
        {
            if (trip == null)
                throw new ArgumentNullException("Данные поездки не могут быть пустыми");

            if (trip.Distance <= 0)
                throw new ArgumentException("Расстояние должно быть больше 0");

            if (trip.FuelPrice <= 0)
                throw new ArgumentException("Цена топлива должна быть больше 0");

            trip.CalculationDate = DateTime.Now;

            trips[currentIndex] = trip;
            currentIndex = (currentIndex + 1) % maxTrips;

            if (tripCount < maxTrips)
            {
                tripCount++;
            }
        }
        //расчет расхода топлива
        public double CalculateFinalPrice(double baseConsumption, string transport)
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
            return consumption;
        }
        public void ShowTripHistory()
        {
            Console.Clear();
            Console.WriteLine("=== История поездок ===\n");

            if (tripCount == 0)
            {
                Console.WriteLine("История поездок пуста.");
                return;
            }

            for (int i = 0; i < tripCount; i++)
            {
                int index = (currentIndex - 1 - i + maxTrips) % maxTrips;
                if (trips[index] != null)
                {
                    Console.Write($"{i + 1}. ");
                    trips[index].PrintInfo();
                    Console.WriteLine();
                }
            }
        }
        
        public void AnalyzeTrips()
        {
            Console.Clear();
            Console.WriteLine("=== Анализ расходов ===\n");

            if (tripCount == 0)
            {
                Console.WriteLine("Нет данных для анализа.");
                return;
            }

            TripData mostExpensiveTrip = null;
            TripData cheapestTrip = null;
            double maxCost = double.MinValue;
            double minCost = double.MaxValue;

            double totalCost = 0;
            double totalDistance = 0;

            
            var vehicleStats = new System.Collections.Generic.Dictionary<string,
                (int count, double totalCost, double totalDistance)>();

            for (int i = 0; i < tripCount; i++)
            {
                int index = (currentIndex - 1 - i + maxTrips) % maxTrips;
                TripData trip = trips[index];

                if (trip != null)
                {
                    totalCost += trip.TotalCost;
                    totalDistance += trip.Distance;

                  
                    if (trip.TotalCost > maxCost)
                    {
                        maxCost = trip.TotalCost;
                        mostExpensiveTrip = trip;
                    }

                    if (trip.TotalCost < minCost)
                    {
                        minCost = trip.TotalCost;
                        cheapestTrip = trip;
                    }

                    if (!vehicleStats.ContainsKey(trip.VehicleType))
                    {
                        vehicleStats[trip.VehicleType] = (0, 0, 0);
                    }

                    var stats = vehicleStats[trip.VehicleType];
                    stats.count++;
                    stats.totalCost += trip.TotalCost;
                    stats.totalDistance += trip.Distance;
                    vehicleStats[trip.VehicleType] = stats;
                }
            }

            Console.WriteLine($"Всего поездок: {tripCount}");

            if (mostExpensiveTrip != null)
            {
                Console.WriteLine($"\nСамая дорогая поездка:");
                mostExpensiveTrip.PrintInfo();
            }

            if (cheapestTrip != null)
            {
                Console.WriteLine($"\nСамая дешёвая поездка:");
                cheapestTrip.PrintInfo();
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
            Console.WriteLine($"\nСредняя стоимость 1 км: {averageCostPerKm:F2} руб");

            
            Console.WriteLine("\n=== Сравнение эффективности транспорта ===");
            foreach (var stat in vehicleStats)
            {
                double avgCostPerKm;
                if (stat.Value.totalDistance > 0)
                {
                    avgCostPerKm = stat.Value.totalCost / stat.Value.totalDistance;
                }
                else
                {
                    avgCostPerKm = 0;
                }

                Console.WriteLine($"{stat.Key}: {stat.Value.count} поездок, средняя стоимость 1 км: {avgCostPerKm:F2} руб");
            }
        }

      
        public void SearchByVehicleType(string vehicleType)
        {
            Console.Clear();
            Console.WriteLine($"=== Поездки на {vehicleType} ===\n");

            bool found = false;

            for (int i = 0; i < tripCount; i++)
            {
                int index = (currentIndex - 1 - i + maxTrips) % maxTrips;
                TripData trip = trips[index];

                if (trip != null && trip.VehicleType == vehicleType)
                {
                    Console.Write($"{i + 1}. ");
                    trip.PrintInfo();
                    Console.WriteLine();
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine($"Поездок на {vehicleType} не найдено.");
            }
        }

    }
}
