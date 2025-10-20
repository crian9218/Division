using System;

namespace DivisionWithTryCatch
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the first number:");
            string input1 = Console.ReadLine();

            Console.WriteLine("Enter the second number:");
            string input2 = Console.ReadLine();

            DivideStrings(input1, input2);
        }

        static void DivideStrings(string strNum1, string strNum2)
        {
            try
            {
                int num1 = int.Parse(strNum1);
                int num2 = int.Parse(strNum2);

                int result = num1 / num2;
                Console.WriteLine($"Result: {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: One or both inputs are not valid integers.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}
