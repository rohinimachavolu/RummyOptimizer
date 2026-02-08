using System;

namespace RummyOptimizer
{
    /// <summary>
    /// Represents a playing card with suit and rank
    /// </summary>
    public class Card : IEquatable<Card>, IComparable<Card>
    {
        public Suit Suit { get; }
        public Rank Rank { get; }

        public Card(Suit suit, Rank rank)
        {
            Suit = suit;
            Rank = rank;
        }

        /// <summary>
        /// Gets the point value for deadwood calculation
        /// Face cards = 10, Ace = 1, others = face value
        /// </summary>
        public int GetPointValue()
        {
            return Rank switch
            {
                Rank.Ace => 1,
                Rank.Two => 2,
                Rank.Three => 3,
                Rank.Four => 4,
                Rank.Five => 5,
                Rank.Six => 6,
                Rank.Seven => 7,
                Rank.Eight => 8,
                Rank.Nine => 9,
                Rank.Ten or Rank.Jack or Rank.Queen or Rank.King => 10,
                _ => 0
            };
        }

        /// <summary>
        /// Gets numeric rank value for comparison (Ace=1, King=13)
        /// </summary>
        public int GetRankValue()
        {
            return (int)Rank;
        }

        // Equality comparison (for detecting duplicates and sets)
        public bool Equals(Card? other)
        {
            if (other is null) return false;
            return Suit == other.Suit && Rank == other.Rank;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Card);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Suit, Rank);
        }

        // Comparison for sorting: first by suit, then by rank
        public int CompareTo(Card? other)
        {
            if (other is null) return 1;
            
            int suitComparison = Suit.CompareTo(other.Suit);
            if (suitComparison != 0)
                return suitComparison;
            
            return Rank.CompareTo(other.Rank);
        }

        public override string ToString()
        {
            return $"{GetRankSymbol()}{GetSuitSymbol()}";
        }

        private string GetRankSymbol()
        {
            return Rank switch
            {
                Rank.Ace => "A",
                Rank.Two => "2",
                Rank.Three => "3",
                Rank.Four => "4",
                Rank.Five => "5",
                Rank.Six => "6",
                Rank.Seven => "7",
                Rank.Eight => "8",
                Rank.Nine => "9",
                Rank.Ten => "10",
                Rank.Jack => "J",
                Rank.Queen => "Q",
                Rank.King => "K",
                _ => "?"
            };
        }

        private string GetSuitSymbol()
        {
            return Suit switch
            {
                Suit.Hearts => "♥",
                Suit.Diamonds => "♦",
                Suit.Clubs => "♣",
                Suit.Spades => "♠",
                _ => "?"
            };
        }

        public static bool operator ==(Card? left, Card? right)
        {
            if (left is null) return right is null;
            return left.Equals(right);
        }

        public static bool operator !=(Card? left, Card? right)
        {
            return !(left == right);
        }
    }

    /// <summary>
    /// Card suits
    /// </summary>
    public enum Suit
    {
        Hearts = 0,
        Diamonds = 1,
        Clubs = 2,
        Spades = 3
    }

    /// <summary>
    /// Card ranks with numeric values for easy comparison
    /// </summary>
    public enum Rank
    {
        Ace = 1,
        Two = 2,
        Three = 3,
        Four = 4,
        Five = 5,
        Six = 6,
        Seven = 7,
        Eight = 8,
        Nine = 9,
        Ten = 10,
        Jack = 11,
        Queen = 12,
        King = 13
    }
}