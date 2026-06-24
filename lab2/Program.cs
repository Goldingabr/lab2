using System;

namespace BinaryTask
{
    public class Binary1
    {
        private string integerPart;
        private string fractionalPart;

        public Binary1(string binaryNumber)
        {
            if (string.IsNullOrWhiteSpace(binaryNumber))
                throw new ArgumentException("Пустая строка");

            string[] parts = binaryNumber.Split('.');
            if (parts.Length > 2)
                throw new ArgumentException("Некорректный формат двоичного числа");

            integerPart = parts[0];
            fractionalPart = (parts.Length == 2) ? parts[1] : "";

            // ★ Новая проверка: целая часть обязательна ★
            if (string.IsNullOrEmpty(integerPart))
                throw new ArgumentException("Целая часть не может быть пустой");

            if (!IsBinary(integerPart) || !IsBinary(fractionalPart))
                throw new ArgumentException("Строка содержит недвоичные символы (только 0 и 1)");
        }

        ~Binary1()
        {
            Console.WriteLine($"[Деструктор] Объект Binary1 {this} уничтожен");
        }

        private bool IsBinary(string s)
        {
            foreach (char c in s)
                if (c != '0' && c != '1') return false;
            return true;
        }

        private decimal ToDecimal()
        {
            decimal intVal = 0;
            foreach (char c in integerPart)
                intVal = intVal * 2 + (c - '0');

            decimal fracVal = 0;
            decimal factor = 0.5m;
            foreach (char c in fractionalPart)
            {
                if (c == '1') fracVal += factor;
                factor /= 2;
            }
            return intVal + fracVal;
        }

        private static Binary1 FromDecimal(decimal value)
        {
            long intPart = (long)Math.Floor(value);
            string intBinary = Convert.ToString(intPart, 2);

            decimal fracPart = value - intPart;
            string fracBinary = "";
            for (int i = 0; i < 20 && fracPart > 0; i++)
            {
                fracPart *= 2;
                if (fracPart >= 1)
                {
                    fracBinary += "1";
                    fracPart -= 1;
                }
                else
                    fracBinary += "0";
            }
            string result = intBinary + (fracBinary.Length > 0 ? "." + fracBinary : "");
            return new Binary1(result);
        }

        public Binary1 Add(Binary1 other)
        {
            decimal sum = this.ToDecimal() + other.ToDecimal();
            return FromDecimal(sum);
        }

        public Binary1 Multiply(Binary1 other)
        {
            decimal product = this.ToDecimal() * other.ToDecimal();
            return FromDecimal(product);
        }

        public override string ToString()
        {
            return integerPart + (fractionalPart.Length > 0 ? "." + fractionalPart : "");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Задание 2. Класс Binary1 (двоичные числа) ===\n");
            try
            {
                Console.Write("Введите первое двоичное число (например, 1011.011): ");
                string bin1 = Console.ReadLine();
                Binary1 b1 = new Binary1(bin1);
                Console.Write("Введите второе двоичное число: ");
                string bin2 = Console.ReadLine();
                Binary1 b2 = new Binary1(bin2);

                Console.WriteLine($"{b1} + {b2} = {b1.Add(b2)}");
                Console.WriteLine($"{b1} * {b2} = {b1.Multiply(b2)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}