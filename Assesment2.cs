namespace Assesment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            if (num1 % 2 == 0)
            {
                Console.WriteLine("The number is even.");
            }
            else
            {
                Console.WriteLine("The number is odd.");
            }
        }
    }
}
