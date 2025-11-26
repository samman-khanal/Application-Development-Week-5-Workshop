public class Program
{
    public static void Main(string[] args)
    {
        Car car = new Car();
        car.Brand = "Porsche";
        car.Speed = 280;
        car.Seats = 2;

        car.DisplayInfo();
        car.Start();
        car.Stop();

        Console.WriteLine();

        Motorcycle motorcycle = new Motorcycle();
        motorcycle.Brand = "Ducati";
        motorcycle.Speed = 299;
        motorcycle.Displacement = 1198;

        motorcycle.DisplayInfo();
        motorcycle.Start();
        motorcycle.Stop();
    }
}
