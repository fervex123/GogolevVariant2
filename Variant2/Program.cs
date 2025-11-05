const int sto = 100;

const string text ="Введите растояние поездки в км";
double km = 0;

double litre = 0;
double expensesAll = 0;
double priseAll = 0;
double price =0;

Console.WriteLine(text);
while (!double.TryParse(Console.ReadLine(), out km))
{
    Console.WriteLine("Введите число");
}
Console.Clear();

Console.WriteLine($"Введите расход топлива на {sto} км") ;
while (!double.TryParse(Console.ReadLine(),out litre) || litre==0 || litre<0)
{
    Console.WriteLine("Введите число");
    if (litre == 0)
    {
        Console.WriteLine("Расход не может быть 0");
    }
    if (litre < 0) 
    {
        Console.WriteLine("Расход не может быть отрицательным");
    }
    

}
Console.Clear();
Console.WriteLine("Введите цену топлива за 1 литр");
while (!double.TryParse(Console.ReadLine(), out price))
{
    Console.WriteLine("Введите число");
}

Console.Clear();
expensesAll = km * (litre / sto);
expensesAll = Math.Round(expensesAll, 2);

priseAll =expensesAll *price ;
priseAll =Math.Round(priseAll, 2);
//Console.WriteLine(priseAll = expensesAll * price);
Console.WriteLine($"У вас получился расход:{expensesAll} на {km}\nобщая стоимотсь поездки:{priseAll}");


