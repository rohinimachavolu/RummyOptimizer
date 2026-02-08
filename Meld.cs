using System;
using System.Collections.Generic;
using System.Linq;

namespace RummyOptimizer
{
    /// <summary>
    /// Base class for all melds (groups of cards that form valid combinations)
    /// </summary>
    public abstract class Meld
    {
        public List<Card> Cards { get; protected set; }
        public abstract MeldType Type { get; }

        protected Meld(List<Card> cards)
        {
            Cards = new List<Card>(cards);
        }

        /// <summary>
        /// Gets the total point value of cards in this meld
        /// </summary>
        public int GetPointValue()
        {
            return Cards.Sum(c => c.GetPointValue());
        }

        /// <summary>
        /// Checks if this meld is valid according to Rummy rules
        /// </summary>
        public abstract bool IsValid();

        /// <summary>
        /// Gets the number of cards in this meld
        /// </summary>
        public int Count => Cards.Count;

        public override string ToString()
        {
            return $"{Type}: [{string.Join(", ", Cards)}]";
        }
    }

    /// <summary>
    /// Represents a sequence: 3+ consecutive cards of the same suit
    /// Example: 5♥ 6♥ 7♥ or 10♠ J♠ Q♠ K♠
    /// </summary>
    public class Sequence : Meld
    {
        public override MeldType Type => MeldType.Sequence;

        public Sequence(List<Card> cards) : base(cards)
        {
        }

        public override bool IsValid()
        {
            // Must have at least 3 cards
            if (Cards.Count < 3)
                return false;

            // All cards must be same suit
            var suit = Cards[0].Suit;
            if (Cards.Any(c => c.Suit != suit))
                return false;

            // Sort by rank to check consecutiveness
            var sorted = Cards.OrderBy(c => c.GetRankValue()).ToList();

            // Check for consecutive ranks
            for (int i = 1; i < sorted.Count; i++)
            {
                int currentRank = sorted[i].GetRankValue();
                int previousRank = sorted[i - 1].GetRankValue();

                if (currentRank != previousRank + 1)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Creates a sequence from cards (returns null if invalid)
        /// </summary>
        public static Sequence? TryCreate(List<Card> cards)
        {
            var sequence = new Sequence(cards);
            return sequence.IsValid() ? sequence : null;
        }
    }

    /// <summary>
    /// Represents a set: 3 or 4 cards of the same rank but different suits
    /// Example: 7♥ 7♦ 7♠ or K♥ K♦ K♣ K♠
    /// </summary>
    public class Set : Meld
    {
        public override MeldType Type => MeldType.Set;

        public Set(List<Card> cards) : base(cards)
        {
        }

        public override bool IsValid()
        {
            // Must have 3 or 4 cards (can't have more than 4 in single deck)
            if (Cards.Count < 3 || Cards.Count > 4)
                return false;

            // All cards must have the same rank
            var rank = Cards[0].Rank;
            if (Cards.Any(c => c.Rank != rank))
                return false;

            // All cards must have different suits (no duplicates)
            var suits = Cards.Select(c => c.Suit).ToHashSet();
            if (suits.Count != Cards.Count)
                return false;

            return true;
        }

        /// <summary>
        /// Creates a set from cards (returns null if invalid)
        /// </summary>
        public static Set? TryCreate(List<Card> cards)
        {
            var set = new Set(cards);
            return set.IsValid() ? set : null;
        }
    }

    /// <summary>
    /// Type of meld
    /// </summary>
    public enum MeldType
    {
        Sequence,  // Run of consecutive cards in same suit
        Set        // Group of same rank, different suits
    }
}