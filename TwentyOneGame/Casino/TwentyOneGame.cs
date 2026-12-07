using Casino.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Casino.TwentyOne
{
    public class TwentyOneGame : Game, IWalkAway
    {
        public TwentyOneDealer Dealer { get; set; }

        public TwentyOneGame()
        {
            Dealer = new TwentyOneDealer();
        }

        public override void Play()
        {
            // Reset class properties for the dealer
            Dealer = new TwentyOneDealer();
            // Give dealer a new deck with shuffled cards
            Dealer.Deck.Shuffle();

            // Reset class properties for each player
            foreach (Player p in Players)
            {
                p.Hand = new List<Card>();
                p.Stay = false;
            }

            // Start the game by asking players to make a bet
            Console.WriteLine("Place your bet:");

            // For each player in the game
            foreach (Player p in Players)
            {
                // Store their bet as int
                int bet = Convert.ToInt32(Console.ReadLine());
                // See if they have enough money to make the bet
                bool success = p.Bet(bet);

                // If the player does not have enough
                if (!success)
                {
                    // End the game
                    return;
                }

                // Add the player's bet to the dictionary of bets
                // Key = Player object, Value = bet as int
                Bets[p] = bet;
            }

            // Deal cards to the players for 2 turns
            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine("Dealing...\n\n");

                // For each player
                foreach (Player p in Players)
                {
                    // Print their name and deal cards for them
                    Console.Write("{0}: ", p.Name);
                    Dealer.Deal(p.Hand);

                    // If this is the second turn
                    if (i == 1)
                    {
                        // Check if they have Blackjack
                        bool blackJack = TwentyOneRules.CheckForBlackJack(p.Hand);

                        // If they have it
                        if (blackJack)
                        {
                            Console.WriteLine("Blackjack! {0} wins ${1}", p.Name, Bets[p]);
                            // The payout is their bet times 1.5, plus the original bet
                            p.Balance += Convert.ToInt32((Bets[p] * 1.5) + Bets[p]);
                            // End the game
                            return;
                        }
                    }
                }

                // Dealer deals cards to themselves
                Console.Write("Dealer: ");
                Dealer.Deal(Dealer.Hand);

                // If this is the second turn
                if (i == 1)
                {
                    // Check if dealer has Blackjack
                    bool blackJack = TwentyOneRules.CheckForBlackJack(Dealer.Hand);

                    // If they do have it
                    if (blackJack)
                    {
                        Console.WriteLine("Dealer has Blackjack, everyone loses!");

                        // Loop through the Bets dictionary and add each value to Dealer's balance
                        foreach(KeyValuePair<Player, int> entry in Bets)
                        {
                            Dealer.Balance += entry.Value;
                        }

                        // End the game
                        return;
                    }
                }

                // For each player
                foreach (Player p in Players)
                {
                    // While the player is not staying in
                    while (!p.Stay)
                    {
                        Console.WriteLine("Your cards are:");

                        // Print each card in their hand
                        foreach(Card c in p.Hand)
                        {
                            Console.WriteLine("{0}", c.ToString());
                        }

                        // Ask whether the player wants to hit or stay
                        Console.WriteLine("\nHit or stay?");
                        string answer = Console.ReadLine().ToLower();

                        // If the player is staying in
                        if (answer == "stay")
                        {
                            p.Stay = true;
                            break;
                        }
                        // If the player is hitting
                        else if (answer == "hit")
                        {
                            // Dealer deals the player's hand
                            Dealer.Deal(p.Hand);
                        }

                        // Check if the player has busted with their hand
                        bool busted = TwentyOneRules.IsBusted(p.Hand);

                        // If they have busted
                        if (busted)
                        {
                            // Add player's bet to the dealer's balance
                            Dealer.Balance += Bets[p];

                            Console.WriteLine("{0} busted! You lose your bet of {1}, your balance is now {2}",
                                p.Name, Bets[p], p.Balance);
                            // Ask the player if they want to play again
                            Console.WriteLine("Do you want to play again?");
                            answer = Console.ReadLine().ToLower();

                            // If they do
                            if (answer == "yes")
                            {
                                p.isPlayingNow = true;
                                return;
                            }
                            // If they don't
                            else
                            {
                                p.isPlayingNow = false;
                                return;
                            }
                        }                       
                    }
                }
            }

            // Check if dealer has busted and if they should stay in
            Dealer.IsBusted = TwentyOneRules.IsBusted(Dealer.Hand);
            Dealer.Stay = TwentyOneRules.ShouldDealerStay(Dealer.Hand);

            // If they are not staying in and have not busted
            while (!Dealer.Stay && !Dealer.IsBusted)
            {
                // Deal again and check for the same things
                Console.WriteLine("Dealer is hitting...");
                Dealer.Deal(Dealer.Hand);
                Dealer.IsBusted = TwentyOneRules.IsBusted(Dealer.Hand);
                Dealer.Stay = TwentyOneRules.ShouldDealerStay(Dealer.Hand);
            }
            // If they stay in
            if (Dealer.Stay)
            {
                Console.WriteLine("Dealer is staying.");
            }
            // If they busted
            if (Dealer.IsBusted)
            {
                Console.WriteLine("Dealer busted!");

                // Loop through the Bets dictionary
                foreach (KeyValuePair<Player, int> entry in Bets)
                {
                    Console.WriteLine("{0} won {1}!", entry.Key.Name, entry.Value);
                    // Find the player's entry within the dictionary and double their balance
                    Players.Where(p => p.Name == entry.Key.Name).First().Balance
                        += (entry.Value * 2);
                    // Subtract player's winnings from dealer's balance
                    Dealer.Balance -= entry.Value;
                }

                // End the game
                return;
            }

            // For each player
            foreach (Player p in Players)
            {
                // Nullable bool to see if player's hand is worth more than the dealer's
                bool? playerWon = TwentyOneRules.CompareHands(p.Hand, Dealer.Hand);

                // If the player and dealer tied
                if (playerWon == null)
                {
                    Console.WriteLine("Push! No one wins.");
                    p.Balance += Bets[p];
                }
                // If the player's hand is worth more
                else if (playerWon == true)
                {
                    Console.WriteLine("{0} won {1}!", p.Name, p.Balance);
                    // Double the player's bet and add it to their balance
                    p.Balance += (Bets[p] * 2);
                    // Subtract the bet from the dealer's balance
                    Dealer.Balance -= Bets[p];
                }
                // If the dealer's hand is worth more
                else
                {
                    Console.WriteLine("Dealer wins {0}!", Bets[p]);
                    // Add player's bet to dealer's balance
                    Dealer.Balance += Bets[p];
                }

                // Ask the player if they would like to play again
                Console.WriteLine("Would you like to play again?");
                string answer = Console.ReadLine().ToLower();
                
                if (answer == "yes") { p.isPlayingNow = true; }
                else { p.isPlayingNow = false; }
            }
        }

        public override void ListPlayers()
        {
            Console.WriteLine("Players for the 21 game:");
            // Call ListPlayers() from Game class
            base.ListPlayers();
        }

        public void WalkAway(Player p)
        {
            throw new System.NotImplementedException();
        }
    }
}