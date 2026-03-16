using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace задание_3
{
    internal class Program
    {
        static void FillRandom(int[] array, int min, int max)
        {
            Random rand = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rand.Next(min, max + 1);
            }
        }
        static int CountEven(int[] array, int index = 0)
        {
            if (index == array.Length)
                return 0;
            int count = (array[index] % 2 == 0) ? 1 : 0;
            return count + CountEven(array, index + 1);
        }
        static void PrintArray(params int[] array)
        {
            Console.WriteLine(string.Join(", ", array));
        }
        static void Main(string[] args)
        {
            int[] numbers = new int[10];
            FillRandom(numbers, 1, 100);
            Console.Write("Сгенерированный массив: ");
            PrintArray(numbers);
            int evenCount = CountEven(numbers);
            Console.WriteLine("Количество чётных: " + evenCount);
            Console.Write("Введите дополнительные числа через пробел: ");
            string input = Console.ReadLine();
            string[] parts = input.Split(' ');
            int oldLength = numbers.Length;
            Array.Resize(ref numbers, oldLength + parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                numbers[oldLength + i] = int.Parse(parts[i]);
            }
            Console.Write("Массив после добавления: ");
            PrintArray(numbers);
            evenCount = CountEven(numbers);
            Console.WriteLine("Количество чётных: " + evenCount);
        }
    }
}
