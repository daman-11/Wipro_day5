using System;

// Custom exception class
public class DailyLimitExceededException : Exception//inherits from base Exception class
{
    // Constructor calling base Exception class
    public DailyLimitExceededException(string message) : base(message)//inherits the message property from base Exception class
    {
    }
}

// Business logic class
class BankAccount
{
    private decimal dailyLimit = 1000; //private decimal is used because it is used to store monetary values with high precision
    private decimal totalTransactionsToday = 0;// to keep track of total transactions made today

    public void MakeTransaction(decimal amount)// this method is used to make a transaction of specified amount
    {
        // Check if daily limit is exceeded 
        if (totalTransactionsToday + amount > dailyLimit)
        {
            // Throwing user-defined exception
            throw new DailyLimitExceededException("Daily transaction limit exceeded.");
        }

        totalTransactionsToday += amount; // Update total transactions
        Console.WriteLine($"Transaction of {amount} completed successfully.");// Display success message
    }
}

// Implementation / execution class
class Program1// Main class
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount();// Creating instance of BankAccount class
                                                // Using try-catch-finally block to handle exceptions

        try
        {
            account.MakeTransaction(600);
            account.MakeTransaction(500); // This will exceed daily limit
        }
        catch (DailyLimitExceededException ex)
        {
            Console.WriteLine("Exception caught: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Transaction process completed.");
        }
    }
}
