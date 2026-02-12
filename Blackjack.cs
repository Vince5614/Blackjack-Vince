using System;

namespace Blackjack
{
    /// <summary>
    /// De Blackjack game klasse
    /// </summary>
    public class BlackjackGame
    {
        private Deck deck;
        private Player player;
        private Hand dealerHand;
        private bool gameOver;

        public BlackjackGame(string playerName, int initialBalance)
        {
            player = new Player(playerName, initialBalance);
            dealerHand = new Hand();
            deck = new Deck();
            gameOver = false;
        }

        /// <summary>
        /// Start het spel
        /// </summary>
        public void Start()
        {
            TryClear();
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║      WELKOM BIJ BLACKJACK!       ║");
            Console.WriteLine("╚══════════════════════════════════╝");
            Console.WriteLine($"\nSpeler: {player.Name}");
            Console.WriteLine($"Startkapitaal: ${player.Balance}\n");
            Console.WriteLine("Druk op een toets om te beginnen...");
            TryReadKey();

            PlayGame();
        }

        /// <summary>
        /// Probeert de console schoon te maken (veilig als het niet kan)
        /// </summary>
        private void TryClear()
        {
            try
            {
                Console.Clear();
            }
            catch
            {
                // Kan niet clearen in some terminals
                Console.WriteLine("\n");
            }
        }

        /// <summary>
        /// Probeert een toets te lezen (veilig als het niet kan)
        /// </summary>
        private void TryReadKey()
        {
            try
            {
                Console.ReadKey();
            }
            catch
            {
                // Kan niet lezen in some terminals
            }
        }

        /// <summary>
        /// Speelt het spel
        /// </summary>
        private void PlayGame()
        {
            while (true)
            {
                if (player.Balance <= 0)
                {
                    Console.Clear();
                    Console.WriteLine("╔══════════════════════════════════╗");
                    Console.WriteLine("║         SPEL VOORBIJ!            ║");
                    Console.WriteLine("║    Je hebt geen geld meer!       ║");
                    Console.WriteLine("╚══════════════════════════════════╝");
                    break;
                }

                // Schud een nieuw deck als minder dan 10 kaarten
                if (deck.CardsRemaining < 10)
                {
                    Console.WriteLine("\nNieuw deck wordt gescuild...");
                    deck = new Deck();
                    deck.Shuffle();
                }

                // Nieuw spel
                player.ResetForNewRound();
                dealerHand.Clear();

                // Vraag inzet
                if (!GetBet())
                {
                    continue;
                }

                // Deel kaarten uit
                DealInitialCards();

                // Toon spelstatus
                DisplayGameState();

                // Speler beurt
                PlayerTurn();

                if (!gameOver)
                {
                    // Dealer beurt
                    DealerTurn();

                    // Bepaal winnaar
                    DetermineAndDisplayWinner();
                }

                // Volgende ronde
                Console.WriteLine("\nDruk op een toets voor volgende hand...");
                TryReadKey();
                TryClear();
            }
        }

        /// <summary>
        /// Vraagt de speler om een inzet
        /// </summary>
        private bool GetBet()
        {
            TryClear();
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║      NIEUWE HAND                 ║");
            Console.WriteLine("╚══════════════════════════════════╝");
            Console.WriteLine($"\n{player.Name} Saldo: ${player.Balance}");

            while (true)
            {
                Console.Write("\nHoeveel wil je inzetten? (of 0 om te stoppen): $");
                if (int.TryParse(Console.ReadLine(), out int bet))
                {
                    if (bet == 0)
                    {
                        Console.WriteLine($"\nEindstand: ${player.Balance}");
                        Console.WriteLine("Dank je wel voor het spelen!");
                        Environment.Exit(0);
                    }

                    if (player.PlaceBet(bet))
                    {
                        return true;
                    }
                }
                else
                {
                    Console.WriteLine("Ongeldig input!");
                }
            }
        }

        /// <summary>
        /// Deelt initiële kaarten uit
        /// </summary>
        private void DealInitialCards()
        {
            // Speler krijgt 2 kaarten
            player.Hand.AddCard(deck.DrawCard());
            player.Hand.AddCard(deck.DrawCard());

            // Dealer krijgt 2 kaarten
            dealerHand.AddCard(deck.DrawCard());
            dealerHand.AddCard(deck.DrawCard());
        }

        /// <summary>
        /// Toont de huidige spelstatus
        /// </summary>
        private void DisplayGameState()
        {
            TryClear();
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║      BLACKJACK SPELRONDE         ║");
            Console.WriteLine("╚══════════════════════════════════╝");

            // Dealer hand (verberg eerste kaart)
            Console.WriteLine("\nDealer:");
            dealerHand.DisplayCards(hideFirstCard: true);
            Console.WriteLine($" [Waarde: ?]");

            // Speler hand
            Console.WriteLine($"\n{player.Name}:");
            player.Hand.DisplayCards();
            Console.WriteLine($" [Waarde: {player.Hand.CalculateValue()}]");

            Console.WriteLine($"\nInzet: ${player.CurrentBet}");
        }

        /// <summary>
        /// Speler beurt (Hit, Stand)
        /// </summary>
        private void PlayerTurn()
        {
            gameOver = false;

            // Check voor blackjack
            if (BlackjackRules.IsBlackjack(player.Hand))
            {
                Console.WriteLine("\n✓ BLACKJACK!");
                return;
            }

            while (true)
            {
                Console.Write("\nHit (H) of Stand (S)? ");
                string choice = Console.ReadLine()?.ToUpper() ?? "";

                if (choice == "H")
                {
                    player.Hand.AddCard(deck.DrawCard());
                    DisplayGameState();

                    if (BlackjackRules.IsBust(player.Hand))
                    {
                        Console.WriteLine("\n✗ BUST! Je bent over de 21 gegaan!");
                        gameOver = true;
                        return;
                    }
                }
                else if (choice == "S")
                {
                    Console.WriteLine($"\nJe stand met {player.Hand.CalculateValue()}");
                    return;
                }
                else
                {
                    Console.WriteLine("Ongeldig keuze! Kies H (Hit) of S (Stand)");
                }
            }
        }

        /// <summary>
        /// Dealer beurt (automatisch volgens regels)
        /// </summary>
        private void DealerTurn()
        {
            Console.WriteLine("\n\nDealer's beurt...");
            TryReadKey();

            TryClear();
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║      DEALER ONTHULT KAARTEN       ║");
            Console.WriteLine("╚══════════════════════════════════╝");

            // Dealer onthult beide kaarten
            Console.WriteLine("\nDealer:");
            dealerHand.DisplayCards();
            Console.WriteLine($" [Waarde: {dealerHand.CalculateValue()}]");

            // Dealer blijft haken tot 17 of meer
            while (dealerHand.CalculateValue() < BlackjackRules.DEALER_HIT_VALUE)
            {
                Console.WriteLine($"\nDealer hit (waarde: {dealerHand.CalculateValue()})...");
                dealerHand.AddCard(deck.DrawCard());
                Console.WriteLine("Dealer:");
                dealerHand.DisplayCards();
                Console.WriteLine($" [Waarde: {dealerHand.CalculateValue()}]");
                System.Threading.Thread.Sleep(1000);
            }

            if (BlackjackRules.IsBust(dealerHand))
            {
                Console.WriteLine("\n✗ Dealer BUST!");
            }
            else
            {
                Console.WriteLine($"\nDealer stand met {dealerHand.CalculateValue()}");
            }
        }

        /// <summary>
        /// Bepaal en toon de winnaar
        /// </summary>
        private void DetermineAndDisplayWinner()
        {
            GameResult result = BlackjackRules.DetermineWinner(player, dealerHand);

            Console.WriteLine("\n╔══════════════════════════════════╗");

            switch (result)
            {
                case GameResult.BlackjackWin:
                    Console.WriteLine("║        ★ BLACKJACK WIN! ★       ║");
                    player.WinBlackjack();
                    break;
                case GameResult.Win:
                    Console.WriteLine("║           JIJ WINT!              ║");
                    player.Win();
                    break;
                case GameResult.Loss:
                    Console.WriteLine("║          JE VERLIEST!            ║");
                    player.Lose();
                    break;
                case GameResult.Push:
                    Console.WriteLine("║            GELIJKSPEL!           ║");
                    player.Push();
                    break;
            }

            Console.WriteLine("╚══════════════════════════════════╝");
            Console.WriteLine($"\nNieuw saldo: ${player.Balance}");
        }
    }
}
