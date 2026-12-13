// This class contains a method that performs a calculation and displays a value.
public class MathOperations
{
    // This method squares the first integer and then displays the second integer.
    public void PerformOperation(int firstInteger, int secondInteger)
    {
        // Calculate the square of the first integer.
        int squaredValue = firstInteger * firstInteger;

        // Display the result of the math operation.
        Console.WriteLine($"The square of {firstInteger} is {squaredValue}.");

        // Display the second integer supplied to the method.
        Console.WriteLine($"The second integer is {secondInteger}.");
    }
}

// This class is the entry point for the console application.
public class Program
{
    // This method starts the application and calls the MathOperations method.
    public static void Main()
    {
        // Create an instance of the MathOperations class.
        MathOperations operations = new MathOperations();

        // Call the method by passing both integer arguments normally.
        operations.PerformOperation(5, 10);

        // Call the method again by specifying both parameters by name.
        operations.PerformOperation(firstInteger: 7, secondInteger: 20);
    }
}
