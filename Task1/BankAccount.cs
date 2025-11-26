using System;
public class BankAccount
{
    private string accountNumber;
    private double balance;

    public BankAccount(string accountNum, double initialBalance)
    {
        accountNumber = accountNum;
        if (initialBalance < 0)
        {
            throw new ArgumentException("Initial balance cannot be negative.");
        }
        balance = initialBalance;
    }

    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Balance cannot be negative.");
            }
            balance = value;
        }
    }

    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be positive and greater than zero.");
            return;
        }
        balance = balance + amount;
        Console.WriteLine($"Deposited amount: {amount}");
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawn amount must be positive and greater than zero.");
            return;
        }
        if (amount > balance)
        {
            Console.WriteLine("Insufficient Balance.");
            return;
        }
        balance = balance - amount;
        Console.WriteLine($"Withdrawn amount: {amount}");
    }
}
