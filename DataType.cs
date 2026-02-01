using System;
using System.Diagnostics.CodeAnalysis;
namespace Hoc
{
    public class Sec14
    {
        public static void DataType()
        {
            /*string pangram = "The quick brown fox jumps over the lazy dog";
            string[] message = pangram.Split(' ');

            string[] newMessage = new string[message.Length];

            for (int i = 0; i < message.Length; i++)
            {
                char[] letters = message[i].ToCharArray();
                Array.Reverse(letters);
                newMessage[i] = new string(letters);
            }
            string result = String.Join(" ", newMessage);
            Console.WriteLine(result);
            Console.WriteLine(pangram);*/

            /*string orderStream = "B123,C234,A345,C15,B177,G3003,C235,B179";
            string[] orderIDs = orderStream.Split(',');
            Array.Sort(orderIDs);

            foreach( var orderID in orderIDs)
            {
                if (orderID.Length == 4)
                {
                    Console.WriteLine(orderID);
                }
                else
                {
                    Console.WriteLine(orderID + "\t - Error");
                }
            } */

            /*string customerName = "Ms. Barros";

            string currentProduct = "Magic Yield";
            int currentShares = 2975000;
            decimal currentReturn = 0.1275m;
            decimal currentProfit = 55000000.0m;

            string newProduct = "Glorious Future";
            decimal newReturn = 0.13125m;
            decimal newProfit = 63000000.0m;

            Console.WriteLine($"Dear {customerName}");
            Console.WriteLine($"As a custumer of our {currentProduct} offering we are excited to tell you about a new financial product that would dramatically increase your return.");
            Console.WriteLine($"Currently, you own {currentShares:N2} shares at a return of {currentReturn:P2}");
            Console.WriteLine($"Our new product, {newProduct} offers a return of {newReturn:P2}.");
            Console.WriteLine("Here's a quick comparison:\n");
            string comparisonMessage = "";

            comparisonMessage = currentProduct.PadRight(20);
            comparisonMessage += String.Format("{0:P}", currentReturn).PadRight(10);
            comparisonMessage += String.Format("{0:C}", currentProfit).PadRight(20);

            comparisonMessage += "\n";
            comparisonMessage += newProduct.PadRight(20);
            comparisonMessage += String.Format("{0:P}", newReturn).PadRight(10);
            comparisonMessage += String.Format("{0:C}", newProfit).PadRight(20);

            Console.WriteLine(comparisonMessage);*/

            /*const string input = "<div><h2>Widgets &trade;</h2><span>5000</span></div>";

            string quantity = "";
            string output = "";

            // Your work here
            output = input.Replace("&trade", "&reg");
            string temp1 = "<div>";
            int openDiv = input.IndexOf("<div>");
            output = output.Remove(openDiv, temp1.Length);
            int openingPosition = input.IndexOf("<span>");
            string temp = "<span>";

            openingPosition += temp.Length;
            int closingPosition = input.IndexOf("</span>");
            quantity = input.Substring(openingPosition, closingPosition - openingPosition);
            Console.WriteLine(quantity);
            Console.WriteLine(output);*/

            // #1 the ourAnimals array will store the following: 
            string animalSpecies = "";
            string animalID = "";
            string animalAge = "";
            string animalPhysicalDescription = "";
            string animalPersonalityDescription = "";
            string animalNickname = "";
            string suggestedDonation = "";

            // #2 variables that support data entry
            int maxPets = 8;
            string? readResult;
            string menuSelection = "";
            decimal decimalDonation = 0.00m;

            // #3 array used to store runtime data, there is no persisted data
            string[,] ourAnimals = new string[maxPets, 7];

            // #4 create sample data ourAnimals array entries
            for (int i = 0; i < maxPets; i++)
            {
                switch (i)
                {
                    case 0:
                        animalSpecies = "dog";
                        animalID = "d1";
                        animalAge = "2";
                        animalPhysicalDescription = "medium sized cream colored female golden retriever weighing about 45 pounds. housebroken.";
                        animalPersonalityDescription = "loves to have her belly rubbed and likes to chase her tail. gives lots of kisses.";
                        animalNickname = "lola";
                        suggestedDonation = "85.00";
                        break;
                    case 1:
                        animalSpecies = "dog";
                        animalID = "d2";
                        animalAge = "9";
                        animalPhysicalDescription = "large reddish-brown male golden retriever weighing about 85 pounds. housebroken.";
                        animalPersonalityDescription = "loves to have his ears rubbed when he greets you at the door, or at any time! loves to lean-in and give doggy hugs.";
                        animalNickname = "gus";
                        suggestedDonation = "49.99";
                        break;
                    case 2:
                        animalSpecies = "cat";
                        animalID = "c3";
                        animalAge = "1";
                        animalNickname = "snow";
                        animalPhysicalDescription = "small white female weighing about 8 pounds. litter box trained.";
                        animalPersonalityDescription = "friendly";
                        suggestedDonation = "40.00";
                        break;
                    case 3:
                        animalSpecies = "cat";
                        animalID = "c4";
                        animalAge = "";
                        animalNickname = "lion";
                        animalPhysicalDescription = "";
                        animalPersonalityDescription = "";
                        suggestedDonation = "";
                        break;
                    default:
                        animalSpecies = "";
                        animalID = "";
                        animalAge = "";
                        animalPhysicalDescription = "";
                        animalPersonalityDescription = "";
                        animalNickname = "";
                        suggestedDonation = "";
                        break;

                }
                ourAnimals[i, 0] = "ID #: " + animalID;
                ourAnimals[i, 1] = "Species: " + animalSpecies;
                ourAnimals[i, 2] = "Age: " + animalAge;
                ourAnimals[i, 3] = "Nickname: " + animalNickname;
                ourAnimals[i, 4] = "Physical description: " + animalPhysicalDescription;
                ourAnimals[i, 5] = "Personality: " + animalPersonalityDescription;
                ourAnimals[i, 6] = "Suggested Donation: " + suggestedDonation;
                if (!decimal.TryParse(suggestedDonation, out decimalDonation))
                {
                    decimalDonation = 45.00m;
                }
                ourAnimals[i, 6] = $"Suggested Donation: {decimalDonation:C2}";
            }
            do
            {
                Console.Clear();

                Console.WriteLine("Welcome to the Contoso PetFriends app. Your main menu options are:");
                Console.WriteLine(" 1. List all of our current pet information");
                Console.WriteLine(" 2. Display all dogs with a specified characteristic");
                Console.WriteLine();
                Console.WriteLine("Enter your selection number (or type Exit to exit the program)");
                readResult = Console.ReadLine();
                if (readResult != null)
                {
                    menuSelection = readResult.ToLower();
                }
                switch (menuSelection)
                {
                    case "1":
                        for (int i = 0; i < maxPets; i++)
                        {
                            if (ourAnimals[i, 0] != "ID #: ")
                            {
                                Console.WriteLine();
                                for (int j = 0; j < 7; j++)
                                {
                                    Console.WriteLine(ourAnimals[i, j]);
                                }
                            }
                        }
                        Console.WriteLine("\n\rPress the Enter key to continue ");
                        readResult = Console.ReadLine();
                        break;
                    case "2":
                        string dogCharacteristic = "";

                        while (dogCharacteristic == "")
                        {
                            Console.WriteLine($"\nEnter one desired dog characteristics to search for separated by commas");
                            readResult = Console.ReadLine();
                            if (readResult != null)
                            {
                                dogCharacteristic = readResult.ToLower().Trim();
                            }
                        }
                        // Process the input into an array
                        string[] searches = dogCharacteristic.Split(',');
                        for (int i = 0; i < searches.Length; i++)
                        {
                            searches[i]= searches[i].Trim();
                        }
                        // Searching animation
                        string[] searchingIcon = {".", "..", "..."};
                        string dogDescription = "";
                        bool noMatchesDog = true;
                        // #6 loop through the ourAnimals array to search for matching animals
                        for (int i = 0; i < maxPets; i++)
                        {
                            if (ourAnimals[i, 1].Contains("dog"))
                            {
                                dogDescription = ourAnimals[i, 4] + "\n" + ourAnimals[i, 5];
                                for (int countdown = 2; countdown >= 0; countdown--)
                                {
                                    Console.Write($"\rSearching our dog {ourAnimals[i, 3]} for {dogCharacteristic} {searchingIcon[countdown]} {countdown}");
                                    Thread.Sleep(1000);
                                    Console.Write("\r" + "".PadRight(60) + "\r");
                                }
                                foreach (string term in searches)
                                {
                                    if (term != "" && dogDescription.Contains(term))
                                    {
                                        Console.WriteLine($"\n\rOur dog {ourAnimals[i, 3]} matches your search for {term}");
                                        noMatchesDog = false;
                                    }
                                }
                                if (!noMatchesDog)
                                {
                                    Console.WriteLine(dogDescription);
                                }
                            }
                        }

                        if (noMatchesDog)
                        {
                            Console.WriteLine("None of our dogs are a match found for: " + dogCharacteristic);
                        }
                        Console.WriteLine("Press the Enter key to continue.");
                        readResult = Console.ReadLine();
                        break;
                    default:
                        break;
                }
            } while (menuSelection != "exit");
        }
    }
}