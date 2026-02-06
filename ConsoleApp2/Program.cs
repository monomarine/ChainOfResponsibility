namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
			var notEmptyValidator = new NotEmptyValidator();
			var lengthValidator = new LengthValidator();
            var numericValidator = new NumericValidator();
            var rangeValidator = new RangeValidator(1, 100);


			notEmptyValidator.SetNext(lengthValidator).SetNext(numericValidator).SetNext(rangeValidator);

            Console.WriteLine("Введите данные для валидации:");
            string inputData = Console.ReadLine();

            bool isValid = notEmptyValidator.Validate(inputData);

            if (isValid)
            {
                Console.WriteLine("Данные валидны.");
            }
        }
    }
}
