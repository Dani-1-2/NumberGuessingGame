using System;

namespace YourNamespace
{


    class Program
    {
        static void Play(int difficulty)
        {
            Random rnd = new Random();
            int gameNumber = rnd.Next(1, difficulty + 1);
            bool isCorrectNumber = false;
            while (!isCorrectNumber)
            {
                try
                {
                    int guess = int.Parse(Console.ReadLine());
                    if (guess < 1 || guess > difficulty)
                    {
                        throw new InvalidDataException();
                    }

                    if (guess == gameNumber)
                    {
                        Console.WriteLine("Правилно!");
                        isCorrectNumber = true;
                    }
                    else if (guess < gameNumber)
                    {
                        Console.WriteLine("Търсеното число е по-голямо.");
                    }
                    else if (guess > gameNumber)
                    {
                        Console.WriteLine("Търсеното число е по-малко.");
                    }
                }
                catch
                {
                    Console.WriteLine("Невалидно число. Въведете отново.");
                }
            }
        }
        static void Main(string[] args)
        {
            while(true){
                Console.WriteLine("Познай числото");
                Console.WriteLine("1. Число от 1 до 50");
                Console.WriteLine("2. Число от 1 до 100");
                Console.WriteLine("3. Число от 1 до 1000");
                Console.WriteLine("4. Изход");
                string command = Console.ReadLine();
                switch (command)
                {
                    case "1": Play(50); break;
                    case "2": Play(100); break;
                    case "3": Play(1000); break;
                    case "4":
                        Environment.Exit(1);
                        ;
                        break;
                    default:
                        Console.WriteLine("Невалиден избор. Изберете отново."); break;
                }
            }
        }
    }
}