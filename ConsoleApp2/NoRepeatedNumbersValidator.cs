using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class NoRepeatedNumbersValidator : Validator
    {
        public override bool Validate(string data)
        {
            for (int i = 0; i < data.Length - 1; i++)
            {
                if (Char.IsDigit(data[i]) && data[i] == data[i + 1])
                {
                    Console.WriteLine("Ошибка: Данные не должны содержать одинаковых цифр подряд.");
                    return false;
                }
            }
            return NextValidator?.Validate(data) ?? true;
        }
    }
}