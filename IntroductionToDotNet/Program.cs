//#define CONSOLE
using System; //#include
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroductionToDotNet
{
	internal class Program
	{
		static void Main(string[] args)
		{
#if CONSOLE
            Console.WriteLine("Hello World!");//Выводит и переводит на следующую строку
            Console.BackgroundColor = ConsoleColor.Red;
            //Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.Write("Hello .NET\t");
            Console.WriteLine();
            Console.Title = "Intriduction to .NET";
            Console.Beep(200, 1000);
            Console.CursorLeft = 25;
            Console.CursorTop = 5;
            Console.WriteLine("SetConsoleCursorPosition");
            Console.SetCursorPosition(22, 8);
            Console.WriteLine("AnowerPosition");
            Console.ResetColor();
            Console.Clear(); 
#endif
			//Console.Write("Enter you Name: ");
			//string firstname = Console.ReadLine();

			//Console.Write("Enter you last name: ");
			//string lastname = Console.ReadLine();

			//Console.Write("Enter your age: ");
			//int age = Convert.ToInt32(Console.ReadLine());

			//Console.WriteLine(lastname + " " + firstname + " " + age);
			//Console.WriteLine(String.Format("{0} {1} {2}", lastname, firstname, age));
			//Console.WriteLine($"{lastname} {firstname} {age}");

			Console.Write("Enter size: ");
			int size = Convert.ToInt32(Console.ReadLine());

			//Прямоугольник
			for (int i = 0; i <= size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					Console.Write("* ");
				}
				Console.WriteLine();
			}
			Console.WriteLine();

			//Треугольники
			for (int i = 0; i <= size; i++)
			{
				for (int j = 0; j < i; j++)
				{
					Console.Write("* ");
				}
				Console.WriteLine();
			}

			Console.WriteLine();
			for (int i = size; i >= 1; i--)
			{
				for (int j = 0; j < i; j++)
				{
					Console.Write("* ");
				}
				Console.WriteLine();
			}

			Console.WriteLine();
			for (int i = 0; i <= size; i++)
			{
				for (int j = 0; j < i; j++)
				{
					Console.Write("  ");
				}
				for (int j = 0; j<size-i; j++)
				{
					Console.Write(" *");
				}
				Console.WriteLine();
			}

			Console.WriteLine();
			for (int i = 1; i <= size; i++)
			{
				for (int j = i; j < size; j++)
				{
					Console.Write("  ");
				}
				for (int j = 0; j < i; j++)
				{
					Console.Write(" *");
				}
				Console.WriteLine();
			}
			Console.WriteLine();

			//Ромб

			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size - i - 1; j++) Console.Write(" ");
				Console.Write("/");
				for (int j = 0; j < 2 * i; j++) Console.Write(" ");
				Console.Write("\\");

				Console.WriteLine();
			}

			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < i; j++) Console.Write(" ");
				Console.Write("\\");
				for (int j = 0; j < 2 * (size - i - 1); j++) Console.Write(" ");
				Console.Write("/");

				Console.WriteLine();
			}

			//+ -
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					if ((i + j) % 2 == 0)
					{
						Console.Write(" + ");
					}
					else
					{
						Console.Write(" - ");
					}

				}
				Console.WriteLine();

			}
			Console.WriteLine();

			//Большая шахматная доска
			int a = 5;
			int b = 3;

			for (int i = 0; i < a; i++)
			{
				for (int x = 0; x < b; x++)
				{
					for (int j = 0; j < a; j++)
					{
						for (int y = 0; y < b; y++)
						{
							Console.Write((i+j)%2==0 ? (" * ") : ("  "));
						}

					}
					Console.WriteLine();
				}
			}

		}
	}
}
