using System;

namespace OOP_LB6._1
{
    internal class Program
    {
        static CustomArray ProcessArray(double[] sourceArray, int size)
        {
            // 1. Шукаємо найменше число в початковому масиві
            double minVal = sourceArray[0];
            for (int i = 1; i < size; i++)
            {
                if (sourceArray[i] < minVal)
                {
                    minVal = sourceArray[i];
                }
            }
            double minSquared = minVal * minVal;

            // 2. Створюємо динамічний масив
            CustomArray result = new CustomArray(size);

            // 3. Заповнюємо з урахуванням заміни додатних чисел
            for (int i = 0; i < size; i++)
            {
                if (sourceArray[i] > 0)
                {
                    result[i] = minSquared;
                }
                else
                {
                    result[i] = sourceArray[i];
                }
            }

            // 4. Рахуємо суму та середнє арифметичне 
            double sumAbs = 0;
            for (int i = 0; i < result.Count; i++)
            {
                sumAbs += Math.Abs(result[i]);
            }
            double avgAbs = sumAbs / result.Count;

            result.PushBack(sumAbs);
            result.PushBack(avgAbs);

            return result;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть розмір початкового масиву n = ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Некоректний розмір!");
                return;
            }

            double[] baseArray = new double[n];
            Random rand = new Random();

            int minRange = -50;
            int maxRange = 50;

            Console.WriteLine("\nПочатковий масив:");
            for (int i = 0; i < n; i++)
            {
                baseArray[i] = rand.Next(minRange, maxRange + 1);
                Console.Write($"{baseArray[i]} ");
            }
            Console.WriteLine();

            CustomArray dynamicResult = ProcessArray(baseArray, n);

            Console.WriteLine("\nМасив-результат (додатні замінено, в кінці додано [Суму ABS] та [Середнє ABS]):");
            dynamicResult.Print();
        }
    }
}
