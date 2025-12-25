using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class EmailLengthValidator : Validator
    {
        public override bool Validate(string data)
        {
            if (data.Length > 254)
            {
                Console.WriteLine("Ошибка: Email адрес слишком длинный (максимум 254 символа).");
                return false;
            }

            if (data.Contains("@"))
            {
                string localPart = data.Split('@')[0];
                if (localPart.Length > 64)
                {
                    Console.WriteLine("Ошибка: Имя пользователя в email слишком длинное (максимум 64 символа).");
                    return false;
                }
            }

            return NextValidator?.Validate(data) ?? true;
        }
    }
}