using System;
using System.Collections.Generic;
using System.Linq;

namespace RummyOptimizer
{
    class TestDebug
    {
        public static void DebugHand3()
        {
            Console.WriteLine("\n=== DEBUG: Hand 3 Analysis ===\n");
            
            // This is the hand where Greedy beats Optimal
            var hand = new List<Card>
            {
                new Card(Suit.Hearts, Rank.Ace),
                new Card(Suit.Hearts, Rank.Two),
                new Card(Suit.Hearts, Rank.Eight),
                new Card(Suit.Diamonds, Rank.Two),
                new Card(Suit.Clubs, Rank.Two),
                new Card(Suit.Clubs, Rank.Five),
                new Card(Suit.Clubs, Rank.King),
                new Card(Suit.Spades, Rank.Two),
                new Card(Suit.Spades, Rank.Four),
                new Card(Suit.Spades, Rank.Five),
                new Card(Suit.Spades, Rank.Six),
                new Card(Suit.Spades, Rank.Jack),
                new Card(Suit.Spades, Rank.King)
            };

            HandUtils.DisplayHand(hand, "Test Hand 3");

            // Find all melds
            var detector = new MeldDetector();
            var allMelds = detector.FindAllMelds(hand);

            Console.WriteLine($"\nAll possible melds found: {allMelds.Count}");
            for (int i = 0; i < allMelds.Count; i++)
            {
                var meld = allMelds[i];
                Console.WriteLine($"  {i}: {meld}");
            }

            // Test specific combinations manually
            Console.WriteLine("\n--- Testing Specific Combinations ---");

            // Combination 1: Just the sequence
            TestCombination("Just sequence 4♠-5♠-6♠", hand, new[] { 
                allMelds.First(m => m.Type == MeldType.Sequence && 
                                   m.Cards.Any(c => c.Rank == Rank.Four && c.Suit == Suit.Spades))
            });

            // Combination 2: Just the 4-card set
            var fourCardSet = allMelds.FirstOrDefault(m => m.Type == MeldType.Set && m.Count == 4);
            if (fourCardSet != null)
            {
                TestCombination("Just 4-card set of 2s", hand, new[] { fourCardSet });
            }

            // Combination 3: Both together
            if (fourCardSet != null)
            {
                var sequence = allMelds.First(m => m.Type == MeldType.Sequence && 
                                                  m.Cards.Any(c => c.Rank == Rank.Four && c.Suit == Suit.Spades));
                TestCombination("Set of 2s + Sequence 4♠-5♠-6♠", hand, new[] { fourCardSet, sequence });
            }

            // Now run both evaluators
            Console.WriteLine("\n--- Evaluator Results ---");
            var greedy = new GreedyEvaluator();
            var optimal = new OptimalEvaluator();
            optimal.DebugMode = true; // Enable debug output

            var greedyResult = greedy.Evaluate(hand);
            greedyResult.Display();

            Console.WriteLine("\n--- OPTIMAL ALGORITHM TRACE ---");
            var optimalResult = optimal.Evaluate(hand);
            optimalResult.Display();
            optimal.DisplayStatistics();
        }

        private static void TestCombination(string name, List<Card> hand, Meld[] melds)
        {
            Console.WriteLine($"\n{name}:");
            var usedCards = new HashSet<Card>();
            
            foreach (var meld in melds)
            {
                Console.WriteLine($"  + {meld}");
                foreach (var card in meld.Cards)
                {
                    usedCards.Add(card);
                }
            }

            var deadwood = hand.Where(c => !usedCards.Contains(c)).ToList();
            int deadwoodPoints = HandUtils.CalculateDeadwood(deadwood);
            
            Console.WriteLine($"  Deadwood: {string.Join(" ", deadwood.OrderBy(c => c))}");
            Console.WriteLine($"  Deadwood Points: {deadwoodPoints}");
        }
    }
}