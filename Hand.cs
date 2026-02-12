using System;
using System.Collections.Generic;

namespace Blackjack
{
    /// <summary>
    /// De Hand klasse met een verzameling kaarten
    /// </summary>
    public class Hand
    {
        private List<Card> cards;

        public Hand()
        {
            cards = new List<Card>();
        }

        /// <summary>
        /// Voegt een kaart toe aan de hand
        /// </summary>
        public void AddCard(Card card)
        {
            cards.Add(card);
        }

        /// <summary>
        /// Geeft alle kaarten in de hand terug
        /// </summary>
        public List<Card> GetCards()
        {
            return new List<Card>(cards);
        }

        /// <summary>
        /// Berekent de waarde van de hand
        /// </summary>
        public int CalculateValue()
        {
            int value = 0;
            int aces = 0;

            // Tel alle kaarten op
            foreach (Card card in cards)
            {
                if (card.Rank == Rank.Ace)
                {
                    aces++;
                    value += 11; // Tellen als 11
                }
                else if (card.Rank == Rank.King || card.Rank == Rank.Queen || card.Rank == Rank.Jack)
                {
                    value += 10;
                }
                else
                {
                    value += (int)card.Rank + 1; // Two = 2, Three = 3, etc.
                }
            }

            // Pas aces aan van 11 naar 1 als nodig
            while (value > 21 && aces > 0)
            {
                value -= 10; // Verander een Ace van 11 naar 1
                aces--;
            }

            return value;
        }

        /// <summary>
        /// Toont alle kaarten in de hand
        /// </summary>
        public void DisplayCards(bool hideFirstCard = false)
        {
            for (int i = 0; i < cards.Count; i++)
            {
                if (i == 0 && hideFirstCard)
                {
                    Console.Write("[Verborgen] ");
                }
                else
                {
                    Console.Write($"[{cards[i]}] ");
                }
            }
        }

        /// <summary>
        /// Geeft het aantal kaarten in de hand
        /// </summary>
        public int CardCount => cards.Count;

        /// <summary>
        /// Clear de hand (nieuw spel)
        /// </summary>
        public void Clear()
        {
            cards.Clear();
        }
    }
}
