namespace Mini_Aventures.Character
{
    public class SuperHeros : Character
    {
        public int Gold = 50;
        
        public SuperHeros() : base()
        {
            Console.WriteLine("What is your name?");
            Name = Console.ReadLine();

            Console.WriteLine("What is you class? You can choose between warrior or mage.");
            Class = Console.ReadLine().ToLower();

            if (Class == "warrior")
            {
                HealthPoint *= 1.2;
                Gold = (int) (Gold * 1.30); 
            }
            else 
            {
                Mana *= 1.20;
                Damage *= 0.50;
                Gold = (int)(Gold * 1.20);
            }

        }

        public void Rest() 
        {
            Console.WriteLine("\nYou rest and regain health.");
            if ((HealthPoint * 1.2) > (99 * 1.2) || (HealthPoint * 1.2) > (99 * 0.5))
            {
                return;
                Console.WriteLine($"You now have {HealthPoint} HP");
            }
            else
            {
                HealthPoint *= 1.2;
            }
            Console.WriteLine("You can take a rest...");
            HealthPoint += 10;

            if (HealthPoint > MaxHealthPoint) HealthPoint = MaxHealthPoint;
            Console.WriteLine($"Your HP is now {HealthPoint}/{MaxHealthPoint}");
        } 

        
        public void GoToAdventure() 
        {
            Enemy enemy = new Enemy();
            Console.WriteLine($"\nYou encountered {enemy.Name}! ");
            Console.WriteLine($"{enemy.Name} HP: {enemy.HealthPoint}, Damage {enemy.Damage}");
            
            while (enemy.HealthPoint > 0 && HealthPoint > 0) 
            {
                Console.WriteLine("\nChoose action: 1. Attack 2. Heal 3.Run");
                string action = Console.ReadLine(); 

                if (action == "1") 
                {
                    Attack(enemy);
                    Console.WriteLine($"{enemy.Name} HP. {enemy.HealthPoint}");

                } 
                else if (action == "2") 
                {
                    Heal(15);
                    Console.WriteLine("You healed yourself.");
                }
                else if ( action == "3") 
                {
                    Console.WriteLine("You run away!");
                    return;

                }
                else 
                {
                    Console.WriteLine("Invalid action.");
                }

                
                
                if (enemy.HealthPoint > 0)
                {
                    Console.WriteLine($"{enemy.Name} attacks you!");
                    HealthPoint -= enemy.Damage;
                    Console.WriteLine($"Your HP: {HealthPoint}"); 

                    if (HealthPoint <= 0) 
                    {
                        Console.WriteLine("You died.");
                        return;
                    }

                }
                else
                {
                    Console.WriteLine("The enemy is eliminated");
                    Console.WriteLine("You win! Thanks for playing Mini Adventure!");
                    Environment.Exit(0);

                }

            }
        }
 
        public void Status()
        {
            ShowStatus();
        }
    }
}
