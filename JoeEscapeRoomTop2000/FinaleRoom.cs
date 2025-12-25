namespace JoeEscapeRoomTop2000
{
    internal class FinaleRoom : Room
    {
        public override bool Play()
        {
            Console.WriteLine(" Welkom bij de finale van de top 2000 kluis");
            Console.WriteLine("X-Session - On and on in welke plaats heeft hij gestaan in de top 2000? op 2010");
            Console.WriteLine("Geef de code");
            Console.Write("\nCode: ");

            string answer = Console.ReadLine();
            return answer == "1122"; // voorbeeldcode
        }
    }
}
