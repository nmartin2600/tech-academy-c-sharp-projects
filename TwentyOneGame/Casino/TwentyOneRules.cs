using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Casino.TwentyOne
{
    internal class TwentyOneRules
    {
        private static Dictionary<Face, int> _cardValues =
            new Dictionary<Face, int>()
            {
                [Face.Two] = 2,
                [Face.Three] = 3,
                [Face.Four] = 4,
                [Face.Five] = 5,
                [Face.Six] = 6,
                [Face.Seven] = 7,
                [Face.Eight] = 8,
                [Face.Nine] = 9,
                [Face.Ten] = 10,
                [Face.Jack] = 10,
                [Face.Queen] = 10,
                [Face.King] = 10,
                [Face.Ace] = 1
            };

        private static int[] GetAllPossibleHandValues(List<Card> hand)
        {
            // Count the number of cards in the hand that are Ace and store as int
            int aceCount = hand.Count(card => card.Face == Face.Ace);

            // If the hand is made of an Ace and another card, it has two
            // possible values:
            // - One Ace with value of 1
            // - One Ace with value of 11

            // If the hand is made of two Aces and another card, it has three
            // possible values:
            // - One Ace with value of 1 and the other 11
            // - Two Aces each with value of 1
            // - Two Aces each with value of 11 (busted as hand goes over 21)

            // Create int array to store possible values of the hand
            // Add 1 to aceCount in case there are no Aces
            int[] result = new int[aceCount + 1];
            // Get the sum of card values in the hand
            int value = hand.Sum(card => _cardValues[card.Face]);
            // Assign first index of array to sum value
            result[0] = value;

            // If there are no Ace cards, return the result
            if (result.Length == 1) { return result; }

            // If there are Ace cards, loop amount of times equal to length of result
            // Starting from index = 1
            for (int i = 1; i < result.Length; i++)
            {
                // Add result of i * 10 to value and assign to index at i
                value += (i * 10);
                result[i] = value;
            }

            return result;
        }

        public static bool CheckForBlackJack(List<Card> hand)
        {
            int[] possibleValues = GetAllPossibleHandValues(hand);
            int value = possibleValues.Max();

            if (value == 21) { return true; }
            else { return false; }
        }

        public static bool IsBusted(List<Card> hand)
        {
            int value = GetAllPossibleHandValues(hand).Min();
            if (value > 21) { return true; }
            else { return false; }
        }

        public static bool ShouldDealerStay(List<Card> hand)
        {
            int[] possibleHandValues = GetAllPossibleHandValues(hand);

            foreach(int value in possibleHandValues)
            {
                if (value > 16 || value < 22)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool? CompareHands(List<Card> playerHand, List<Card> dealerHand)
        {
            int[] playerResults = GetAllPossibleHandValues(playerHand);
            int[] dealerResults = GetAllPossibleHandValues(dealerHand);
            int playerScore = playerResults.Where(score => score < 22).Max();
            int dealerScore = playerResults.Where(score => score < 22).Max();

            if (playerScore > dealerScore) { return true; }
            else if (playerScore < dealerScore) { return false; }
            else { return null; }
        }
    }
}
