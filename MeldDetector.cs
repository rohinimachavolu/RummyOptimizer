using System;
using System.Collections.Generic;
using System.Linq;

namespace RummyOptimizer
{
    /// <summary>
    /// Detects all possible valid melds (sequences and sets) in a hand
    /// </summary>
    public class MeldDetector
    {
        /// <summary>
        /// Finds all valid melds in the given hand
        /// </summary>
        public List<Meld> FindAllMelds(List<Card> hand)
        {
            var allMelds = new List<Meld>();

            // Find all sequences
            var sequences = FindAllSequences(hand);
            allMelds.AddRange(sequences);

            // Find all sets
            var sets = FindAllSets(hand);
            allMelds.AddRange(sets);

            return allMelds;
        }

        /// <summary>
        /// Finds all valid sequences in the hand
        /// </summary>
        private List<Sequence> FindAllSequences(List<Card> hand)
        {
            var sequences = new List<Sequence>();

            // Group cards by suit
            var cardsBySuit = HandUtils.GroupBySuit(hand);

            // For each suit, find all possible sequences
            foreach (var suitGroup in cardsBySuit.Values)
            {
                if (suitGroup.Count < 3)
                    continue; // Need at least 3 cards for a sequence

                // Sort by rank
                var sorted = suitGroup.OrderBy(c => c.GetRankValue()).ToList();

                // Find sequences of length 3, 4, 5, etc.
                for (int length = 3; length <= sorted.Count; length++)
                {
                    sequences.AddRange(FindSequencesOfLength(sorted, length));
                }
            }

            return sequences;
        }

        /// <summary>
        /// Finds all sequences of a specific length from sorted cards of same suit
        /// </summary>
        private List<Sequence> FindSequencesOfLength(List<Card> sortedCards, int length)
        {
            var sequences = new List<Sequence>();

            for (int start = 0; start <= sortedCards.Count - length; start++)
            {
                var potentialSequence = sortedCards.GetRange(start, length);

                // Check if these cards form a consecutive sequence
                bool isConsecutive = true;
                for (int i = 1; i < potentialSequence.Count; i++)
                {
                    int currentRank = potentialSequence[i].GetRankValue();
                    int previousRank = potentialSequence[i - 1].GetRankValue();

                    if (currentRank != previousRank + 1)
                    {
                        isConsecutive = false;
                        break;
                    }
                }

                if (isConsecutive)
                {
                    var sequence = Sequence.TryCreate(potentialSequence);
                    if (sequence != null)
                    {
                        sequences.Add(sequence);
                    }
                }
            }

            return sequences;
        }

        /// <summary>
        /// Finds all valid sets in the hand
        /// </summary>
        private List<Set> FindAllSets(List<Card> hand)
        {
            var sets = new List<Set>();

            // Group cards by rank
            var cardsByRank = HandUtils.GroupByRank(hand);

            // For each rank, check if we can form sets
            foreach (var rankGroup in cardsByRank.Values)
            {
                if (rankGroup.Count < 3)
                    continue; // Need at least 3 cards for a set

                // Try sets of size 3 and 4
                if (rankGroup.Count >= 3)
                {
                    // Try all combinations of 3 cards
                    var threeCardCombos = GetCombinations(rankGroup, 3);
                    foreach (var combo in threeCardCombos)
                    {
                        var set = Set.TryCreate(combo);
                        if (set != null)
                        {
                            sets.Add(set);
                        }
                    }
                }

                if (rankGroup.Count == 4)
                {
                    // Try the 4-card set
                    var set = Set.TryCreate(rankGroup);
                    if (set != null)
                    {
                        sets.Add(set);
                    }
                }
            }

            return sets;
        }

        /// <summary>
        /// Generates all combinations of specified size from a list
        /// </summary>
        private List<List<Card>> GetCombinations(List<Card> cards, int size)
        {
            var result = new List<List<Card>>();
            
            if (size == 0 || size > cards.Count)
                return result;

            if (size == cards.Count)
            {
                result.Add(new List<Card>(cards));
                return result;
            }

            // Recursive combination generation
            GetCombinationsHelper(cards, size, 0, new List<Card>(), result);
            
            return result;
        }

        private void GetCombinationsHelper(List<Card> cards, int size, int start, 
                                          List<Card> current, List<List<Card>> result)
        {
            if (current.Count == size)
            {
                result.Add(new List<Card>(current));
                return;
            }

            for (int i = start; i < cards.Count; i++)
            {
                current.Add(cards[i]);
                GetCombinationsHelper(cards, size, i + 1, current, result);
                current.RemoveAt(current.Count - 1);
            }
        }

        /// <summary>
        /// Checks if two melds overlap (share any cards)
        /// </summary>
        public bool MeldsOverlap(Meld meld1, Meld meld2)
        {
            return meld1.Cards.Any(c1 => meld2.Cards.Any(c2 => c1 == c2));
        }

        /// <summary>
        /// Gets statistics about detected melds
        /// </summary>
        public MeldStatistics GetStatistics(List<Meld> melds)
        {
            return new MeldStatistics
            {
                TotalMelds = melds.Count,
                SequenceCount = melds.Count(m => m.Type == MeldType.Sequence),
                SetCount = melds.Count(m => m.Type == MeldType.Set),
                ThreeCardMelds = melds.Count(m => m.Count == 3),
                FourCardMelds = melds.Count(m => m.Count == 4),
                FiveCardMelds = melds.Count(m => m.Count == 5),
                LongestMeld = melds.Any() ? melds.Max(m => m.Count) : 0
            };
        }
    }

    /// <summary>
    /// Statistics about detected melds
    /// </summary>
    public class MeldStatistics
    {
        public int TotalMelds { get; set; }
        public int SequenceCount { get; set; }
        public int SetCount { get; set; }
        public int ThreeCardMelds { get; set; }
        public int FourCardMelds { get; set; }
        public int FiveCardMelds { get; set; }
        public int LongestMeld { get; set; }

        public override string ToString()
        {
            return $"Total: {TotalMelds}, Sequences: {SequenceCount}, Sets: {SetCount}, " +
                   $"Longest: {LongestMeld} cards";
        }
    }
}