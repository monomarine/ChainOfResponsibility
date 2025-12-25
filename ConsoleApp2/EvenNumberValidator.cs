using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class EvenNumberValidator : Validator
    {
        public override bool Validate(string data)
        {
            int number = int.Parse(data);

            if (number % 2 == 0)
            {
                return NextValidator?.Validate(data) ?? true;
            }

            Console.WriteLine("Ошибка: Число должно быть четным.");
            return false;
        }
    }
}
