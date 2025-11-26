public class Program
{
    public static void Main(string[] args)
    {
        Vehicle bike = new Bike();
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();

        Console.WriteLine();

        Vehicle car = new Car();
        car.Display();
        car.StartEngine();
        car.StopEngine();
    }
}
