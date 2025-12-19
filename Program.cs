using System;

namespace Tag_Game
{
    class Program
    {
        public static int playCounter = 0;

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Cyan;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;

            Game.Welcome();


            IPlayer p1 = new Player();
            IPlayer p2 = new Player(p1);

            try
            {
                Game game = new Game(p1, p2);
                game.ChoosePlayfield();
            }
            catch (NullReferenceException fail)
            {
                Console.WriteLine(fail.Message);
            }
           


        }
    }
}

