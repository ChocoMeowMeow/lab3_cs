using System;
using System.Collections.Generic;
namespace Lab3;

public struct Vector  //1 задание
{
    public double x, y, z;

    public Vector(double x, double y, double z)  //конструктор
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }
    public double Lenght => Math.Sqrt(x * x + y * y + z * z);
    public static Vector operator +(Vector v1, Vector v2)
    {
        return new Vector(v1.x + v2.x, v1.y + v2.y, v1.z + v2.z);
    }
    public static double operator *(Vector v1, Vector v2)
    {
        return v1.x * v2.x + v1.y * v2.y + v1.z * v2.z;
    }
    public static Vector operator *(Vector v, double a)
    {
        return new Vector(v.x * a, v.y * a, v.z * a);
    }
    public static bool operator ==(Vector v1, Vector v2)
    {
        return v1.Lenght == v2.Lenght;
    }
    public static bool operator !=(Vector v1, Vector v2)
    {
        return v1.Lenght != v2.Lenght;
    }
    public static bool operator <(Vector v1, Vector v2)
    {
        return v1.Lenght < v2.Lenght;
    }
    public static bool operator >(Vector v1, Vector v2)
    {
        return v1.Lenght > v2.Lenght;
    }
    public override string ToString()  //вывод для вектора
    {
        return $"({x}, {y}, {z})";
    }
}

public class Car  //2 задание  
{
    public string Name;
    public string Engine;
    public int MaxSpeed;

    public Car(string Name, string Engine, int MaxSpeed)
    {
        this.Name = Name;
        this.Engine = Engine;
        this.MaxSpeed = MaxSpeed;
    }
    public override string ToString()  //переопределение метода ToString() для вывода информации
    {
        return Name;
    }
    public bool Equals(Car other) //реализация интерфейса IEquatable<Car>, сравнение двух объектов
    {
        if (other == null) return false;
        return Name == other.Name && Engine == other.Engine && MaxSpeed == other.MaxSpeed;
    }
    public override bool Equals(object obj) //переопределение Equals, чтобы obj стал объектом класса car
    {
        return Equals(obj as Car);
    }
}
public class CarsCatalog
{
    private List<Car> cars;
    public CarsCatalog()  //пустой конструктор
    {
        cars = new List<Car>();
    }
    public CarsCatalog(IEnumerable<Car> CarCollection)  //конструктор с использованием интерфейса IEnumerable
    {
        cars = new List<Car>(CarCollection);
    }
    public void AddCar(Car car)  //добавление и удаление машин в каталоге
    {
        cars.Add(car);
    }
    public bool RemoveCar(Car car)
    {
        return cars.Remove(car);
    }
    public int Count => cars.Count;
    public string this[int index]  //индексатор
    {
        get
        {
            if (index < 0 || index >= cars.Count)
                throw new IndexOutOfRangeException("Индекс находится вне диапазона коллекции");

            return $"{cars[index].Name} - {cars[index].Engine}";
        }
    }
}

public class Currency  //3 задание
{
    public double Value;
    public Currency(double Value)
    {
        this.Value = Value;
    }
    public static double USDToEURRate { get; set; } = 0.85; //поля для хранения курсов валют
    public static double USDToRUBRate { get; set; } = 75.0;
    public static double EURToUSDRate { get; set; } = 1.18;
    public static double EURToRUBRate { get; set; } = 88.0;
    public static double RUBToUSDRate { get; set; } = 0.013;
    public static double RUBToEURRate { get; set; } = 0.011;
}

public class CurrencyUSD : Currency
{
    public CurrencyUSD(double Value) : base(Value) { }
    public static implicit operator CurrencyUSD(double Value) { return new CurrencyUSD(Value); }
    //неявное(автоматическое) преобразование из double в CurrencyUSD
    public static implicit operator double(CurrencyUSD usd) { return usd.Value; }
    //неявное(автоматическое) преобразование из CurrencyUSD в double
    public static explicit operator CurrencyEUR(CurrencyUSD usd) { return new CurrencyEUR(usd.Value * USDToEURRate); }
    //явное преобразование, преобразует USD в EUR
    public static explicit operator CurrencyRUB(CurrencyUSD usd) { return new CurrencyRUB(usd.Value * USDToRUBRate); }
    //явное преобразование, преобразует USD в RUB
    public override string ToString()
    {
        return $"{Value} USD";
    }
}
public class CurrencyEUR : Currency
{
    public CurrencyEUR(double Value) : base(Value) { }
    public static implicit operator CurrencyEUR(double Value) { return new CurrencyEUR(Value); }
    public static implicit operator double(CurrencyEUR eur) { return eur.Value; }
    public static explicit operator CurrencyUSD(CurrencyEUR eur) { return new CurrencyUSD(eur.Value * EURToUSDRate); }
    public static explicit operator CurrencyRUB(CurrencyEUR eur) { return new CurrencyRUB(eur.Value * EURToRUBRate); }
    public override string ToString()
    {
        return $"{Value} EUR";
    }
}
public class CurrencyRUB : Currency
{
    public CurrencyRUB(double Value) : base(Value) { }
    public static implicit operator CurrencyRUB(double Value) { return new CurrencyRUB(Value); }
    public static implicit operator double(CurrencyRUB rub) { return rub.Value; }
    public static explicit operator CurrencyEUR(CurrencyRUB rub) { return new CurrencyEUR(rub.Value * RUBToEURRate); }
    public static explicit operator CurrencyUSD(CurrencyRUB rub) { return new CurrencyUSD(rub.Value * RUBToUSDRate); }
    public override string ToString()
    {
        return $"{Value} RUB";
    }
}

public static class Program
{
    public static void Main()
    {
        Vector v1 = new Vector(1, 2, 3);  //тест 1 задания
        Vector v2 = new Vector(4, 5, 6);
        Vector v3 = new Vector(0, 0, 5);

        Console.WriteLine($"v1 = {v1}");
        Console.WriteLine($"v2 = {v2}");
        Console.WriteLine($"v3 = {v3}");

        Console.WriteLine($"v1 + v2 = {v1 + v2}");
        Console.WriteLine($"v1 * v2 = {v1 * v2}");
        Console.WriteLine($"v1 * 3.5 = {v1 * 3.5}");

        Console.WriteLine($"v1 == v2 = {v1 == v2}");
        Console.WriteLine($"v1 != v2 = {v1 != v2}");
        Console.WriteLine($"v1 < v2 = {v1 < v2}");
        Console.WriteLine($"v1 > v2 = {v1 > v2}");
        Console.WriteLine();

        Car car1 = new Car("Toyota", "A5", 250);  //тест 2 задания
        Car car2 = new Car("Honda", "B4", 200);
        Car car3 = new Car("BMW", "C3", 300);

        Console.WriteLine($"car1 == car2: {car1 == car2}");
        Console.WriteLine($"car1 == car3: {car1 == car3}");
        Console.WriteLine($"car1.Equals(car2): {car1.Equals(car2)}");

        Console.WriteLine($"car1: {car1}");
        Console.WriteLine($"car2: {car2}");

        CarsCatalog catalog = new CarsCatalog();
        catalog.AddCar(car1);
        catalog.AddCar(car2);
        catalog.AddCar(car3);

        Console.WriteLine("Каталог машин:");
        for (int i = 0; i < catalog.Count; i++)
        {
            Console.WriteLine($"Машина {i + 1}: {catalog[i]}");
        }
        Console.WriteLine();

        CurrencyUSD usd = new CurrencyUSD(100); //тест 3 задания
        CurrencyEUR eur = new CurrencyEUR(50);
        CurrencyRUB rub = new CurrencyRUB(2000);

        Console.WriteLine($"USD: {usd}");
        Console.WriteLine($"EUR: {eur}");
        Console.WriteLine($"RUB: {rub}");

        CurrencyEUR usdToEur = (CurrencyEUR)usd; //явные преобразования
        Console.WriteLine($"{usd} = {usdToEur}");

        CurrencyRUB usdToRub = (CurrencyRUB)usd;
        Console.WriteLine($"{usd} = {usdToRub}");

        CurrencyUSD eurToUsd = (CurrencyUSD)eur;
        Console.WriteLine($"{eur} = {eurToUsd}");

        CurrencyRUB eurToRub = (CurrencyRUB)eur;
        Console.WriteLine($"{eur} = {eurToRub}");

        CurrencyUSD rubToUsd = (CurrencyUSD)rub;
        Console.WriteLine($"{rub} = {rubToUsd}");

        CurrencyEUR rubToEur = (CurrencyEUR)rub;
        Console.WriteLine($"{rub} = {rubToEur}");

        double amount = 50.0; //неявные преобразования
        CurrencyUSD usdFromDouble = amount;
        CurrencyEUR eurFromDouble = amount;
        Console.WriteLine($"double {amount} = {usdFromDouble}");
        Console.WriteLine($"double {amount} = {eurFromDouble}");

        double usdValue = usdFromDouble;
        double eurValue = eurFromDouble;
        Console.WriteLine($"{usdFromDouble} = double {usdValue}");
        Console.WriteLine($"{eurFromDouble} = double {eurValue}");
    }
}
