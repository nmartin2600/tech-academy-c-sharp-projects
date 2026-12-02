using System;
using System.Collections.Generic;

namespace TwentyOne
{
    internal abstract class Game
    {
        private List<Player> _players = new List<Player>();
        private Dictionary<Player, int> _bets = new Dictionary<Player, int>();

        public string Name { get; set; }
        public List<Player> Players { get { return _players; } set { _players = value; } }        
        public Dictionary<Player, int> Bets { get { return _bets; } set { _bets = value; } }

        public Game()
        {
            Players = new List<Player>();
            Bets = new Dictionary<Player, int>();
        }

        // Must be implemented by child class
        public abstract void Play();

        // Print each name from the Players list
        // Child class can have its own implementation
        public virtual void ListPlayers()
        {
            foreach (Player p in Players)
            {
                Console.WriteLine(p.Name);
            }
        }
    }
}