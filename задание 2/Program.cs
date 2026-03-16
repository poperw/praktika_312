using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace задание_2
{
    internal class Program
    {
        static void FindMinMax(out int min, out int max, params int[] numbers)
        {
            if (numbers.Length == 0)
            {
                min = int.MaxValue;
                max = int.MinValue;
                Console.WriteLine("Ошибка: массив чисел пуст.");
                return;
            }
            min = numbers[0];
            max = numbers[0];
            foreach (int num in numbers)
            {
                if (num < min)
                    min = num;

                if (num > max)
                    max = num;
            }
        }
        static void Main(string[] args)
        {
            Console.Write("Введите числа через пробел: ");
            string input = Console.ReadLine();
            string[] p = input.Split(' ');
            int[] numbers = new int[p.Length];
            for (int i = 0; i < p.Length; i++)
            {
                numbers[i] = int.Parse(p[i]);
            }
            int min, max;
            FindMinMax(out min, out max, numbers);
            Console.WriteLine($"Минимум: {min}, максимум: {max}");
        }
    }
}

