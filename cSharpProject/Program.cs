using System.Runtime.InteropServices;
namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("======================== Calculator ======================== ");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("Enter number: ");
                Console.ResetColor();
                double num1 = double.Parse(Console.ReadLine());
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("Enter another number: ");
                Console.ResetColor();
                double num2 = double.Parse(Console.ReadLine());


                Console.WriteLine("---- Choose operation ----");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("press 1 to +");
                Console.WriteLine("press 2 to -");
                Console.WriteLine("press 3 to /");
                Console.WriteLine("press 4 to *");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("press 0 to Exit");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("choice: ");
                Console.ResetColor();
                int operationC = int.Parse(Console.ReadLine());


                while (operationC != 1 && operationC != 2 && operationC != 3 && operationC != 4 && operationC != 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Enter correctly!!");

                    operationC = int.Parse(Console.ReadLine());
                }

                if (operationC == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("bye!!");
                    Console.ResetColor();
                    break;
                }
                else if (operationC == 1)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Result: {num1 + num2} ");
                    Console.ResetColor();
                }
                else if (operationC == 2)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Result: {num1 - num2} ");
                    Console.ResetColor();
                }
                else if (operationC == 3)
                {

                    while (num2 == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Choose number other than 0 ");
                        num2 = double.Parse(Console.ReadLine());
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Result: {num1 / num2} ");
                    Console.ResetColor();
                }
                else if (operationC == 4)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Result: {num1 * num2} ");
                    Console.ResetColor();
                }

            }

        }
    }
}