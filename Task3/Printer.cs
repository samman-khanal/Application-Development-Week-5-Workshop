public class Printer
{
    public void Print(string message)
    {
        Console.WriteLine($"Message: {message}");
        Console.WriteLine();
    }
    public void Print(int number)
    {
        Console.WriteLine($"Number: {number}");
        Console.WriteLine();
    }
    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"Message: {message}");
        }
        Console.WriteLine();
    }

}
