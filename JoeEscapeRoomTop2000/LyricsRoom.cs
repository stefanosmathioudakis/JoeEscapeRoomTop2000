namespace JoeEscapeRoomTop2000
{
    internal class LyricsRoom : Room
    {
        public override bool Play()
        {
            Console.WriteLine(" Welkom bij kamer 4 Lyrics");
            Console.WriteLine("Vul het ontbrekende woord in:");
            Console.WriteLine("'Daar gaat ze, daar gaat ze weer");
            Console.WriteLine("Ze kijkt me aan en ik weet het ___'");
            Console.Write("\nAntwoord: ");

            string answer = Console.ReadLine().ToLower();
            return answer == "zeker";
        }
    }
}