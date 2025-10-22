//#define DATA_TYPES
//#define CONSTANTS
#define TYPE_CONVERTIONS
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTypes
{
	internal class Program
	{
		const string delimeter = "\n---------------------------\n";
		static void Main(string[] args)
		{
#if DATA_TYPES
			Console.WriteLine($"bool занимает {sizeof(bool)} Байт памяти, класс обвертка Bollean;");
			Console.WriteLine(bool.FalseString);
			Console.WriteLine(bool.TrueString);
			Console.WriteLine(typeof(bool));
			Console.WriteLine(delimeter);
			//////////////////////////////

			Console.WriteLine
				(
				$@"Тип данных char {sizeof(char)}
Байт памяти и принимает значения в диапазоне от {(int)char.MinValue} до {(int)char.MaxValue}
Класс обвертка - {typeof(char)}"
				);
			Console.WriteLine(delimeter);

			Console.WriteLine(@"Raw-строка");
			Console.WriteLine(delimeter);

			Console.WriteLine($@"byte занимает {sizeof(byte)} Байт памяти,
а принимает значения в диапазоне от {byte.MinValue} до {byte.MaxValue}, класс-обвертка {typeof(byte)}");
			Console.WriteLine(delimeter);

			Console.WriteLine($@"byte занимает {sizeof(sbyte)} Байт памяти,
а принимает значения в диапазоне от {sbyte.MinValue} до {sbyte.MaxValue}, класс-обвертка {typeof(byte)}");
			Console.WriteLine(delimeter);

			Console.WriteLine($@"float занимает {sizeof(float)} Байт памяти");

			Console.WriteLine($@"decimal занимает {sizeof(decimal)} Байт памяти");
			decimal a = 1;
			a/=3;
			Console.WriteLine(a);
			a*=3;
			Console.WriteLine(a);

#endif
			////////////
#if CONSTANTS

			Console.WriteLine("Hello".GetType());

			Console.WriteLine(5.0.GetType());

#endif
			int n = 5;
			while (n-->0)
			{
				Console.WriteLine(n);
			}
			Console.WriteLine(delimeter);
			//ushort b = (ushort)-2;
			//Console.WriteLine(b);
			int a = 2;
			short b=(short)a;
		}
	}
}
