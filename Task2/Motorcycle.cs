public class Motorcycle : Vehicle
{
    public double Displacement { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}.");
        Console.WriteLine($"Displacement: {Displacement} cc.");
        Console.WriteLine($"Speed: {Speed} km/hr.");
    }
}
