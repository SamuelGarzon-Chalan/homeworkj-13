using System;

namespace TreasureGame
{
    public class TreasureChest
    {
        // Private field (encapsulation)
        private int gold;

        // Constructor (starts with 0 gold)
        public TreasureChest()
        {
            gold = 0;
        }

        // Add gold
        public void AddGold(int amount)
        {
            if (amount > 0)
            {
                gold += amount;
                Console.WriteLine($"Gold added: {amount}");
            }
        }

        // Remove gold
        public void RemoveGold(int amount)
        {
            if (amount <= gold)
            {
                gold -= amount;
                Console.WriteLine($"Gold removed: {amount}");
            }
            else
            {
                Console.WriteLine("Cannot remove more gold than the chest contains.");
            }
        }

        // View current gold
        public int GetGold()
        {
            return gold;
        }
    }
}
        