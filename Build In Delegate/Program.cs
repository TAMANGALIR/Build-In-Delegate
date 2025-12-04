using System;

class Program
{
    // Method that processes numbers based on a condition
    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (var num in numbers)
        {
            if (condition(num))
            {
                Console.Write(num + " ");
            }
        }
        Console.WriteLine();
    }

    static void Main()
    {
        int[] numbers = { 2, 15, 8, 22, 11, 30, 7 };


        // Printing only even numbers
        Console.Write("Even numbers: ");
        ProcessNumbers(numbers, n => n % 2 == 0); // Lambda expression for even numbers

        // Print only numbers greater than 10
        Console.Write("Numbers greater than 10: ");
        ProcessNumbers(numbers, n => n > 10); // Lambda expression for numbers > 10
    }
}