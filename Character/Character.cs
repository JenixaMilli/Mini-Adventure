using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mini_Aventures.Character
{
    public class Character
    {
        public string Name;
        public string Class;
        public double HealthPoint;
        public double Damage ;
        public double Mana ;
        public double MaxHealthPoint;
        public Character()
        {
            MaxHealthPoint = 99;
            HealthPoint = MaxHealthPoint;
            Damage = 20;
            Mana = 92.3;
            
        }

        public void Attack(Character target)
          
        {
            double damageDealt = Damage / 10;
            target.HealthPoint -= damageDealt;
            Console.WriteLine($"\n {Name} the {Class} is ready for the adventure yay!");
            
        } 
         public void Heal(double amount) 
        {
            HealthPoint += amount;
            if (HealthPoint > MaxHealthPoint ) 
            HealthPoint = MaxHealthPoint;

            Console.WriteLine($"{Name} heals for {amount} HP. Current Hp: {HealthPoint}/{MaxHealthPoint}");

            
        }

        public void ShowStatus()
        {
            Console.WriteLine($"\nName: {Name}");
            Console.WriteLine($"Class: {Class}");
            Console.WriteLine($"HP: {HealthPoint} / {MaxHealthPoint}");
            Console.WriteLine($"Damage: {Damage}");
            Console.WriteLine($"Mana {Mana}");
            
        } 
    }
}
