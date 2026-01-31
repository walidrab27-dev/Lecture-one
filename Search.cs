// Search
namespace Search
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // * How to generate Random numbers??
            Random random = new Random();
            int num1 = random.Next(1, 101); // Generates a random number between 1 and 100
            double num2 = random.NextDouble(); // Generates a random double between 0.0 and 1.0

            Console.WriteLine(num1);
            Console.WriteLine(num2);

            // * How to take input from user (Number)
            /* to take input from user we use Console.ReadLine(); and it is always going to be a string 
                so we should do type casting to convert string to our datatype*/
            Console.WriteLine("Enter Your number please: ");
            int num3 = Convert.ToInt32(Console.ReadLine()); // Read an integer

            Console.WriteLine(num3);

            // * How to take input from user (Char)
            Console.WriteLine("Enter Your char please: ");
            char character = Convert.ToChar(Console.ReadLine()); // Read a char 

            Console.WriteLine(character);
        }
    }
}