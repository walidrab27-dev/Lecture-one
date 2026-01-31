namespace Assessment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double result = 0.0;
            try
            {
                Console.WriteLine("Enter the first number: ");
                int num1 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter the opeator (+,-,*,/): ");
                char op = Convert.ToChar(Console.ReadLine()!);

                Console.WriteLine("Enter the second number: ");
                int num2 = Convert.ToInt32(Console.ReadLine());

                switch (op)
                {
                    case '+': result = num1 + num2; break;
                    case '-': result = num1 - num2; break;
                    case '*': result = num1 * num2; break;
                    case '/': 
                            if(num2==0)
                                throw new DivideByZeroException();
                        result = Convert.ToDouble(num1) / num2; break;
                    default: throw new FormatException();
                }
                Console.WriteLine("Result = " + result);
            }
            catch (FormatException e)
            {
                Console.WriteLine("Invalid input format. Please enter numbers and a valid operator.");
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine("you can't divide by zero.");
                
            }
            finally
            {
                Console.WriteLine("Thanks for visiting.");
            }
        }
    }
}