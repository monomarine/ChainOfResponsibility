using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp2
{
	public class EvenValidator : Validator
	{
		public override bool Validate(string data)
		{
			int number = int.Parse(data);

			if (number % 2 != 0)
			{
				Console.WriteLine("Ошибка: Число должно быть чётным.");
				return false;
			}

			return NextValidator?.Validate(data) ?? true;
		}
	}
}


