using System;
using System.Transactions;
namespace Hoc
{
    public class While1
    {
        public static void TypeAString()
        {
            string? readResult;
            bool validResult = false;
            string roleName = "";
            Console.WriteLine("Enter your role namee (Administrator, Manager, or User)");
            do
            {
                readResult = Console.ReadLine();
                if (readResult != null)
                {
                    roleName = readResult.Trim();
                }
                if (roleName.ToLower() == "administrator" || roleName.ToLower() == "manager" || roleName.ToLower() == "user" )
                {
                    validResult = true;
                } else
                {
                    Console.WriteLine($"The role name that you entered, {roleName}, is not valid");
                }
            } while (validResult == false);
            Console.WriteLine($"Your input value {roleName} has been accepeted.");
        }
    }
}
