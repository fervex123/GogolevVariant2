using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Variant2
{
    internal class TripData
    {
        public double Distance { get; set; }               
        public string VehicleType { get; set; }           
        public string Season { get; set; }                 
        public double FuelPrice { get; set; }             
        public double BaseConsumption { get; set; }        
        public double TotalCost { get; private set; }      
        public DateTime CalculationDate { get; set; } 
        public double CostPerKm { get; private set; }

        public double CalculateCost(double consumption)
        {
            const int sto = 100;
            double totalFuel = (Distance * consumption) / sto;
            double fuelCost = totalFuel * FuelPrice;

            
            if (Season == "Зима")
            {
                TotalCost = fuelCost * 1.10;
            }
            else
            {
                TotalCost = fuelCost;
            }

            return TotalCost;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"{Distance} км, {VehicleType}, {Season}, {TotalCost:F2} руб");
            Console.WriteLine($"Дата расчета: {CalculationDate:dd.MM.yyyy HH:mm}");
        }
    }
}
