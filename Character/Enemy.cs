using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Aventures.Character
{
    public class Enemy : Character 
    {
        public int GoldReward;
        string[] names = new string[]
        {
            "FisMan",
            "Clown69",
            "MrFegis",
            "BlackRose",
            "Anaconda",
            "StinkyFot"
        };

        
        public Enemy() : base()
        {
            Random random = new Random();
            int randomIndex = random.Next(names.Length);
            Name = names[randomIndex];

            HealthPoint = random.Next(10, 25);
            Damage *= 0.50;
            GoldReward = random.Next(10, 20);

        } 

        

       
    }
}
