using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Enter first number: ");

            if (!double.TryParse(Console.ReadLine(), out double num1))
            {
                Console.WriteLine("Invalid input!");
                continue;
            }

            Console.Write("Enter second number: ");

            if (!double.TryParse(Console.ReadLine(), out double num2))
            {
                Console.WriteLine("Invalid input!");
                continue;
            }

            Console.Write("Enter operation (+, -, *, /): ");
            string operation = Console.ReadLine();

            if (operation == "/" && num2 == 0)
            {
                Console.WriteLine("Cannot divide by zero!");
                continue;
            }

            double result = 0;

            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    break;

                case "-":
                    result = num1 - num2;
                    break;

                case "*":
                    result = num1 * num2;
                    break;

                case "/":
                    result = num1 / num2;
                    break;

                default:
                    Console.WriteLine("Invalid operation!");
                    continue;
            }

            Console.WriteLine($"Result: {result}");

            Console.Write("Do you want another calculation? (y/n): ");
            string again = Console.ReadLine();

            if (again?.ToLower() != "y")
                break;
        }
    }
}