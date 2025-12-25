namespace JoeEscapeRoomTop2000
{
    internal class Jarenkluisroom : Room
    {
        public override bool Play()
        {
            Console.WriteLine(" Welkom bij kamer 3 de jarenkluis");
            Console.WriteLine("In welk decennium scoorde deze plaat het hoogst?");
            Console.WriteLine("Bryan Adams – Summer of '69'");
            Console.WriteLine("A) 70s");
            Console.WriteLine("B) 80s");
            Console.WriteLine("C) 90s");
            Console.WriteLine("D) 00s");
            Console.Write("\nAntwoord: ");

            string answer = Console.ReadLine().ToUpper();
            return answer == "B"; // 80s
        }
    }
}