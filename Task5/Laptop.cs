public class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price)
    {
        
    }
    public void TurnOnBattery()
    {
        Console.WriteLine($"{Brand} laptop battery is turned on!!");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Brand of the laptop is: {Brand}");
        Console.WriteLine($"Price of the laptop is: {Price}");
    }
}
