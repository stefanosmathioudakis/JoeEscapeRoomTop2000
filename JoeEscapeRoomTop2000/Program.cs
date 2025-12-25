using System;
using System.Collections.Generic;

namespace JoeEscapeRoomTop2000
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "JOE Top 2000 Escape Room";
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("Welkom bij de JOE TOP 2000 ESCAPEROOM");
            Console.WriteLine("Je zit opgesloten in de JOE - Studio.");
            Console.WriteLine("Om te ontsnappen moet je alle muzikale puzzels oplossen om de uitzending te starten!");
            Console.WriteLine("Druk enter om te beginnen...");
            Console.ReadLine();

            List<Room> rooms = new List<Room>
            {
                new StudioRoom(),
                new BelgischeTrotsRoom(),
                new JarenkluisRoom(),
                new LyricsRoom(),
                new FinaleRoom()
            };

            foreach (Room room in rooms)
            {
                Console.Clear();
                bool solved = room.Play();

                if (!solved)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Fout! De studio blijft op slot...");
                    Console.WriteLine("Druk op enter om opnieuw te proberen...");
                    Console.ResetColor();
                    Console.ReadLine();
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Correct! Druk op enter voor de volgende kamer...");
                Console.ResetColor();
                Console.ReadLine();
            }
            
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("PROFICIAT! Je hebt alle puzzels opgelost!");
            Console.WriteLine("De JOE TOP 2000 Uitzending kan dankzij jou starten!");
            Console.WriteLine("Druk op enter om af te sluiten.... Wij wensen je heel veel luisterplezier!");
            Console.ResetColor();
            Console.ReadLine();

        }
    }

   
}
