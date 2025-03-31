using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class IntegrityValidator : Validator
    {
        public override bool Validate(string data)
        {
            int number = int.Parse(data);
            if (number % 2 != 0)
            {
                Console.WriteLine("Число должно делиться на 2 без остатка!");
                return false;
            }
            return NextValidator?.Validate(data) ?? true;
        }
    }
}
