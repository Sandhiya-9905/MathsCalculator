
using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n----- CALCULATOR -----");
            Console.WriteLine("1. Addition (+)");
            Console.WriteLine("2. Subtraction (-)");
            Console.WriteLine("3. Multiplication (*)");
            Console.WriteLine("4. Division (/)");
            Console.WriteLine("5. Exit");

            Console.Write("Enter your choice: ");
            string ? choice = Console.ReadLine();

            if (choice == "5")
            {
                Console.WriteLine("Thank you for using Calculator!");
                break;
            }

            if (choice != "1" && choice != "2" &&
                choice != "3" && choice != "4")
            {
                Console.WriteLine("Invalid choice!");
                continue;
            }

            Console.Write("Enter first number: ");
            if (!double.TryParse(Console.ReadLine(), out double num1))
            {
                Console.WriteLine("Invalid number!");
                continue;
            }

            Console.Write("Enter second number: ");
            if (!double.TryParse(Console.ReadLine(), out double num2))
            {
                Console.WriteLine("Invalid number!");
                continue;
            }

            double result = 0;

            switch (choice)
            {
                case "1":
                    result = num1 + num2;
                    break;

                case "2":
                    result = num1 - num2;
                    break;

                case "3":
                    result = num1 * num2;
                    break;

                case "4":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Cannot divide by zero!");
                        continue;
                    }
                    result = num1 / num2;
                    break;
            }

            Console.WriteLine("Result: " + result);
        }
    }
}
