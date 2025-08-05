namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  First Task 
            char choice;
            do
            {
                Console.Clear();
                Console.Write("Enter The number of your numbers that you want to make calcluation on them: ");
                int size;
                int.TryParse(Console.ReadLine(), out size);
                double[] arr = new double[size];
                for (int i = 0; i < size; i++)
                {
                    Console.Write($"Enter number {i + 1} : ");
                    double y;
                    double.TryParse(Console.ReadLine(), out y);
                    arr[i] = y;
                }
                if (arr.Length == 0)
                {
                    Console.WriteLine("Please First Enter Numbers");
                    goto end;
                }
                Console.Write("Enter the Operator that you want(+ , - , * , /): ");
                string op = Console.ReadLine().Trim();
                switch (op)
                {
                    case "+":
                        Console.WriteLine("The Addition of Numbers : " + Addition(arr));
                        break;
                    case "-":
                        Console.WriteLine("The Subtraction of Numbers : " + Subtraction(arr));
                        break;
                    case "*":
                        Console.WriteLine("The Multiply of Numbers : " + Multiplaction(arr));
                        break;
                    case "/":
                        Console.WriteLine("The Division of Numbers : " + Division(arr));
                        break;
                    default:
                        Console.WriteLine("Please Enter a Valid Operator");
                        break;
                }
            end:
                Console.Write("Enter Y or y to Repeat and Any Key to Out: ");
                choice = Console.ReadKey().KeyChar;
                Console.ReadLine();
            } while (choice == 'y' || choice == 'Y');
            Console.WriteLine("====================================");
            //=================================================================================================
            // Second Task 
            Console.Write("Enter a Number : ");
            int num = int.Parse(Console.ReadLine());
            oddOrEven(num);
            Console.WriteLine("====================================");
            //======================================================================================================
            // Third Task
            primeNumbers(1, 100);
            Console.WriteLine("====================================");
            //=============================================================================================================
            // fourth Task
            int rows = 12;

            for (int i = 1; i <= rows; i++)
            {
                // Print leading spaces
                for (int j = 1; j <= rows - i; j++)
                {
                    Console.Write(" ");
                }

                // Print stars with spaces
                for (int k = 1; k <= i; k++)
                {
                    Console.Write("* ");
                }

                Console.WriteLine();
            }
            Console.WriteLine();
        }

        // First TasK : Create App to Calc + , - , * , / In Methods
        static double Addition(params double[] x)
        {
            double result = 0;
            foreach (int i in x)
            {
                result += i;
            }
            return result;
        }

        static double Subtraction(params double[] x)
        {
            double result = x[0];
            for (int i = 1; i < x.Length; i++)
            {
                result -= x[i];
            }

            return result;
        }

        static double Multiplaction(params double[] x)
        {
            double result = 1;
            foreach (int i in x)
            {
                result *= i;
            }
            return result;
        }

        static double Division(params double[] x)
        {
            double result = x[0];
            for (int i = 1; i < x.Length; i++)
            {
                if (x[i] == 0)
                {
                    Console.WriteLine("Cannot Divide by Zero");
                }

                result /= x[i];
            }
            return result;
        }
        //=================================================================================
        // Second Task 
        static void oddOrEven(int num)
        {
            if (num % 2 == 0)
            {
                Console.WriteLine($"{num} is Even ");
            }
            else
            {
                Console.WriteLine($"{num} is Odd ");
            }
        }
        //=================================================================================
        // Third Task 
        static void primeNumbers(int start, int end)
        {
            if (start < 2)
            {
                start = 2;
            }
            Console.Write("Prime Numbers are : ");
            for (int i = start; i <= end; i++)
            {
                bool isPrime = true;
                for (int j = 2; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime)
                {
                    Console.Write($" {i} ");
                }
            }
        }
        //==================================================================================================
    }
}