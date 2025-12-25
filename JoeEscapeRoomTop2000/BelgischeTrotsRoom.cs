namespace JoeEscapeRoomTop2000
{
    class BelgischeTrotsRoom : Room
    {
        public override bool Play()
        {
            Console.WriteLine("Welkom bij kamer 2 Belgische trots");
            Console.WriteLine("Welke van deze artiesten is Belgisch én staat in de JOE Top 2000?");
            Console.WriteLine("A) Queen");
            Console.WriteLine("B) ABBA");
            Console.WriteLine("C) Clouseau");
            Console.WriteLine("D) Eagles");
            Console.Write("\nKies A, B, C of D: ");

            string answer = Console.ReadLine().ToUpper();
            return answer == "C"; // Clouseau is correct
        }
    }
}