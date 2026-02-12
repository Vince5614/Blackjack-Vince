using System;

namespace Blackjack
{
    /// <summary>
    /// De Player klasse met Hand en Saldo
    /// </summary>
    public class Player
    {
        public string Name { get; set; }
        public Hand Hand { get; set; }
        public int Balance { get; set; }
        public int CurrentBet { get; set; }

        public Player(string name, int initialBalance)
        {
            Name = name;
            Hand = new Hand();
            Balance = initialBalance;
            CurrentBet = 0;
        }

        /// <summary>
        /// Plaats een inzet
        /// </summary>
        public bool PlaceBet(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Ongeldig bedrag!");
                return false;
            }

            if (amount > Balance)
            {
                Console.WriteLine($"Onvoldoende saldo! Je hebt ${Balance}, maar wilt ${amount} inzetten.");
                return false;
            }

            CurrentBet = amount;
            Balance -= amount;
            return true;
        }

        /// <summary>
        /// Wint het inzette bedrag (krijgt 2x het inzet terug)
        /// </summary>
        public void Win()
        {
            Balance += CurrentBet * 2;
        }

        /// <summary>
        /// Pushes het inzette bedrag terug
        /// </summary>
        public void Push()
        {
            Balance += CurrentBet;
        }

        /// <summary>
        /// Wint blackjack (1.5x het inzet)
        /// </summary>
        public void WinBlackjack()
        {
            Balance += (int)(CurrentBet * 2.5);
        }

        /// <summary>
        /// Verliest het inzette bedrag
        /// </summary>
        public void Lose()
        {
            // Het bedrag is al van de balance af getrokken bij PlaceBet
        }

        /// <summary>
        /// Reset de hand voor een nieuw spel
        /// </summary>
        public void ResetForNewRound()
        {
            Hand.Clear();
            CurrentBet = 0;
        }
    }
}
