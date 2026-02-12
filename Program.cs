using System;

namespace Blackjack
{
    /// <summary>
    /// Main programma entry point
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Wat is je naam? ");
            string playerName = Console.ReadLine() ?? "Speler";

            BlackjackGame game = new BlackjackGame(playerName, 1000);
            game.Start();
        }
    }
}
