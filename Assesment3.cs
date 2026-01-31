namespace Assesment3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the first number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the second number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            // using Math.Max method and ternary operator
            int num3 = Math.Max(num1, num2);

            // using ternary operator to find the larger number
            int num4 = (num1>num2) ? num1 : num2;

            // using if-else statement to find the larger number
            if (num1>num2)
                Console.WriteLine($"The larger number is: {num1}");
            else
                Console.WriteLine($"The larger number is: {num2}");

            Console.WriteLine($"The larger number is: {num3}");
            Console.WriteLine("The larger number is: " + num4);
        }
    }
}
