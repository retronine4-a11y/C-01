
namespace C__1;

public partial class Freezer
{
    public override string ToString()
    {
        return
            $"Тип пристрою: {DeviceType}\n" +
            $"Виробник: {Brand}\n" +
            $"Об'єм: {Capacity} л\n" +
            $"Температура: {Temperature} °C\n" +
            $"Система No Frost: {(HasNoFrost ? "Так" : "Ні")}\n" +
            $"Клас енергоспоживання: {EnergyClass}\n";
    }
}
