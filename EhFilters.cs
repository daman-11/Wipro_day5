/*
This program demonstrates exception handling using exception filters in an enterprise order-processing system. 
Custom exceptions are used for validation errors, business rule violations, and external service failures.
Expected errors are handled silently or gracefully to avoid log noise, while only critical failures are logged using a centralized logger.
This ensures clean logs and prevents important issues from being buried.
*/

using System;

//first we are making custom exception classes for different error scenarios like
//validation errors, business rule violations, and external service failures.
class ValidationException : Exception// this class is used to handle validation errors
{
    public ValidationException(string message) : base(message) { }// constructor that takes a message parameter and passes it to the base Exception class
}

class BusinessRuleException : Exception// this class is used to handle business rule violations
{
    public BusinessRuleException(string message) : base(message) { } // constructor that takes a message parameter and passes it to the base Exception class
}

class ExternalServiceException : Exception// this class is used to handle external service failures
{
    public ExternalServiceException(string message) : base(message) { } // constructor that takes a message parameter and passes it to the base Exception class
}

//now we are making a Logger class to log critical errors. the need for this class is to centralize logging functionality.
class Logger// this class is used to log critical errors
{
    public static void LogCritical(Exception ex)// this method is used to log critical errors
    {
        Console.WriteLine($"[CRITICAL LOG] {ex.GetType().Name}: {ex.Message}");
    }
}
//now we are making an OrderProcessor class that simulates order processing with various potential failure points.
class OrderProcessor// this class is used to process orders
{
    public void ProcessOrder(string input, int quantity, bool externalServiceUp)// this method is used to process orders
                                                                                // it takes three parameters: input, quantity, and externalServiceUp
    {
        //now we are using exception filters to handle different exceptions.
        try
        {
            ValidateInput(input);  // Validate user input
            ApplyBusinessRules(quantity);// Apply business rules
            CallExternalService(externalServiceUp);// Call external service
            
            // Order success
            Console.WriteLine("Order processed successfully.");
        }

        // Ignore validation errors like invalid user input
        catch (Exception ex) when (ex is ValidationException)
        {
        }

        // Handle business rule violations gracefully like exceeding order limits
        catch (Exception ex) when (ex is BusinessRuleException)
        {
            Console.WriteLine("Business rule warning: " + ex.Message);
        }

        // Log critical external service failures like payment service unavailability
        catch (Exception ex) when (ex is ExternalServiceException)
        {
            Logger.LogCritical(ex);
        }

        // Catch unexpected critical issues like database failures
        catch (Exception ex)
        {
            Logger.LogCritical(ex);
        }
    }
    //now we are making helper methods to simulate different failure points in the order processing workflow.
    void ValidateInput(string input)// this method is used to validate user input
    {
        if (string.IsNullOrWhiteSpace(input))// if the input is null or whitespace
            throw new ValidationException("Invalid user input.");
    }

    void ApplyBusinessRules(int quantity)// this method is used to apply business rules example order quantity limit
    {
        if (quantity > 100)
            throw new BusinessRuleException("Order quantity exceeds allowed limit.");
    }

    void CallExternalService(bool serviceUp)// this method is used to call external service like payment service
    {
        if (!serviceUp)// if the external service is down
            throw new ExternalServiceException("Payment service unavailable.");
    }
}
//now we are making the Main method to demonstrate the exception handling with filters in action.
class Program
{
    static void Main()
    {
        OrderProcessor processor = new OrderProcessor();// create an instance of OrderProcessor

        processor.ProcessOrder("ORD-101", 50, true);// process a valid order
        processor.ProcessOrder("ORD-102", 50, false);// process an order with external service down
    }
}

