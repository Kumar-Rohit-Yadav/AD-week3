using System;

// Task 1: Operators Class
public class Operators
{
    public void Add(int a, int b)
    {
        Console.WriteLine($"Sum: {a + b}");
    }

    public void Subtract(int a, int b)
    {
        Console.WriteLine($"Difference: {a - b}");
    }

    public void Multiply(int a, int b)
    {
        Console.WriteLine($"Product: {a * b}");
    }

    public void Divide(int a, int b)
    {
        if (b != 0)
            Console.WriteLine($"Division: {a / (double)b}");
        else
            Console.WriteLine("Cannot divide by zero");
    }

    public void OddEvenFinder(int number)
    {
        string result = (number % 2 == 0) ? "Even Number" : "Odd Number";
        Console.WriteLine(result);
    }
}

// Task 2: Null Operations Class
public class NullOperations
{
    public void PerformNullChecks()
    {
        // Ternary Operator
        string username = null;
        string message = (username == null) ? "Username is not available" : username;
        Console.WriteLine($"Ternary Operator: {message}");

        // Null-Coalescing Operator
        string result = username ?? "Username is not available";
        Console.WriteLine($"Null-Coalescing Operator: {result}");

        // Null-Coalescing Assignment Operator
        username ??= "NewUser";
        Console.WriteLine($"After assignment: {username}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Task 1: Operators
        Console.WriteLine("=== Task 1: Operators ===");
        Operators ops = new Operators();
        ops.Add(10, 5);
        ops.Subtract(10, 5);
        ops.Multiply(10, 5);
        ops.Divide(10, 5);
        ops.OddEvenFinder(7);
        ops.OddEvenFinder(8);
        Console.WriteLine();

        // Task 2: Null Operations
        Console.WriteLine("=== Task 2: Null Operations ===");
        NullOperations nullOps = new NullOperations();
        nullOps.PerformNullChecks();
        Console.WriteLine();

        // Task 3: If-else for Age
        Console.WriteLine("=== Task 3: Age Check ===");
        Console.Write("Enter your age: ");
        if (int.TryParse(Console.ReadLine(), out int age))
        {
            if (age < 0)
                Console.WriteLine("Invalid age");
            else if (age < 13)
                Console.WriteLine("Child");
            else if (age < 20)
                Console.WriteLine("Teenager");
            else if (age < 65)
                Console.WriteLine("Adult");
            else
                Console.WriteLine("Senior");
        }
        else
        {
            Console.WriteLine("Invalid input");
        }
        Console.WriteLine();

        // Task 4: Switch for Days of Week
        Console.WriteLine("=== Task 4: Day of Week ===");
        Console.Write("Enter a number (1-7): ");
        if (int.TryParse(Console.ReadLine(), out int dayNumber))
        {
            switch (dayNumber)
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday");
                    break;
                case 4:
                    Console.WriteLine("Thursday");
                    break;
                case 5:
                    Console.WriteLine("Friday");
                    break;
                case 6:
                    Console.WriteLine("Saturday");
                    break;
                case 7:
                    Console.WriteLine("Sunday");
                    break;
                default:
                    Console.WriteLine("Invalid number. Please enter 1-7.");
                    break;
            }
        }
        else
        {
            Console.WriteLine("Invalid input");
        }
        Console.WriteLine();

        // Task 5: Loops
        Console.WriteLine("=== Task 5: Loops ===");

        // For loop - Sum from 1 to N
        Console.Write("Enter a number N: ");
        if (int.TryParse(Console.ReadLine(), out int N))
        {
            int sum = 0;
            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }
            Console.WriteLine($"Sum from 1 to {N}: {sum}");
        }
        else
        {
            Console.WriteLine("Invalid input");
        }

        // While loop with continue and break
        Console.WriteLine("Numbers from 1 to 20 (skip multiples of 4, stop at 15):");
        int num = 1;
        while (num <= 20)
        {
            if (num == 15)
            {
                Console.WriteLine("Stopped at 15");
                break;
            }

            if (num % 4 == 0)
            {
                num++;
                continue;
            }

            Console.Write(num + " ");
            num++;
        }
        Console.WriteLine();

        // Foreach loop - Sum of array elements
        int[] numbers = { 1, 2, 3, 4, 5 };
        int arraySum = 0;
        foreach (int number in numbers)
        {
            arraySum += number;
        }
        Console.WriteLine($"Sum of array elements: {arraySum}");
        Console.WriteLine();

        // Task 6: Exception Handling
        Console.WriteLine("=== Task 6: Exception Handling ===");

        // Number conversion with try-catch-finally
        try
        {
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();
            int convertedNumber = int.Parse(input);
            Console.WriteLine($"You entered: {convertedNumber}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid number format");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Program Executed");
        }

        // Password validation with throw
        try
        {
            Console.Write("Enter a password: ");
            string password = Console.ReadLine();

            if (password.Length < 6)
            {
                throw new Exception("Password must be at least 6 characters.");
            }
            else
            {
                Console.WriteLine("Password satisfied the requirement");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("\nAll tasks completed!");
    }
}