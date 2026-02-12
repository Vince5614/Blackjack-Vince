using System;

namespace Blackjack
{
    /// <summary>
    /// Static klasse met Blackjack regels en hulpfuncties
    /// </summary>
    public static class BlackjackRules
    {
        public const int BLACKJACK_VALUE = 21;
        public const int DEALER_HIT_VALUE = 17;
        public const int INITIAL_HAND_SIZE = 2;

        /// <summary>
        /// Controleer of een hand blackjack is (21 met 2 kaarten)
        /// </summary>
        public static bool IsBlackjack(Hand hand)
        {
            return hand.CardCount == INITIAL_HAND_SIZE && hand.CalculateValue() == BLACKJACK_VALUE;
        }

        /// <summary>
        /// Controleer of een hand bust is (meer dan 21)
        /// </summary>
        public static bool IsBust(Hand hand)
        {
            return hand.CalculateValue() > BLACKJACK_VALUE;
        }

        /// <summary>
        /// Controleer of een hand 21 is
        /// </summary>
        public static bool Is21(Hand hand)
        {
            return hand.CalculateValue() == BLACKJACK_VALUE;
        }

        /// <summary>
        /// Bepaal het resultaat van het spel
        /// </summary>
        public static GameResult DetermineWinner(Player player, Hand dealerHand)
        {
            int playerValue = player.Hand.CalculateValue();
            int dealerValue = dealerHand.CalculateValue();

            // Controleer blackjack
            bool playerBlackjack = IsBlackjack(player.Hand);
            bool dealerBlackjack = IsBlackjack(dealerHand);

            if (playerBlackjack && dealerBlackjack)
            {
                return GameResult.Push;
            }
            else if (playerBlackjack)
            {
                return GameResult.BlackjackWin;
            }
            else if (dealerBlackjack)
            {
                return GameResult.Loss;
            }

            // Controleer bust
            if (IsBust(player.Hand))
            {
                return GameResult.Loss;
            }
            if (IsBust(dealerHand))
            {
                return GameResult.Win;
            }

            // Vergelijk waardes
            if (playerValue > dealerValue)
            {
                return GameResult.Win;
            }
            else if (playerValue < dealerValue)
            {
                return GameResult.Loss;
            }
            else
            {
                return GameResult.Push;
            }
        }
    }

    /// <summary>
    /// Enum voor game resultaten
    /// </summary>
    public enum GameResult
    {
        Win,
        Loss,
        Push,
        BlackjackWin
    }
}
