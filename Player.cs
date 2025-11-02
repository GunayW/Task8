using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taskgame8
{
    internal class Player
    {
        public string Name { get; }
        public int Health { get; private set; }
        public int Gold { get; private set; }
        public bool IsAlive => Health > 0;

        public Player(string name)
        {
            Name = name;
            Health = 100;
            Gold = 0;
        }

        public void TakeDamage(int amount)
        {
            Health -= amount;
            if (Health < 0) Health = 0;
        }

        public void AddGold(int amount)
        {
            Gold += amount;
        }
    }
}
