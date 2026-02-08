using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace RummyOptimizer
{
    /// <summary>
    /// Greedy heuristic evaluator - fast but may not find optimal solution
    /// Strategy: Pick longest non-overlapping melds first
    /// </summary>
    public class GreedyEvaluator
    {
        private readonly MeldDetector detector;

        public GreedyEvaluator()
        {
            detector = new MeldDetector();
        }

        /// <summary>
        /// Evaluates a hand using greedy strategy
        /// </summary>
        public HandEvaluation Evaluate(List<Card> hand)
        {
            var stopwatch = Stopwatch.StartNew();
            
            var result = new HandEvaluation
            {
                Algorithm = "Greedy"
            };

            // Find all possible melds
            var allMelds = detector.FindAllMelds(hand);
            
            if (!allMelds.Any())
            {
                // No melds possible, all cards are deadwood
                result.Deadwood = new List<Card>(hand);
                result.DeadwoodPoints = HandUtils.CalculateDeadwood(hand);
                result.EvaluationTime = stopwatch.Elapsed;
                return result;
            }

            // Greedy selection: pick longest melds first, avoid overlaps
            var selectedMelds = SelectMeldsGreedily(allMelds);
            
            // Calculate remaining deadwood
            var usedCards = new HashSet<Card>();
            foreach (var meld in selectedMelds)
            {
                foreach (var card in meld.Cards)
                {
                    usedCards.Add(card);
                }
            }
            
            var deadwood = hand.Where(c => !usedCards.Contains(c)).ToList();
            
            result.SelectedMelds = selectedMelds;
            result.Deadwood = deadwood;
            result.DeadwoodPoints = HandUtils.CalculateDeadwood(deadwood);
            result.EvaluationTime = stopwatch.Elapsed;
            
            return result;
        }

        /// <summary>
        /// Greedily selects melds: prioritize longer melds, avoid overlaps
        /// </summary>
        private List<Meld> SelectMeldsGreedily(List<Meld> allMelds)
        {
            var selected = new List<Meld>();
            var usedCards = new HashSet<Card>();
            
            // Sort melds by length (descending), then by point value (descending)
            var sortedMelds = allMelds
                .OrderByDescending(m => m.Count)
                .ThenByDescending(m => m.GetPointValue())
                .ToList();

            foreach (var meld in sortedMelds)
            {
                // Check if this meld overlaps with already selected melds
                bool overlaps = meld.Cards.Any(c => usedCards.Contains(c));
                
                if (!overlaps)
                {
                    // Select this meld
                    selected.Add(meld);
                    
                    // Mark cards as used
                    foreach (var card in meld.Cards)
                    {
                        usedCards.Add(card);
                    }
                }
            }

            return selected;
        }
    }
}