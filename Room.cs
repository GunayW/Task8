using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taskgame8
{
    internal class Room
    {
        private Random rand = new Random();

        public void Enter(Player player)
        {
            int roll = rand.Next(1, 101);

            if (roll <= 60)
            {
                // Enemy encounter
                Enemy enemy = new Enemy();
                Console.WriteLine($"A wild {enemy.Name} appears!");
                Battle(player, enemy);
            }
            else if (roll <= 85)
            {
                int gold = rand.Next(10, 40);
                player.AddGold(gold);
                Console.WriteLine( $" You found a treasure chest with {gold} gold!");
            }
            else
            {
                int heal = rand.Next(10, 25);
                player.TakeDamage(-heal);
                Console.WriteLine($"You found a healing fountain. Restored {heal} HP!");
            }
        }

        private void Battle(Player player, Enemy enemy)
        {
            while (player.IsAlive && enemy.IsAlive)
            {
                Console.WriteLine($"\n{enemy.Name} HP: {enemy.Health} | {player.Name} HP: {player.Health}");
                Console.WriteLine("Press Attack or Run");
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.R)
                {
                    Console.WriteLine("You fled from battle!");
                    return;
                }

                int playerDamage = new Random().Next(10, 20);
                enemy.TakeDamage(playerDamage);
                Console.WriteLine($"You hit the {enemy.Name} for {playerDamage} damage!");

                if (!enemy.IsAlive)
                {
                    int reward = new Random().Next(15, 40);
                    player.AddGold(reward);
                    Console.WriteLine($" You defeated {enemy.Name} and looted {reward} gold!");
                    return;
                }

                int enemyDamage = enemy.Damage;
                player.TakeDamage(enemyDamage);
                Console.WriteLine($" {enemy.Name} hits you for {enemyDamage} damage!");
            }
        }
    }
}
