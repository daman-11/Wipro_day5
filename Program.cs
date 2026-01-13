using System;

class EH
{
    static void Main(string[] args)
    {
        // try block contains code that may cause an exception
        try
        {
            // Ask user to enter the first number
            Console.WriteLine("Enter first number:");
            int num1 = Convert.ToInt32(Console.ReadLine());

            // Ask user to enter the second number
            Console.WriteLine("Enter second number:");
            int num2 = Convert.ToInt32(Console.ReadLine());

            // Perform division (may cause DivideByZeroException)
            int result = num1 / num2;

            // Display the result
            Console.WriteLine("Result: " + result);
        }
        // Catches division by zero errors
        catch (DivideByZeroException)
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
        }
        // Catches invalid input format errors
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter a valid number.");
        }
        // Catches any other unexpected exceptions
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected error: " + ex.Message);
        }
        // finally block executes regardless of exception occurrence
        finally
        {
            Console.WriteLine("Program execution completed.");
        }
    }
}

/*In C#.NET We use Exception Handling for handling errors and exceptions in a controlled manner.
With E.H we can gracefully handle runtime errors, maintain program stability, and provide meaningful feedback to users.
hence Below staeps are used to implement Exception Handling in C#.NET
in .NET There is gloabl exceptino class called System.Exception from where all exception classes are derived.
hence .NET follows herirachal exception handling mechanism. Where base class are used to catch general exceptions and derived classes are used to catch specific exceptions.
ex : System.IO.IOException is derived from System.Exception class.
ex: System.DivideByZeroException is derived from System.ArithmeticException which is derived from System.Exception class.

Common sceanrio where exception handling is used in C#.NET
1. File I/O Operations: Handling exceptions when reading from or writing to files.
2. Database Operations: Handling exceptions during database connections and queries.
3. Network Communications: Handling exceptions during network requests and responses.
4. User Input Validation: Handling exceptions when parsing and validating user inputs.
5. Resource Management: Ensuring proper release of resources like file handles, database connections etc. using finally block or using statement.
6.API Calls: Handling exceptions when calling external APIs or services.
7. Multithreading: Handling exceptions in multi-threaded applications to prevent crashes and ensure thread safety.
8. Configuration Management: Handling exceptions when reading configuration settings from files or environment variables.
9. Data Serialization/Deserialization: Handling exceptions when converting data to/from formats like JSON, XML etc.
10. Custom Exception Handling: Creating and handling custom exception classes for specific application scenarios.*/