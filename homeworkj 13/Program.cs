using System;
using TreasureGame;




    public class Program
    {
        static void Main(string[] args)
        {
            TreasureChest chest = new TreasureChest();

            chest.AddGold(50);
            chest.RemoveGold(20);

            Console.WriteLine($"Current gold: {chest.GetGold()}");

            chest.RemoveGold(100);
        }
    }

