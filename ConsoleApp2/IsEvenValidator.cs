using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class IsEvenValidator: Validator
    {
        public override bool Validate(string data)
        {
            int num = int.Parse(data);
            if(num % 2 != 0)
            {
                Console.WriteLine("Ошибка! Число должно быть четным!");
                return false;
            }
            return NextValidator?.Validate(data) ?? true;
        }
    }
}
