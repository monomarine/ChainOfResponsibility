using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class TypeValidator : Validator
    {
        public override bool Validate(string data)
        {
            if (data.Contains("@"))
            {
                Console.WriteLine("Определен тип: email адрес.");
                // Создаем цепочку для email проверки
                var emailLengthValidator = new EmailLengthValidator();
                var emailValidator = new EmailValidator();

                this.SetNext(emailLengthValidator);
                emailLengthValidator.SetNext(emailValidator);
            }
            else if (int.TryParse(data, out _))
            {
                Console.WriteLine("Определен тип: число.");
                // Создаем цепочку для числовой проверки
                var numericValidator = new NumericValidator();
                var rangeValidator = new RangeValidator(1, 100);

                this.SetNext(numericValidator);
                numericValidator.SetNext(rangeValidator);
            }
            else
            {
                Console.WriteLine("Ошибка: Не удалось определить тип данных.");
                return false;
            }

            return NextValidator?.Validate(data) ?? true;
        }
    }
}