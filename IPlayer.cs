using System;
namespace Tag_Game
{
    public interface IPlayer
    {
        string? Name { get; set; }
        string? Character { get; set; }
        int Playernum { get; set; }
        Coordinates Coordinates { get;}

    }
}

