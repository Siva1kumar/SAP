using System;
using System.Collections.Generic;

namespace CardGame
{
    /// <summary>
    /// Represents a deck of cards for the game.
    /// </summary>
    public class Deck
    {
        private List<Card> cards;
        private Random random;

        /// <summary>
        /// Creates a new deck with 40 cards (4 of each value from 1-10).
        /// </summary>
        public Deck()
        {
            random = new Random();
            Initialize();
        }

        /// <summary>
        /// Creates a new deck with the specified random number generator.
        /// This constructor is primarily used for testing to provide a controlled shuffle.
        /// </summary>
        /// <param name="random">The random number generator to use for shuffling</param>
        public Deck(Random random)
        {
            this.random = random;
            Initialize();
        }

        /// <summary>
        /// Initializes the deck with 40 cards (4 of each value from 1-10).
        /// </summary>
        private void Initialize()
        {
            cards = new List<Card>(40);
            
            // Add 4 cards of each value from 1 to 10
            for (int value = 1; value <= 10; value++)
            {
                for (int i = 0; i < 4; i++)
                {
                    cards.Add(new Card(value));
                }
            }
        }

        /// <summary>
        /// Shuffles the deck using the Fisher-Yates algorithm.
        /// </summary>
        public void Shuffle()
        {
            int n = cards.Count;
            while (n > 1)
            {
                n--;
                int k = random.Next(n + 1);
                Card temp = cards[k];
                cards[k] = cards[n];
                cards[n] = temp;
            }
        }

        /// <summary>
        /// Deals the specified number of cards from the top of the deck.
        /// </summary>
        /// <param name="count">The number of cards to deal</param>
        /// <returns>A list containing the dealt cards</returns>
        /// <exception cref="InvalidOperationException">Thrown if there are not enough cards in the deck</exception>
        public List<Card> Deal(int count)
        {
            if (count > cards.Count)
            {
                throw new InvalidOperationException("Not enough cards in the deck");
            }

            List<Card> dealtCards = new List<Card>(count);
            for (int i = 0; i < count; i++)
            {
                Card card = cards[0];
                cards.RemoveAt(0);
                dealtCards.Add(card);
            }
            
            return dealtCards;
        }

        /// <summary>
        /// Gets the number of cards remaining in the deck.
        /// </summary>
        public int Count => cards.Count;

        /// <summary>
        /// Checks if the deck is empty.
        /// </summary>
        public bool IsEmpty => cards.Count == 0;
    }
}
