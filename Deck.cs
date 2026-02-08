using System;
using System.Collections.Generic;
using System.Linq;

namespace RummyOptimizer
{
    /// <summary>
    /// Represents a deck of 52 playing cards with shuffle and deal functionality
    /// </summary>
    public class Deck
    {
        private List<Card> cards;
        private Random random;
        private int currentIndex;

        public Deck(int? seed = null)
        {
            random = seed.HasValue ? new Random(seed.Value) : new Random();
            InitializeDeck();
        }

        /// <summary>
        /// Creates a standard 52-card deck
        /// </summary>
        private void InitializeDeck()
        {
            cards = new List<Card>(52);
            
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    cards.Add(new Card(suit, rank));
                }
            }
            
            currentIndex = 0;
        }

        /// <summary>
        /// Shuffles the deck using Fisher-Yates algorithm
        /// </summary>
        public void Shuffle()
        {
            int n = cards.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                // Swap
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }
            currentIndex = 0;
        }

        /// <summary>
        /// Deals a specified number of cards from the deck
        /// </summary>
        /// <param name="count">Number of cards to deal</param>
        /// <returns>List of dealt cards</returns>
        public List<Card> DealCards(int count)
        {
            if (currentIndex + count > cards.Count)
            {
                throw new InvalidOperationException(
                    $"Not enough cards remaining. Requested: {count}, Available: {cards.Count - currentIndex}");
            }

            var dealtCards = cards.GetRange(currentIndex, count);
            currentIndex += count;
            return dealtCards;
        }

        /// <summary>
        /// Deals a standard 13-card Rummy hand
        /// </summary>
        /// <returns>A hand of 13 cards</returns>
        public List<Card> DealRummyHand()
        {
            return DealCards(13);
        }

        /// <summary>
        /// Resets the deck to original state and shuffles
        /// </summary>
        public void Reset()
        {
            InitializeDeck();
            Shuffle();
        }

        /// <summary>
        /// Gets the number of cards remaining in the deck
        /// </summary>
        public int RemainingCards => cards.Count - currentIndex;

        /// <summary>
        /// Gets the total number of cards in the deck
        /// </summary>
        public int TotalCards => cards.Count;

        public override string ToString()
        {
            return $"Deck: {RemainingCards}/{TotalCards} cards remaining";
        }
    }
}