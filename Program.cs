using System;

namespace Lab20
{
    struct FuzzyNumber
    {
        public double Left;  
        public double Right;  

        public FuzzyNumber(double left, double right)
        {
            Left = left;
            Right = right;
        }
    }

    class Program
    {
        static FuzzyNumber Divide(FuzzyNumber a, FuzzyNumber b)
        {
    
            if (b.Left <= 0 && b.Right >= 0)
                throw new DivideByZeroException("Неможливо ділити на нечітке число, яке містить нуль!");

            double newLeft = a.Left / b.Right;
            double newRight = a.Right / b.Left;

            if (newLeft > newRight)
            {
                double temp = newLeft;
                newLeft = newRight;
                newRight = temp;
            }

            return new FuzzyNumber(newLeft, newRight);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;


            try
            {
                Console.Write("Введіть ліву межу A: ");
                double aLeft = double.Parse(Console.ReadLine().Replace('.', ','));

                Console.Write("Введіть праву межу A: ");
                double aRight = double.Parse(Console.ReadLine().Replace('.', ','));

                FuzzyNumber A = new FuzzyNumber(aLeft, aRight);

                Console.Write("\nВведіть ліву межу B: ");
                double bLeft = double.Parse(Console.ReadLine().Replace('.', ','));

                Console.Write("Введіть праву межу B: ");
                double bRight = double.Parse(Console.ReadLine().Replace('.', ','));

                FuzzyNumber B = new FuzzyNumber(bLeft, bRight);

                FuzzyNumber result = Divide(A, B);

                Console.WriteLine("\n РЕЗУЛЬТАТ");
                Console.WriteLine($"A / B = [{result.Left:F4}, {result.Right:F4}]");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"\nПОМИЛКА: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("\nПОМИЛКА: Некоректне введення! Потрібно вводити числа.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nНевідома помилка: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("\nБлок finally виконано.");
            }

            Console.WriteLine("\nПрограма завершена.");
            Console.ReadKey();
        }
    }
}