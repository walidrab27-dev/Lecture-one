namespace Assesment4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number between 1 and 10: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            if (num1 >= 1 && num1 <= 10)
                Console.WriteLine("Valid");
            else
                Console.WriteLine("Invalid");
        }
    }
}
