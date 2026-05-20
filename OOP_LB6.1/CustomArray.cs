using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LB6._1
{
    class CustomArray
    {
        private double[] elems;
        private int count; 
        private int size; 

        // Конструктор за замовчуванням / із заданим розміром
        public CustomArray(int n = 10)
        {
            if (n < 0) throw new ArgumentException("Розмір не може бути меншим за 0");
            size = n;
            count = n; 
            elems = new double[size];
        }

        public int Count => count;

        public double this[int index]
        {
            get
            {
                if (index < 0 || index >= count) throw new IndexOutOfRangeException("Індекс поза межами масиву!");
                return elems[index];
            }
            set
            {
                if (index < 0 || index >= count) throw new IndexOutOfRangeException("Індекс поза межами масиву!");
                elems[index] = value;
            }
        }

        public void PushBack(double v)
        {
            if (count == size)
            {
                size = size == 0 ? 4 : size * 2;
                Array.Resize(ref elems, size);
            }
            elems[count++] = v;
        }

        public void Print()
        {
            for (int i = 0; i < count; i++)
            {
                Console.Write($"{elems[i]:F2} "); // вивід з 2 знаками після коми
            }
            Console.WriteLine();
        }
    }
}
