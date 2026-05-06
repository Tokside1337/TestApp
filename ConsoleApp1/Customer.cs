using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Customer
    {
        public string Name { get; }
        public int BonusPoints { get; private set; }

        public Customer(string name, int bonusPoints)
        {
            Name = name;
            BonusPoints = bonusPoints;
        }

        public int UseBonus(int amount)
        {
            int usedBonus = Math.Min(amount, BonusPoints);
            BonusPoints -= usedBonus;
            return usedBonus;
        }
    }
}
