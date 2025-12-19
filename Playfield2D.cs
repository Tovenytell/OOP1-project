using System;
namespace Tag_Game
{

    class Playfield2D : Playfield, IPlayfield
    {
        private string[][] playfieldArray2D;

        public override int PlayfieldSize { get; set; } = 8;

        public Playfield2D()
        {
            playfieldArray2D = new string[PlayfieldSize][];

            for (int i = 0; i < playfieldArray2D.Length; i++)
            {
                string[] lineArray2D = new string[PlayfieldSize];
                for (int j = 0; j < PlayfieldSize; j++)
                {
                    lineArray2D[j] = "○ ";
                }
                playfieldArray2D[i] = lineArray2D;
            }
        }

        public override void TakeStartingPositions(IPlayer p1, IPlayer p2)
        {
            p1.Coordinates.x = 0;
            p1.Coordinates.y = 0;
            p2.Coordinates.x = PlayfieldSize - 1;
            p2.Coordinates.y = PlayfieldSize - 1;

            PrintPlayfield(p1, p2, playfieldArray2D);
        }

        public override void MovePlayer(IPlayer p1, IPlayer p2)
        {
            IPlayer p = PlayCounter % 2 == 0 ? p1 : p2;

            int tempX = p.Coordinates.x;
            int tempY = p.Coordinates.y;

            Console.WriteLine("\nUpp: skriv 1");
            Console.WriteLine("Ner: skriv 2");
            Console.WriteLine("Vänster: skriv 3");
            Console.WriteLine("Höger: skriv 4");
            Console.Write($"\n{p.Name}, för att gå, välj först vilket håll du vill gå åt: ");

            if (int.TryParse(Console.ReadLine(), out int direction))
            {
               if (direction <= 4 && direction > 0)
               {
                   ChoiseOfSteps(p);
               }
               else
               {
                   Console.WriteLine("\nDu kan endast välja 1, 2, 3 eller 4. Försök igen.");
                   MovePlayer(p1, p2);
               }

            }
            else
            {
                Console.WriteLine("\nDu måste skriva 1, 2, 3 eller 4");
                MovePlayer(p1, p2);
            }


            if (direction == 1)
            {
                p.Coordinates.y -= steps;
            }
            else if (direction == 2)
            {
                p.Coordinates.y += steps;
            }

            else if (direction == 3)
            {
                p.Coordinates.x -= steps;
            }
            else if (direction == 4)
            {
                p.Coordinates.x += steps;
            }

            if ((p.Coordinates.x < 0 || p.Coordinates.x > playfieldArray2D.Length - 1) || (p.Coordinates.y < 0 || p.Coordinates.y > playfieldArray2D.Length - 1))
            {
                Console.WriteLine("\nDu kan inte gå utanför spelplanen, försök igen");
                p.Coordinates.x = tempX;
                p.Coordinates.y = tempY;
                MovePlayer(p1, p2);
            }
            else
            {
                Console.Clear();
                playfieldArray2D[tempY][tempX] = "○ ";
                PrintPlayfield(p1, p2, playfieldArray2D);
            }
        }

        public int ChoiseOfSteps(IPlayer player)
        {
            try
            {
                Console.Write("\nVill du gå 1, 2 eller 3 steg?: ");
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
            while ((((p1.Coordinates.x) != (p2.Coordinates.x)) || ((p1.Coordinates.y) != (p2.Coordinates.y))));
        }
    }
}

