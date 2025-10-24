using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calc
{
	internal class Program
	{
		static void Main(string[] args)
		{

			Console.Write("Введите колличество чисел для вычислений: ");
			int N = Convert.ToInt32(Console.ReadLine());
			double[] arr = new double[N];
			Console.WriteLine("Введите числа: ");
			for (int i = 0; i<arr.Length; i++)
			{
				Console.WriteLine($"Введите числo {i + 1} :");
				arr[i] = Convert.ToDouble(Console.ReadLine());
			}
			Console.Write("Введите операцию (+ - * /): ");
			char operation = Convert.ToChar(Console.ReadLine());

			string expression = string.Join($" {operation} ", arr);

			double result = arr[0];
			bool error = false; ;

			for (int i = 1; i<arr.Length; i++)
			{
				if (operation=='+') result+=arr[i];
				else if (operation=='-') result-=arr[i];
				else if (operation=='*') result*=arr[i];
				else if (operation=='/')
				{
					if (arr[i]==0)
					{
						Console.WriteLine("Ошибка! Нельзя делить на ноль.");
						error = true;
						break;
					}
					result/=arr[i];
				}
				else
				{
					Console.WriteLine("Неправильный ввод!");
					error=true;
					break;
				}
			}

			if (!error)
			{
				Console.WriteLine($"\n{expression} = {result}");
			}

		}
	}
}
