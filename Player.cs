using System;
namespace Tag_Game
{
   
	public class Player : IPlayer
	{
        private string? name;
        private int playernum;
        private string? character;

        public string? Character { get { return character; } set { character = value; }}
        public int Playernum { get { return playernum; } set { playernum = value; }}
        public Coordinates Coordinates { get; private set; }


        public Player(IPlayer player) : this(2)
        {
            
            GenerateName();

            GenerateCharacter(player);
        }

        public Player() : this(1)
        {
            GenerateName();
            GenerateCharacter();
        }

        public Player(int num)
        {
            playernum = num;
            Coordinates = new Coordinates(0, 0);
        }

        public void GenerateName()
        {
            
            Console.Write($"\nSkriv namn på spelare {Playernum}: ");
            string? temp = Console.ReadLine();


            if(temp != null && temp != string.Empty)
            {
                Name = temp;
            }
            else
            {
                
                GenerateName();
            }
        }

        public void GenerateCharacter()
        {
            do
            {
                Console.Write($"\n{Name}, skriv ett tecken som du vill ha som spelpjäs: ");
                Character = Console.ReadLine();
            }
            while ((Character is null) || (Character == string.Empty));
        }

        public void GenerateCharacter(IPlayer p1)
        {

            do
            {
                Console.Write($"\n{Name}, skriv ett tecken som du vill ha som spelpjäs: ");
                Character = Console.ReadLine();
            }
            while ((Character is null) || (Character == string.Empty) || (Character == p1.Character));
        }

        public string? Name
        {
            get
            {
                return name; 
            }
            set
            {
                bool realName = true;

                if (value != null)
                {
                    for (int i = 0; i < value.Length; i++)
                    {
                        if (int.TryParse(value[i].ToString(), out int test) && realName)
                        {
                            Console.WriteLine("\nDitt namn kan inte innehålla en siffra, försök igen");
                            realName = false;
                        }
                    }

                    if (realName)
                    {
                        name = value;
                    }
                    else
                    {
                        GenerateName();
                    }
                }

                
            }
        }
    }
}

