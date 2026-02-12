using System;
using System.Collections.Generic;

namespace Blackjack
{
    /// <summary>
    /// De Deck klasse met 52 kaarten
    /// </summary>
    public class Deck
    {
        private List<Card> cards;
        private Random random;

        public Deck()
        {
            cards = new List<Card>();
            random = new Random();
            InitializeDeck();
        }

        /// <summary>
        /// Initialiseert het deck met alle 52 kaarten
        /// </summary>
        private void InitializeDeck()
        {
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    cards.Add(new Card(suit, rank));
                }
            }
        }

        /// <summary>
        /// Schudt het deck
        /// </summary>
        public void Shuffle()
        {
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int randomIndex = random.Next(i + 1);
                // Wissel
                Card temp = cards[i];
                cards[i] = cards[randomIndex];
                cards[randomIndex] = temp;
            }
        }

        /// <summary>
        /// Trekt een kaart uit het deck
        /// </summary>
        public Card DrawCard()
        {
            if (cards.Count == 0)
            {
                throw new InvalidOperationException("Geen kaarten meer in het deck!");
            }

            Card card = cards[cards.Count - 1];
            cards.RemoveAt(cards.Count - 1);
            return card;
        }

        /// <summary>
        /// Geeft het aantal kaarten in het deck
        /// </summary>
        public int CardsRemaining => cards.Count;
    }
}
