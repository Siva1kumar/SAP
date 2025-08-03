using System;
using System.Collections.Generic;

namespace CardGame
{
    /// <summary>
    /// Represents a player in the card game.
    /// </summary>
    public class Player
    {
        private readonly string name;
        private readonly List<Card> drawPile;
        private readonly List<Card> discardPile;
        private readonly Random random;

        /// <summary>
        /// Gets the player's name.
        /// </summary>
        public string Name => name;

        /// <summary>
        /// Creates a new player with the given name.
        /// </summary>
        /// <param name="name">The player's name</param>
        public Player(string name)
        {
            this.name = name;
            this.drawPile = new List<Card>();
            this.discardPile = new List<Card>();
            this.random = new Random();
        }

        /// <summary>
        /// Creates a new player with the given name and random number generator.
        /// This constructor is primarily used for testing.
        /// </summary>
        /// <param name="name">The player's name</param>
        /// <param name="random">The random number generator to use for shuffling</param>
        public Player(string name, Random random)
        {
            this.name = name;
            this.drawPile = new List<Card>();
            this.discardPile = new List<Card>();
            this.random = random;
        }

        /// <summary>
        /// Adds cards to the player's draw pile.
        /// </summary>
        /// <param name="cards">The cards to add</param>
        public void AddToDrawPile(List<Card> cards)
        {
            drawPile.AddRange(cards);
        }

        /// <summary>
        /// Adds cards to the player's discard pile.
        /// </summary>
        /// <param name="cards">The cards to add</param>
        public void AddToDiscardPile(List<Card> cards)
        {
            discardPile.AddRange(cards);
        }

        /// <summary>
        /// Draws a card from the draw pile. If the draw pile is empty,
        /// shuffles the discard pile into the draw pile first.
        /// </summary>
        /// <returns>The drawn card, or null if no cards are available</returns>
        public Card DrawCard()
        {
            if (drawPile.Count == 0)
            {
                if (discardPile.Count == 0)
                {
                    return null; // No cards available
                }
                
                // Shuffle discard pile into draw pile
                drawPile.AddRange(discardPile);
                discardPile.Clear();
                
                // Fisher-Yates shuffle
                int n = drawPile.Count;
                while (n > 1)
                {
                    n--;
                    int k = random.Next(n + 1);
                    Card temp = drawPile[k];
                    drawPile[k] = drawPile[n];
                    drawPile[n] = temp;
                }
            }
            
            Card card = drawPile[0];
            drawPile.RemoveAt(0);
            return card;
        }

        /// <summary>
        /// Gets the total number of cards the player has.
        /// </summary>
        /// <returns>The sum of cards in draw pile and discard pile</returns>
        public int TotalCards => drawPile.Count + discardPile.Count;

        /// <summary>
        /// Checks if the player has any cards left.
        /// </summary>
        /// <returns>true if the player has no cards, false otherwise</returns>
        public bool HasNoCards => drawPile.Count == 0 && discardPile.Count == 0;
    }
}
