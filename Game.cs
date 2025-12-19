using System;
namespace Tag_Game
{
	public class Game
	{
		
        IPlayer p1;
		IPlayer p2;
        IPlayfield? playfield;
        
        
        public Game(IPlayer player1, IPlayer player2)
        {
            if (player1 == null || player2 == null)
            {
                throw new NullReferenceException("Spelare saknas, spelet kan ej köras");
            }

            p1 = player1;
			p2 = player2;
        }


        public static void Welcome()
		{
			Console.WriteLine("Hej och välkommen till spelet Tag!");
			Console.WriteLine("\nSpelet går ut på följande sätt:");
			Console.WriteLine("Spelet liknar kull, men det är två spelare som båda ska försöka komma ikapp den andra. Det kommer finnas en endimensionell och en tvådimensionell spelplan, som ni får välja mellan.");
            Console.WriteLine("Ni turas om vems tur det är att gå och vardera gång får man välja att ta 1, 2 eller 3 steg.");
            Console.WriteLine("\nNär en spelare kommer ikapp den andra, alltså att man hamnar på samma plats på spelplanen, är spelet slut och den som gjorde det sista draget vinner!!");
        }

		public void ChoosePlayfield()
		{
            Console.Write("\nSkriv 1 för att välja den endimensionella spelplanen eller skriv 2 för att välja den tvådimensionella: ");
            int choice = Convert.ToInt32(Console.ReadLine());
            
            
            if (choice == 1)
            {
                playfield = new Playfield1D();
            }
            else
            {
                playfield = new Playfield2D();
            }

            playfield.TakeStartingPositions(p1, p2);
            playfield.GameLoop(p1, p2);

            if (playfield.PlayCounter % 2 == 0)
            {
                Console.WriteLine($"\nGrattis {p2.Name}! Du har vunnit!");
            }
            else
            {
                Console.WriteLine($"\nGrattis {p1.Name}! Du har vunnit!");
            }

            Console.Write("\nVill ni spela igen? Skriv ja eller nej: ");
            string? playAgain = Console.ReadLine();
            
            if (playAgain == "ja")
            {
                ChoosePlayfield();
            }
            else if (playAgain == "nej")
            {
                Environment.Exit(0);
            }
        }
    }
}

