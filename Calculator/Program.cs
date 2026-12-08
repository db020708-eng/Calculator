using System.Globalization;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("... Calculator ...");
                Console.WriteLine("1. Сложение");
                Console.WriteLine("2. Вычитание");
                Console.WriteLine("3. Умножение");
                Console.WriteLine("4. Деление");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string? choice = Console.ReadLine()?.Trim();

                if (choice == "0")
                {
                    break;
                }

                switch (choice)
                {
                    case "1":
                        if (TryReadNumber("Введите первое число: ", out double a1) &&
                            TryReadNumber("Введите второе число: ", out double b1))
                        {
                            Console.WriteLine($"Результат: {Add(a1, b1)}");
                        }
                        break;
                    case "2":
                        if (TryReadNumber("Введите первое число: ", out double a2) &&
                            TryReadNumber("Введите второе число: ", out double b2))
                        {
                            Console.WriteLine($"Результат: {Subtract(a2, b2)}");
                        }
                        break;
                    case "3":
                        if (TryReadNumber("Введите первое число: ", out double a3) &&
                            TryReadNumber("Введите второе число: ", out double b3))
                        {
                            Console.WriteLine($"Результат: {Multiply(a3, b3)}");
                        }
                        break;
                    case "4":
                        if (TryReadNumber("Введите первое число: ", out double a4) &&
                            TryReadNumber("Введите второе число: ", out double b4))
                        {
                            double? quotient = Divide(a4, b4);
                            if (quotient.HasValue)
                            {
                                Console.WriteLine($"Результат: {quotient.Value}");
                            }
                            else
                            {
                                Console.WriteLine("Ошибка: деление на ноль невозможно.");
                            }
                        }
                        break;
                }

                Console.WriteLine();
            }
        }
        static bool TryReadNumber(string prompt, out double number)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input != null && double.TryParse(
                input.Trim().Replace(',', '.'),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out number))
            {
                return true;
            }

            Console.WriteLine("Ошибка: введите корректное число.");
            number = 0;
            return false;
        }

        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;
        static double? Divide(double a, double b)
        {
            if (b == 0)
            {
                return null;
            }

            return a / b;
        }
    }
}