namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the First Number: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Enter the Second Number: ");
            int num2 = int.Parse(Console.ReadLine());

            Console.WriteLine("num1 + num2 = " + (num1 + num2));
            Console.WriteLine("num1 - num2 = " + (num1 - num2));
            Console.WriteLine("num1 * num2 = " + (num1 * num2));
            Console.WriteLine("num1 / num2 = " + (num1 / num2));
        }
    }
}