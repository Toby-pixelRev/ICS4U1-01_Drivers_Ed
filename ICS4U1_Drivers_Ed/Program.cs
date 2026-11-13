using System;

namespace ICS4U1_Drivers_Ed
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                     Offical Ontario Driving Test");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Welcome to the official Ontario Driver's Testing Program. Please enter your name down below");
            Console.ForegroundColor = ConsoleColor.Yellow;
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.Clear();

            void startTest()
            {
                //start the driving test
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("                     Offical Ontario Driving Test");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Welcome to the official Test. Press any key to begin the testing period.");
                Console.ReadKey();
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("                     Offical Ontario Driving Test");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.Cyan;
                bool gotit = false;
                while (gotit == false)
                {
                    Console.WriteLine("What is the speed limit on most Ontario highways?");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    int number;
                    bool proper = int.TryParse(Console.ReadLine(), out number);
                    while (proper == false)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Please enter in a real number.");
                        proper = int.TryParse(Console.ReadLine(), out number);
                    }
                    Console.Clear();

                    if (number == 100)
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("                       Offical Ontario Driving Test");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("-----------------------------------------------------------------------------");
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.WriteLine("-----------------------------------------------------------------------------");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Congratulations you got your G1 license!!!!");
                        gotit = true;
                        Environment.Exit(0);
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Incorrect answer. Please try again");
                    }
                }
            }

            if (age == 16)
            {
                startTest();
            }

            else if (age >= 16)
            {
                startTest();
            }

            else if (age == 15)
            {
                //start the driving test simulation
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("                 Offical Ontario Driving Test Simulation");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("You are not legal to drive yet. However, since you are 15, can begin a testing simulation for the real test. Press any key continue.");
                Console.ReadKey();
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("                 Offical Ontario Driving Test Simulation");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("What is the speed limit on most Ontario highways?");
                Console.ForegroundColor = ConsoleColor.Yellow;
                bool gotit = false;
                while (gotit == false)
                {
                    Console.WriteLine("What is the speed limit on most Ontario highways?");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    int number;
                    bool proper = int.TryParse(Console.ReadLine(), out number);
                    while (proper == false)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Please enter in a real number.");
                        proper = int.TryParse(Console.ReadLine(), out number);
                    }
                    Console.Clear();

                    if (number == 100)
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("                 Offical Ontario Driving Test Simulation");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("-----------------------------------------------------------------------------");
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.WriteLine("-----------------------------------------------------------------------------");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Congratulations you got your G1 license!!!!");
                        gotit = true;
                        Environment.Exit(0);
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Incorrect answer. Please try again");
                    }
                }
            }
            else
            {
                //end the driving test program
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("                     Offical Ontario Driving Test");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("-----------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("You are not legal to drive yet. We apologise for the inconvience...");
                Console.ReadKey();
                Environment.Exit(0);

            }
        }
    }
}
