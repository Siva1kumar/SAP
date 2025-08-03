using System;

namespace CardGame
{
    /// <summary>
    /// Represents a card in the game with a numeric value.
    /// </summary>
    public class Card
    {
        /// <summary>
        /// Gets the value of the card.
        /// </summary>
        public int Value { get; }

        /// <summary>
        /// Creates a new card with the specified value.
        /// </summary>
        /// <param name="value">The numeric value of the card (1-10)</param>
        public Card(int value)
        {
            if (value < 1 || value > 10)
            {
                throw new ArgumentException("Card value must be between 1 and 10");
            }
            Value = value;
        }

        /// <summary>
        /// Returns a string representation of the card.
        /// </summary>
        public override string ToString()
        {
            return Value.ToString();
        }
    }
}
