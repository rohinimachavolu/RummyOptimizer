using System;
using System.Collections.Generic;
using System.Linq;

namespace RummyOptimizer
{
    /// <summary>
    /// Utility methods for hand visualization and analysis
    /// </summary>
    public static class HandUtils
    {
        /// <summary>
        /// Displays a hand grouped by suit in a readable format
        /// </summary>
        public static void DisplayHand(List<Card> hand, string title = "Hand")
        {
            Console.WriteLine($"\n{title}:");
            Console.WriteLine(new string('=', 50));
            
            var sortedHand = hand.OrderBy(c => c).ToList();
            
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                var suitCards = sortedHand.Where(c => c.Suit == suit).ToList();
                if (suitCards.Any())
                {
                    string suitName = suit.ToString().PadRight(10);
                    string cards = string.Join(" ", suitCards.Select(c => c.ToString().PadRight(3)));
                    Console.WriteLine($"  {suitName}: {cards}");
                }
            }
            
            int totalPoints = sortedHand.Sum(c => c.GetPointValue());
            Console.WriteLine($"\n  Total deadwood points: {totalPoints}");
            Console.WriteLine(new string('=', 50));
        }

        /// <summary>
        /// Displays a hand in compact single-line format
        /// </summary>
        public static void DisplayHandCompact(List<Card> hand)
        {
            var sorted = hand.OrderBy(c => c).ToList();
            Console.WriteLine(string.Join(" ", sorted.Select(c => c.ToString())));
        }

        /// <summary>
        /// Groups cards by rank (useful for detecting sets)
        /// </summary>
        public static Dictionary<Rank, List<Card>> GroupByRank(List<Card> hand)
        {
            return hand.GroupBy(c => c.Rank)
                      .ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// Groups cards by suit (useful for detecting sequences)
        /// </summary>
        public static Dictionary<Suit, List<Card>> GroupBySuit(List<Card> hand)
        {
            return hand.GroupBy(c => c.Suit)
                      .ToDictionary(g => g.Key, g => g.OrderBy(c => c.Rank).ToList());
        }

        /// <summary>
        /// Calculates total deadwood points for a hand
        /// </summary>
        public static int CalculateDeadwood(List<Card> cards)
        {
            return cards.Sum(c => c.GetPointValue());
        }

        /// <summary>
        /// Creates a visual separator
        /// </summary>
        public static void PrintSeparator(char character = '-', int length = 60)
        {
            Console.WriteLine(new string(character, length));
        }
    }
}