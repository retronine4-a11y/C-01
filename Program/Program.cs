
using System;

namespace C_01;

public class Refrigerator
{
    private string brand;
    private double capacity;
    private int temperature;
    private bool hasFreezer;
    private int energyClass;

    private static int totalRefrigerators;
    private static string deviceType;

    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public double Capacity
    {
        get { return capacity; }
        set { capacity = value; }
    }

    public int Temperature
    {
        get { return temperature; }
        set { temperature = value; }
    }

    public bool HasFreezer
    {
        get { return hasFreezer; }
        set { hasFreezer = value; }
    }

    public int EnergyClass
    {
        get { return energyClass; }
        set { energyClass = value; }
    }

    public static int TotalRefrigerators
    {
        get { return totalRefrigerators; }
    }

    public static string DeviceType
    {
        get { return deviceType; }
    }

    static Refrigerator()
    {
        totalRefrigerators = 0;
        deviceType = "Холодильник";
    }

    public Refrigerator() : this("Невідомий", 200, 4, true, 3)
    {
    }

    public Refrigerator(string brand, double capacity)
        : this(brand, capacity, 4, true, 3)
    {
    }

    public Refrigerator(string brand, double capacity, int temperature,
        bool hasFreezer, int energyClass)
    {
        this.brand = brand;
        this.capacity = capacity;
        this.temperature = temperature;
        this.hasFreezer = hasFreezer;
        this.energyClass = energyClass;

        totalRefrigerators++;
    }

    public override string ToString()
    {
        return
            $"Тип пристрою: {DeviceType}\n" +
            $"Виробник: {Brand}\n" +
            $"Об'єм: {Capacity} л\n" +
            $"Температура: {Temperature} °C\n" +
            $"Морозильне відділення: {(HasFreezer ? "Так" : "Ні")}\n" +
            $"Клас енергоспоживання: {EnergyClass}\n";
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Freezer[] freezers =
        {
            new Freezer(),
            new Freezer("Samsung", 250),
            new Freezer("LG", 300, -24, true, 2),
            new Freezer("Bosch", 200, -20, false, 3),
            new Freezer("Whirlpool", 350, -26, true, 1)
        };

        Refrigerator[] refrigerators =
        {
            new Refrigerator(),
            new Refrigerator("Samsung", 350),
            new Refrigerator("LG", 400, 3, true, 2),
            new Refrigerator("Bosch", 320, 5, false, 3),
            new Refrigerator("Whirlpool", 450, 2, true, 1)
        };

        Console.WriteLine("========== МОРОЗИЛЬНІ КАМЕРИ ==========\n");

        foreach (Freezer freezer in freezers)
        {
            Console.WriteLine(freezer);
            Console.WriteLine("--------------------------------------");
        }

        Console.WriteLine($"Загальна кількість морозильних камер: {Freezer.TotalFreezers}");

        Console.WriteLine("\n========== ХОЛОДИЛЬНИКИ ==========\n");

        foreach (Refrigerator refrigerator in refrigerators)
        {
            Console.WriteLine(refrigerator);
            Console.WriteLine("--------------------------------------");
        }

        Console.WriteLine($"Загальна кількість холодильників: {Refrigerator.TotalRefrigerators}");

        Console.ReadKey();
    }
}
