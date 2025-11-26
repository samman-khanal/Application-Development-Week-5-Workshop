public class Program
{
    public static void Main(String[] args)
    {
        BankAccount bank = new BankAccount("ACC94381", 50000);

        Console.WriteLine($"Account number: {bank.AccountNumber}");
        Console.WriteLine($"Initial balance: {bank.Balance}");

        bank.Deposit(20000);
        bank.Withdraw(10000);

        Console.WriteLine($"Remaining balance: {bank.Balance}");
    }
}
