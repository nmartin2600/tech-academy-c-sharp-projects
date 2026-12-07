using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Casino;
using Casino.TwentyOne;

namespace TwentyOne
{
    public class Program
    {
        static void Main(string[] args)
        {
            const string casinoName = "Foxwoods Casino";
            // Prompt user to enter their name and store as string
            Console.WriteLine("Welcome to {0}, please enter your name:", casinoName);
            string playerName = Console.ReadLine();
            Console.WriteLine("\n");
            // Prompt user to enter the amount of money they have and store as int
            Console.WriteLine("How much money did you bring today?");
            int bank = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n");

            // Prompt user to answer if they would like to play the game and store as string
            Console.WriteLine("Hello, {0}. Would you like to play a game of 21? " + 
                "Please enter \"yes\" or \"no\".", playerName);
            // User answer is always converted to lowercase
            string answer = Console.ReadLine().ToLower();

            // If the user answers "yes"
            if (answer == "yes")
            {
                // Create a new instance of Player using provided name and amount of money
                Player p = new Player(playerName, bank);
                // Create a unique GUID for the player
                p.Id = Guid.NewGuid();
                // Log the player's ID and the current date/time
                using (StreamWriter file =
                    new StreamWriter(@"C:\Users\nicho\Desktop\Academy\Course 11 - C# and .NET\tech-academy-c-sharp-projects\tech-academy-c-sharp-projects\TwentyOneGame\log\log.txt", true))
                {
                    file.WriteLine(DateTime.Now);
                    file.WriteLine(p.Id + "/n");
                }
                // Create a new instance of TwentyOneGame
                Game g = new TwentyOneGame();
                // Add player to list of players within the Game object
                g += p;
                // Set player as currently playing
                p.isPlayingNow = true;

                // If the player is still playing and has not ran out of money
                while(p.isPlayingNow && p.Balance > 0)
                {
                    // Keep playing the game
                    g.Play();
                }

                // Remove player from the game once they are finished
                g -= p;
                Console.WriteLine("\nThank you for playing!");
            }

            Console.WriteLine("\n");
            Console.WriteLine("Press any key to exit...");
            Console.ReadLine();
        }
    }
}
