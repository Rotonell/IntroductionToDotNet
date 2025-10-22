using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Game
{
	internal class Program
	{
		static void Main(string[] args)
		{

			int x = 10;
			int y = 10;

			Console.BackgroundColor = ConsoleColor.Gray;
			Console.ForegroundColor = ConsoleColor.DarkRed;
			string player = "🐕";
			Console.OutputEncoding= System.Text.Encoding.UTF8;

			char key;
			ConsoleKeyInfo keyInfo;

			Console.Clear();
			Console.SetCursorPosition(x, y);
			Console.Write(player);

			do
			{
				keyInfo = Console.ReadKey(true);
				Console.SetCursorPosition(x, y);
				Console.Write("  ");

				switch (keyInfo.Key)
				{
					case ConsoleKey.W:
						if (y>0) y--;
						break;
					case ConsoleKey.S:
						if (y<50) y++;
						break;
					case ConsoleKey.D:
						if (x<100) x++;
						break;
					case ConsoleKey.A:
						if (x>0) x--;
						break;
				}
				Console.SetCursorPosition(x, y);
				Console.Write(player);
			} while (keyInfo.Key!=ConsoleKey.Escape);

		}
	}
}
