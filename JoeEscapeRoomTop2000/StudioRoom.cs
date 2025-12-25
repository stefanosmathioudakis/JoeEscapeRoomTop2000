namespace JoeEscapeRoomTop2000
{
    internal class StudioRoom : Room
    {
        public override bool Play()
        {
            Console.WriteLine(" Je bevind bij kamer 1 in de Joe Studio");
            Console.WriteLine("Welke plaat stond op #1 in de JOE Top 2000? vermeld de artiest of band erbij!");
            Console.Write("Antwoord: ");

            string answer = Console.ReadLine().ToLower();

            // Controleer het antwoord
            return answer.Contains("bohemian") && answer.Contains("queen");
        }
}   }