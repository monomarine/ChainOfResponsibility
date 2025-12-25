using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace ConsoleApp2
{
    public class EmailValidator : Validator
    {
        public override bool Validate(string data)
        {
            // Проверяем, что строка содержит символ @
            if (!data.Contains("@"))
            {
                Console.WriteLine("Ошибка: Данные должны быть email адресом (отсутствует символ @).");
                return false;
            }

            // Проверяем базовый формат email с помощью регулярного выражения
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(data, emailPattern))
            {
                Console.WriteLine("Ошибка: Неверный формат email адреса.");
                return false;
            }

            return NextValidator?.Validate(data) ?? true;
        }
    }
}