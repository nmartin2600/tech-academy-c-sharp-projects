using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Casino
{
    public class Player
    {
        private List<Card> _hand = new List<Card>();
        public List<Card> Hand { get { return _hand; } set { _hand = value; } }

        public int Balance { get; set; }
        public string Name { get; set; }
        public bool isPlayingNow { get; set; }
        public bool Stay { get; set; }
        public Guid Id { get; set; }

        public Player(string name) : this(name, 100)
        {

        }

        public Player(string name, int initialBalance)
        {
            Name = name;
            Balance = initialBalance;
            Hand = _hand;
        }

        public bool Bet(int amount)
        {
            // If the player does not have enough money for the bet
            if (Balance - amount < 0)
            {
                Console.WriteLine("You don't have enough money to place this bet.");
                return false;
            }
            // If the player has enough money
            else
            {
                Balance -= amount;
                return true;
            }
        }

        // Overload + operator so that Player can be added to Game object
        public static Game operator +(Game g, Player p)
        {
            g.Players.Add(p);
            return g;
        }

        // Overload - operator so that Player can be removed from Game object
        public static Game operator -(Game g, Player p)
        {
            g.Players.Remove(p);
            return g;
        }
    }
}
