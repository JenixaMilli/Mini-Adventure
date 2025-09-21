using Mini_Aventures.Character;
using System.ComponentModel.Design;

namespace Mini_Aventures
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Mini Adventure!");
            SuperHeros superHero = new SuperHeros();
            Enemy enemy = new Enemy();
            bool gameRunning = true;

            while (gameRunning && superHero.HealthPoint > 0)
            {
                Console.WriteLine("\nMain Menu:");
                Console.WriteLine("1.Adventure");
                Console.WriteLine("2.Rest");
                Console.WriteLine("3. Status");
                Console.WriteLine("4. Exit");
                Console.WriteLine("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        superHero.GoToAdventure();
                        if (superHero.HealthPoint <= 0)
                        {
                            gameRunning = false;
                            Console.WriteLine("Game Over! You died");
                        }
                        break;
                    case "2":
                        superHero.Rest();
                        break;
                    case "3":
                        superHero.Status();
                        break;
                    case "4":
                        gameRunning = false;
                        Console.WriteLine("Thanks for playing!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;


                }
            }

           
            
            
                   
        }
    }
}

    