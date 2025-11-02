using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taskgame8
{
    internal class Enemy
    {
        private static readonly string[] Names = { "Goblin", "Skeleton", "Zombie", "Orc", "Dark Mage" };
        private static Random rand = new Random();

        public string Name { get; }
        public int Health { get; private set; }
        public int Damage { get; }

        public bool IsAlive => Health > 0;

        public Enemy()
        {
            Name = Names[rand.Next(Names.Length)];
            Health = rand.Next(30, 70);
            Damage = rand.Next(5, 15);
        }

        public void TakeDamage(int amount)
        {
            Health -= amount;
            if (Health < 0) Health = 0;
        }
    }
}
