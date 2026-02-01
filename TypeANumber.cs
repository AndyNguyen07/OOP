using System;
using System.Transactions;
namespace Hoc
{
    public class While
    {
        public static void TypeANumber()
        {
            string? readResult;
            int numericValue = 0;
            bool validNumber = false;
            Console.WriteLine("Enter an integer value between 5 and 10:");
            do
            {
                readResult = Console.ReadLine();
                if (readResult != null)
                {
                    validNumber = int.TryParse(readResult, out numericValue);
                }
                if (!validNumber)
                {
                    Console.WriteLine("Sorry you entered an invalid number, Please try again.");
                } 
                else if ((numericValue < 5) || (numericValue > 10) )
                {
                    Console.WriteLine($"You entered {numericValue}. Please enter a number between 5 and 10.");
                }

            } while ((validNumber == false) || (numericValue < 5) || (numericValue > 10));
            Console.WriteLine($"Your input value ({numericValue}) has been accepted.");
        }
    }
}