namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
        start:
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.Write("Enter First Number: ");
            double num1 = double.Parse(Console.ReadLine());
            Console.Write("Enter Second Number: ");
            double num2 = double.Parse(Console.ReadLine());
            Console.Write("Enter the Operator: ");
            String op = Console.ReadLine();
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            switch (op)
            {
                case "+":
                    Console.WriteLine("Adding: " + $"{num1} {op} {num2} = {(num1 + num2)}");
                    break;

                case "-":
                    Console.WriteLine("Subtraction: " + $"{num1} {op} {num2} = {(num1 - num2)}");
                    break;
                case "*":
                    Console.WriteLine("Multiply: " + $"{num1} {op} {num2} = {(num1 * num2)}");
                    break;

                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Cannot Divide By Zero");
                    }
                    else
                    {
                        Console.WriteLine("Division: " + $"{num1} {op} {num2} = {(num1 / num2)}");
                    }
                    break;

                case "%":
                    Console.WriteLine("Modulus: " + $"{num1} {op} {num2} = {(num1 % num2)}");
                    break;

                default:
                    Console.WriteLine("Invalid Operator");
                    break;
            }
            Console.ReadLine();
            goto start;
        }
    }
}