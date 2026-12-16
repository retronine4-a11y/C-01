
namespace C__1;

public partial class Freezer
{
    private string brand;
    private double capacity;
    private int temperature;
    private bool hasNoFrost;
    private int energyClass;

    private static int totalFreezers;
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

    public bool HasNoFrost
    {
        get { return hasNoFrost; }
        set { hasNoFrost = value; }
    }

    public int EnergyClass
    {
        get { return energyClass; }
        set { energyClass = value; }
    }

    public static int TotalFreezers
    {
        get { return totalFreezers; }
    }

    public static string DeviceType
    {
        get { return deviceType; }
    }

    static Freezer()
    {
        totalFreezers = 0;
        deviceType = "Морозильна камера";
    }

    public Freezer() : this("Невідомий", 100, -18, false, 3)
    {
    }

    public Freezer(string brand, double capacity)
        : this(brand, capacity, -18, false, 3)
    {
    }

    public Freezer(string brand, double capacity, int temperature,
        bool hasNoFrost, int energyClass)
    {
        this.brand = brand;
        this.capacity = capacity;
        this.temperature = temperature;
        this.hasNoFrost = hasNoFrost;
        this.energyClass = energyClass;

        totalFreezers++;
    }
}
