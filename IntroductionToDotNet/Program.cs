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
			Console.Write("Enter you Name: ");
			string firstname = Console.ReadLine();

			Console.Write("Enter you last name: ");
			string lastname = Console.ReadLine();

			Console.Write("Enter your age: ");
			int age = Convert.ToInt32(Console.ReadLine());

			Console.WriteLine(lastname + " " + firstname + " " + age + "y.o");
			Console.WriteLine(String.Format("{0} {1} {2}", lastname, firstname, age));
			Console.WriteLine($"{lastname} {firstname} {age}");
		}
	}
}
