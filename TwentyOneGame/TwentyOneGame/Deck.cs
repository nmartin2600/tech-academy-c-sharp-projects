using System;
using System.Collections.Generic;

namespace TwentyOne
{
    internal class Deck
    {
        private List<Card> _cards = new List<Card>();
        public List<Card> Cards { get { return _cards; } set { _cards = value; } }

        public Deck()
        {
            Cards = new List<Card>();
        }

        public void Shuffle(int times = 1)
        {
            if (Cards.Count == 0)
            {
                for (int i = 0; i < 52; i++)
                {
                    Card c = new Card();
                    Random rand = new Random();

                    while (Cards.Count < 52)
                    {
                        int randomSuit = rand.Next(0, 4);
                        int randomFace = rand.Next(0, 13);
                        c.Suit = (Suit)randomSuit;
                        c.Face = (Face)randomFace;
                        Cards.Add(c);
                    }
                }      
            }
            else
            {
                for (int i = 0; i < times; i++)
                {
                    List<Card> temp = new List<Card>();
                    Random rand = new Random();

                    while (Cards.Count > 0)
                    {
                        int randomIndex = rand.Next(0, Cards.Count);
                        temp.Add(Cards[randomIndex]);
                        Cards.RemoveAt(randomIndex);
                    }

                    Cards = temp;
                }
            }
        }
    }
}