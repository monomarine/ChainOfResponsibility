using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class AllaBeValidator : Validator
    {
        public override bool Validate(string data)
        {
            if (data.EndsWith("бе"))
            {
                Console.WriteLine("Ошибка: Строка должна заканчиваться на 'бе'.");
                return false;
            }
            return NextValidator?.Validate(data) ?? true;
        }
    }
}
