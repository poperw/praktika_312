using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika_312
{
    internal class Program
    {
        static void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }
        static void Divide(int dividend, int divisor, out int quotient, out int remainder)
        {
            quotient = dividend / divisor;
            remainder = dividend % divisor;
        }
        static void Main(string[] args)
        {
            Console.Write("Введите первое число: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Введите второе число: ");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine($"До обмена: a = {a}, b = {b}");
            Swap(ref a, ref b);
            Console.WriteLine($"После обмена: a = {a}, b = {b}");
            Console.Write("Введите делимое: ");
            int dividend = int.Parse(Console.ReadLine());
            Console.Write("Введите делитель: ");
            int divisor = int.Parse(Console.ReadLine());
            int quotient;
            int remainder;
            Divide(dividend, divisor, out quotient, out remainder);
            Console.WriteLine($"Частное: {quotient}, остаток: {remainder}");
        }
    }
}
