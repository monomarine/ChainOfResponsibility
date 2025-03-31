using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class SpecialSymbolsValidators : Validator
    {
        public override bool Validate(string data)
        {
            if (data.Contains("@") || data.Contains("#") || data.Contains("!"))
            {
                Console.WriteLine("Ошибка: Данные не должны содержать специальные символы.");
                return false;
            }
            return NextValidator?.Validate(data) ?? true;
        }
    }
}
