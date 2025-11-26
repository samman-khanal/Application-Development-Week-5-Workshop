public class Program
{
    public static void Main(string[] args)
    {
        Printer printer = new Printer();
        printer.Print("Hello, World!");
        printer.Print(100);
        printer.Print("Repeated!!", 2);

        Teacher teacher1 = new EnglishTeacher();
        teacher1.Teaching();
        teacher1.SalaryInfo();

        Teacher teacher2 = new NepaliTeacher();
        teacher2.Teaching();
        teacher2.SalaryInfo();
    }
}
