public class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price)
    {
        
    }
    public void EnableCamera()
    {
        Console.WriteLine($"{Brand} smartphone camera is turned on!!");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Brand of the smartphone is: {Brand}");
        Console.WriteLine($"Price of the smartphone is: {Price}");
    }
}
