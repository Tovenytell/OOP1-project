using System;
namespace Tag_Game
{

    class Playfield1D : Playfield
    {
        private string[][] playfieldArray1D;

        public override int PlayfieldSize { get; set; } = 20;

        public Playfield1D()
        {
            playfieldArray1D = new string[1][];

            for (int i = 0; i < playfieldArray1D.Length; i++)
            {
                string[] lineArray1D = new string[PlayfieldSize];
                for (int j = 0; j < PlayfieldSize; j++)
                {
                    lineArray1D[j] = "○ ";
                }
                playfieldArray1D[i] = lineArray1D;
            }
        }

        public override void TakeStartingPositions(IPlayer p1, IPlayer p2)
        {
            p1.Coordinates.x = 0;
            p1.Coordinates.y = 0;
            p2.Coordinates.x = PlayfieldSize - 1;
            p2.Coordinates.y = 0;

            PrintPlayfield(p1, p2, playfieldArray1D);
        }

        public override void MovePlayer(IPlayer p1, IPlayer p2)
        {
            IPlayer p = PlayCounter % 2 == 0 ? p1 : p2;
            int neg = PlayCounter % 2 == 0 ? 1 : -1;

            int tempX = p.Coordinates.x;


            ChoiseOfSteps(p);


            p.Coordinates.x += steps * neg;

            playfieldArray1D[0][tempX] = "○ ";

            Console.Clear();

            PrintPlayfield(p1, p2, playfieldArray1D);

        }

        public int ChoiseOfSteps(IPlayer player)
        {
            try
            {
                Console.Write($"\n{player.Name}, vill du gå 1, 2 eller 3 steg?: ");
                steps = Convert.ToInt32(Console.ReadLine());
                if (steps <= 3 && steps > 0)
                {
                    return steps;
                }
                else
                {
                    Console.WriteLine("\nDu har inte skrivit en giltig siffra, du måste ta 1, 2 eller 3 steg. Försök igen.");
                    return ChoiseOfSteps(player);
                }
            }
            catch (FormatException)

            {
                Console.WriteLine("\nDu måste skriva en siffra, försök igen.");
                return ChoiseOfSteps(player);
            }
        }

        public override void GameLoop(IPlayer p1, IPlayer p2)
        {
            do
            {
                this.MovePlayer(p1, p2);
                PlayCounter++;
            }

            while ((p1.Coordinates.x) < (p2.Coordinates.x));

        }
    }
}

