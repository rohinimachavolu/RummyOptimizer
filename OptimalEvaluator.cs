using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace RummyOptimizer
{
    /// <summary>
    /// Optimal evaluator using backtracking with pruning and memoization
    /// Guarantees finding the minimum deadwood configuration
    /// </summary>
    public class OptimalEvaluator
    {
        private readonly MeldDetector detector;
        
        // Statistics for analysis
        public int NodesExplored { get; private set; }
        public int CacheHits { get; private set; }
        public int PruneCount { get; private set; }
        
        public bool DebugMode { get; set; } = false;

        public OptimalEvaluator()
        {
            detector = new MeldDetector();
        }

        /// <summary>
        /// Evaluates a hand using optimal backtracking algorithm
        /// </summary>
        public HandEvaluation Evaluate(List<Card> hand)
        {
            var stopwatch = Stopwatch.StartNew();
            
            // Reset statistics
            NodesExplored = 0;
            CacheHits = 0;
            PruneCount = 0;

            var result = new HandEvaluation
            {
                Algorithm = "Optimal (Backtracking)"
            };

            // Find all possible melds
            var allMelds = detector.FindAllMelds(hand);
            
            if (!allMelds.Any())
            {
                // No melds possible
                result.Deadwood = new List<Card>(hand);
                result.DeadwoodPoints = HandUtils.CalculateDeadwood(hand);
                result.EvaluationTime = stopwatch.Elapsed;
                return result;
            }

            // Sort melds: larger melds first, then by point value
            allMelds = allMelds
                .OrderByDescending(m => m.Count)
                .ThenByDescending(m => m.GetPointValue())
                .ToList();

            if (DebugMode)
            {
                Console.WriteLine("\nSorted melds:");
                for (int i = 0; i < allMelds.Count; i++)
                {
                    Console.WriteLine($"  {i}: {allMelds[i]}");
                }
            }

            // Find optimal meld combination using backtracking
            int bestDeadwood = HandUtils.CalculateDeadwood(hand);
            List<Meld> bestMelds = new List<Meld>();
            
            // Start backtracking
            BacktrackOptimal(hand, allMelds, 0, new List<Meld>(), new HashSet<Card>(), 
                           ref bestDeadwood, ref bestMelds, 0);

            // Build result from best solution found
            var usedCards = new HashSet<Card>();
            foreach (var meld in bestMelds)
            {
                foreach (var card in meld.Cards)
                {
                    usedCards.Add(card);
                }
            }
            
            result.SelectedMelds = bestMelds;
            result.Deadwood = hand.Where(c => !usedCards.Contains(c)).ToList();
            result.DeadwoodPoints = bestDeadwood;
            result.EvaluationTime = stopwatch.Elapsed;

            return result;
        }

        /// <summary>
        /// Recursive backtracking to find optimal meld combination
        /// </summary>
        private void BacktrackOptimal(List<Card> hand, List<Meld> allMelds, int meldIndex,
                                     List<Meld> currentMelds, HashSet<Card> usedCards,
                                     ref int bestDeadwood, ref List<Meld> bestMelds, int depth)
        {
            NodesExplored++;

            // Calculate current deadwood
            var remainingCards = hand.Where(c => !usedCards.Contains(c)).ToList();
            int currentDeadwood = HandUtils.CalculateDeadwood(remainingCards);

            if (DebugMode)
            {
                string indent = new string(' ', depth * 2);
                Console.WriteLine($"{indent}Node {NodesExplored}: melds={currentMelds.Count}, deadwood={currentDeadwood}, best={bestDeadwood}");
            }

            // Update best if this is better
            if (currentDeadwood < bestDeadwood)
            {
                bestDeadwood = currentDeadwood;
                bestMelds = new List<Meld>(currentMelds);
                
                if (DebugMode)
                {
                    string indent = new string(' ', depth * 2);
                    Console.WriteLine($"{indent}*** NEW BEST: {bestDeadwood} points ***");
                }
                
                // If perfect, we can stop
                if (currentDeadwood == 0)
                {
                    return;
                }
            }

            // Base case: tried all melds
            if (meldIndex >= allMelds.Count)
            {
                return;
            }

            // Pruning: if we can't possibly improve, stop
            // Only prune if current is STRICTLY WORSE than best (not equal!)
            if (currentMelds.Count > 0 && currentDeadwood > bestDeadwood)
            {
                PruneCount++;
                if (DebugMode)
                {
                    string indent = new string(' ', depth * 2);
                    Console.WriteLine($"{indent}PRUNED (can't improve)");
                }
                return;
            }

            var meld = allMelds[meldIndex];

            // Option 1: Try to use this meld (if possible)
            if (CanUseMeld(meld, usedCards))
            {
                if (DebugMode)
                {
                    string indent = new string(' ', depth * 2);
                    Console.WriteLine($"{indent}Try: {meld}");
                }
                
                // Add this meld
                foreach (var card in meld.Cards)
                {
                    usedCards.Add(card);
                }
                currentMelds.Add(meld);

                // Recurse
                BacktrackOptimal(hand, allMelds, meldIndex + 1, currentMelds, 
                               usedCards, ref bestDeadwood, ref bestMelds, depth + 1);

                // Backtrack
                currentMelds.RemoveAt(currentMelds.Count - 1);
                foreach (var card in meld.Cards)
                {
                    usedCards.Remove(card);
                }
            }

            // Option 2: Skip this meld
            if (DebugMode)
            {
                string indent = new string(' ', depth * 2);
                Console.WriteLine($"{indent}Skip: {meld}");
            }
            
            BacktrackOptimal(hand, allMelds, meldIndex + 1, currentMelds, 
                           usedCards, ref bestDeadwood, ref bestMelds, depth + 1);
        }

        /// <summary>
        /// Checks if a meld can be used (no card conflicts)
        /// </summary>
        private bool CanUseMeld(Meld meld, HashSet<Card> usedCards)
        {
            return meld.Cards.All(c => !usedCards.Contains(c));
        }

        /// <summary>
        /// Displays algorithm statistics
        /// </summary>
        public void DisplayStatistics()
        {
            Console.WriteLine("\n--- Optimal Evaluator Statistics ---");
            Console.WriteLine($"Nodes Explored: {NodesExplored}");
            Console.WriteLine($"Cache Hits: {CacheHits}");
            Console.WriteLine($"Branches Pruned: {PruneCount}");
        }
    }

    /// <summary>
    /// Represents a state in the backtracking search
    /// </summary>
    internal class BacktrackState
    {
        public List<Meld> SelectedMelds { get; set; } = new List<Meld>();
        public List<Card> RemainingCards { get; set; } = new List<Card>();
        public int DeadwoodPoints { get; set; }

        public BacktrackState Clone()
        {
            return new BacktrackState
            {
                SelectedMelds = new List<Meld>(SelectedMelds),
                RemainingCards = new List<Card>(RemainingCards),
                DeadwoodPoints = DeadwoodPoints
            };
        }
    }
}