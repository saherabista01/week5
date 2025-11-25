public class BankAccount
{
   
    private string accountNumber;
    private double balance;

   
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Balance cannot be zero or negative.");
            }
            balance = value;
        }
    }

    
    public BankAccount(string accNumber, double initialBalance)
    {
        accountNumber = accNumber;
        Balance = initialBalance;  
    }

  
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be greater than zero.");
            return;
        }

        balance += amount;
        Console.WriteLine($"Deposited: {amount}");
    }

  
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdraw amount must be greater than zero.");
            return;
        }

        if (amount > balance)
        {
            Console.WriteLine("Insufficient balance!");
            return;
        }

        balance -= amount;
        Console.WriteLine($"Withdrawn: {amount}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        
        BankAccount account = new BankAccount("ACC12345", 1000);

  
        Console.WriteLine("Account Number: " + account.AccountNumber);
        Console.WriteLine("Initial Balance: " + account.Balance);

       
        account.Deposit(500);

      
        account.Withdraw(300);

        
        Console.WriteLine("Remaining Balance: " + account.Balance);

        Console.ReadLine();
    }
}

