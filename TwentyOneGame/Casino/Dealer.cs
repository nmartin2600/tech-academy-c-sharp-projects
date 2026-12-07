using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Casino
{
    public class Dealer
    {
        public string Name { get; set; }
        public Deck Deck { get; set; }
        public int Balance { get; set; }

        public Dealer()
        {
            Name = "Dealer";
            Deck = new Deck();
            Balance = 0;
        }

        public void Deal(List<Card> hand)
        {
            // Add the first card from the deck to the provided hand
            hand.Add(Deck.Cards.First());
            // Convert first card to string to record in text log
            string card = string.Format(Deck.Cards.First().ToString() + "\n");
            // Print the card
            Console.WriteLine(card);
            // Append card string to the text log file
            using (StreamWriter file =
                new StreamWriter(@"C:\Users\nicho\Desktop\Academy\Course 11 - C# and .NET\tech-academy-c-sharp-projects\tech-academy-c-sharp-projects\TwentyOneGame\log\log.txt", true))
            {
                file.WriteLine(DateTime.Now);
                file.WriteLine(card);
            }
            // Remove top card from the deck
            Deck.Cards.RemoveAt(0);
        }
    }
}
