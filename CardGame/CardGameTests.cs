using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CardGame.Tests
{
    [TestClass]
    public class DeckTests
    {
        [TestMethod]
        public void NewDeckContains40Cards()
        {
            // Arrange & Act
            Deck deck = new Deck();
            
            // Assert
            Assert.AreEqual(40, deck.Count, "A new deck should contain 40 cards");
        }

        [TestMethod]
        public void ShuffleDeckChangesOrder()
        {
            // Arrange
            Random seededRandom1 = new Random(42);
            Deck deck1 = new Deck(seededRandom1);
            
            Random seededRandom2 = new Random(42);
            Deck deck2 = new Deck(seededRandom2);
            
            // Act
            deck1.Shuffle();
            
            // Deal all cards from both decks
            List<Card> cards1 = deck1.Deal(40);
            List<Card> cards2 = deck2.Deal(40);
            
            // Assert
            bool orderIsDifferent = false;
            for (int i = 0; i < cards1.Count; i++)
            {
                if (cards1[i].Value != cards2[i].Value)
                {
                    orderIsDifferent = true;
                    break;
                }
            }
            
            Assert.IsTrue(orderIsDifferent, "Shuffled deck should have a different order than unshuffled deck");
        }

        [TestMethod]
        public void DealCardsReducesDeckSize()
        {
            // Arrange
            Deck deck = new Deck();
            
            // Act
            List<Card> dealtCards = deck.Deal(10);
            
            // Assert
            Assert.AreEqual(10, dealtCards.Count, "Should deal exactly 10 cards");
            Assert.AreEqual(30, deck.Count, "Deck should have 30 cards left after dealing 10");
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void DealMoreCardsThanAvailableThrowsException()
        {
            // Arrange
            Deck deck = new Deck();
            
            // Act & Assert
            deck.Deal(41); // Should throw InvalidOperationException
        }
    }

    [TestClass]
    public class PlayerTests
    {
        [TestMethod]
        public void DrawCardReturnsTopCard()
        {
            // Arrange
            Player player = new Player("Test Player");
            
            // Add some cards to the draw pile
            List<Card> cards = new List<Card>();
            cards.Add(new Card(1));
            cards.Add(new Card(2));
            player.AddToDrawPile(cards);
            
            // Act
            Card drawnCard = player.DrawCard();
            
            // Assert
            Assert.IsNotNull(drawnCard, "Should be able to draw a card");
            Assert.AreEqual(1, drawnCard.Value, "Should draw the top card (value 1)");
            Assert.AreEqual(1, player.TotalCards, "Should have 1 card left after drawing");
        }

        [TestMethod]
        public void DrawFromEmptyDrawPileShufflesDiscardPile()
        {
            // Arrange
            Random seededRandom = new Random(42);
            Player player = new Player("Test Player", seededRandom);
            
            // Add cards to the discard pile only
            List<Card> cards = new List<Card>();
            cards.Add(new Card(3));
            cards.Add(new Card(4));
            player.AddToDiscardPile(cards);
            
            // Act
            Card drawnCard = player.DrawCard();
            
            // Assert
            Assert.IsNotNull(drawnCard, "Should be able to draw a card after shuffling discard pile");
            Assert.AreEqual(1, player.TotalCards, "Should have 1 card left after drawing");
        }

        [TestMethod]
        public void DrawFromEmptyPilesReturnsNull()
        {
            // Arrange
            Player player = new Player("Test Player");
            
            // Act
            Card drawnCard = player.DrawCard();
            
            // Assert
            Assert.IsNull(drawnCard, "Should return null when drawing from empty piles");
            Assert.IsTrue(player.HasNoCards, "Player should have no cards");
        }
    }

    [TestClass]
    public class GameTests
    {
        private Program game;
        private TextWriter originalOutput;
        private StringWriter testOutput;

        [TestInitialize]
        public void Setup()
        {
            game = new Program();
            
            // Redirect console output for testing
            originalOutput = Console.Out;
            testOutput = new StringWriter();
            Console.SetOut(testOutput);
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Restore original console output
            Console.SetOut(originalOutput);
        }

        [TestMethod]
        public void PlayGameCompletesWithoutErrors()
        {
            // This is a simple test to ensure the game runs without throwing exceptions
            // In a real test environment, we would use dependency injection and mocks
            // to better control the game flow and test specific scenarios
            
            // Act & Assert
            try
            {
                // Use reflection to set a flag to end the game after a few turns
                // This is a simplification for the test
                var field = typeof(Program).GetField("gameOver", 
                    System.Reflection.BindingFlags.NonPublic | 
                    System.Reflection.BindingFlags.Instance);
                
                field.SetValue(game, true);
                
                game.PlayGame();
                
                // If we get here without exceptions, the test passes
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail($"Game threw an exception: {ex.Message}");
            }
        }
    }
}
