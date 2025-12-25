using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class DivideValidator : Validator
    {
        public override bool Validate(string data)
        {

            int number = int.Parse(data);
            if ( (number%2) != 0)
            {
                Console.WriteLine("Ошибка: Введенное число должно быть четным.");
                return false;
            }
            return NextValidator?.Validate(data) ?? true;
        }


    }
}
