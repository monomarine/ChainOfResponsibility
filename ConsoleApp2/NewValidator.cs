using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class NewValidator : Validator
    {
        public override bool Validate(string data)
        {
            foreach (char c in data)
            {
                if (char.IsLetter(c) && !char.IsUpper(c))
                {
                    Console.WriteLine("Ошибка: Все буквы должны быть в верхнем регистре.");
                    return false;
                }
            }

            return NextValidator?.Validate(data) ?? true;
        }
    }
}
