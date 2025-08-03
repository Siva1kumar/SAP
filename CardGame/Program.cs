using System;
using System.Collections.Generic;

namespace CardGame
{
    /// <summary>
    /// Main class for the card game implementation.
    /// </summary>
    class Program
    {
        private readonly Player player1;
        private readonly Player player2;
        private readonly List<Card> tieCards;
        private bool gameOver;

        /// <summary>
        /// Creates a new card game with two players.
        /// </summary>
        public Program()
        {
            player1 = new Player("Player 1");
            player2 = new Player("Player 2");
            tieCards = new List<Card>();
            gameOver = false;
            
            // Create and shuffle the deck
            Deck deck = new Deck();
            deck.Shuffle();
            
            // Deal 20 cards to each player
            player1.AddToDrawPile(deck.Deal(20));
            player2.AddToDrawPile(deck.Deal(20));
        }

        /// <summary>
        /// Plays the entire game until a winner is determined.
        /// </summary>
        public void PlayGame()
        {
            while (!gameOver)
            {
                PlayTurn();
            }
        }

        /// <summary>
        /// Plays a single turn of the game.
        /// </summary>
        public void PlayTurn()
        {
            // Check if game is already over
            if (player1.HasNoCards)
            {
                Console.WriteLine($"{player2.Name} wins the game!");
                gameOver = true;
                return;
            }
            else if (player2.HasNoCards)
            {
                Console.WriteLine($"{player1.Name} wins the game!");
                gameOver = true;
                return;
            }

            // Draw cards
            Card card1 = player1.DrawCard();
            Card card2 = player2.DrawCard();

            // Display the drawn cards
            Console.WriteLine($"{player1.Name} ({player1.TotalCards} cards): {card1}");
            Console.WriteLine($"{player2.Name} ({player2.TotalCards} cards): {card2}");

            // Create a list of the played cards
            List<Card> roundCards = new List<Card>();
            roundCards.Add(card1);
            roundCards.Add(card2);
            
            // Add any cards from previous ties
            roundCards.AddRange(tieCards);
            tieCards.Clear();

            // Compare cards and determine the winner
            if (card1 != null && card2 != null)
            {
                if (card1.Value > card2.Value)
                {
                    player1.AddToDiscardPile(roundCards);
                    Console.WriteLine($"{player1.Name} wins this round");
                }
                else if (card2.Value > card1.Value)
                {
                    player2.AddToDiscardPile(roundCards);
                    Console.WriteLine($"{player2.Name} wins this round");
                }
                else
                {
                    // It's a tie - save cards for the next round
                    tieCards.AddRange(roundCards);
                    Console.WriteLine("No winner in this round");
                }
            }
            else
            {
                // One player has no cards left
                gameOver = true;
                if (card1 == null)
                {
                    Console.WriteLine($"{player2.Name} wins the game!");
                }
                else
                {
                    Console.WriteLine($"{player1.Name} wins the game!");
                }
            }
            
            Console.WriteLine();
        }

        /// <summary>
        /// Main method to start the game.
        /// </summary>
        static void Main(string[] args)
        {
            Console.WriteLine("Starting Card Game...\n");
            Program game = new Program();
            game.PlayGame();
            
            // Keep console window open until a key is pressed
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
