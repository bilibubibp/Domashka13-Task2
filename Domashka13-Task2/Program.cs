class BankAccount
{
    private decimal balance;

    public decimal Balance
    {
        get => balance;
        private set => balance = value;
    }

    public BankAccount(decimal initialBalance)
    {
        if (initialBalance >= 0)
            Balance = initialBalance;
        else
            Balance = 0;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
            Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= Balance)
            Balance -= amount;
        else
            Console.WriteLine("Недостаточно средств!");
    }
}

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount(1000);
        Console.WriteLine($"Баланс: {account.Balance}");

        account.Deposit(500);
        Console.WriteLine($"Баланс: {account.Balance}");

        account.Withdraw(2000);
        Console.WriteLine($"Баланс: {account.Balance}");

        Console.ReadLine();
    }
}