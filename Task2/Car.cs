public class Car : Vehicle
{
    public int Seats { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}.");
        Console.WriteLine($"Seats: {Seats}.");
        Console.WriteLine($"Speed: {Speed} km/hr.");
    }
}
