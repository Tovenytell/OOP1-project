using System;
namespace Tag_Game
{
    public interface IPlayfield
    {
        void TakeStartingPositions(IPlayer p1, IPlayer p2);
        void MovePlayer(IPlayer p1, IPlayer p2);
        void GameLoop(IPlayer p1, IPlayer p2);
        int PlayfieldSize { get; set; }
        int PlayCounter { get; set; }
    }
}

