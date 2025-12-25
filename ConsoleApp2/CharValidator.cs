using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class CharValidator : Validator
    {
        private char specChar { get;  set; }
        public CharValidator(char spec)
        {
            specChar = spec;
        }
        public override bool Validate(string data)
        {
            bool valid;
            valid = data.Contains(specChar);
            if (!valid)
            {
                Console.WriteLine($"не содержиться спец символа {specChar}");

            }
            return valid;
        }
        
        

    }
}
