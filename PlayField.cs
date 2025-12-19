using System;
using System.Numerics;

namespace Tag_Game
{
    abstract class Playfield : IPlayfield
    {
        public int steps;
     
        public int PlayCounter { get; set; }

        public void PrintPlayfield(IPlayer p1, IPlayer p2, string[][] playfieldArray)
        {

            Console.WriteLine("\nSpelplanen:");

            for (int i = 0; i < playfieldArray.Length; i++)
            {
                for (int j = 0; j < playfieldArray[i].Length; j++)
                {

                    playfieldArray[p1.Coordinates.y][p1.Coordinates.x] = p1.Character + " ";

                    playfieldArray[p2.Coordinates.y][p2.Coordinates.x] = p2.Character + " ";

                    Console.Write(playfieldArray[i][j]);
                }

                Console.WriteLine();
            }
        }

        public abstract void TakeStartingPositions(IPlayer p1, IPlayer p2);

        public abstract void GameLoop(IPlayer p1, IPlayer p2);

        public abstract void MovePlayer(IPlayer p1, IPlayer p2);

        public abstract int PlayfieldSize { get; set; }
    }

}

