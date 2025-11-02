using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taskgame8
{
    internal class GameEngine
    {
        private Player player;
        private bool isRunning = true;
        private Random random = new Random();

        public void Start()
        {
            Console.Clear();
            Console.WriteLine(" Welcome to the Console Dungeon! ");
            Console.Write("Enter your hero’s name: ");
            string name = Console.ReadLine() ?? "Hero";

            player = new Player(name);

            Console.WriteLine($"\n Welcome, {player.Name}! Your adventure begins...");
            Console.WriteLine("Press any key to (E)nter the dungeon...");
            Console.ReadKey();

            GameLoop();
        }

        private void GameLoop()
        {
            while (isRunning && player.IsAlive)
            {
                Console.Clear();
                Console.WriteLine($" HP: {player.Health} | Gold: {player.Gold}");
                Console.WriteLine("\n You enter a dark room...");

                Room room = new Room();
                room.Enter(player);

                if (!player.IsAlive)
                    break;

                Console.WriteLine("\n Do you want to (C)ontinue or (E)xit?");
                var input = Console.ReadKey(true).Key;
                if (input == ConsoleKey.E)
                {
                    isRunning = false;
                    Console.WriteLine("\nYou leave the dungeon safely.");
                }
            }

            Console.WriteLine("\nGame Over!");
            Console.WriteLine($"You collected {player.Gold} gold. ");
        }
    }
}
