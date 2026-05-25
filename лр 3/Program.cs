using System;
using System.Diagnostics;

namespace ConsoleApp3
{
    class Program3
    {
        static int[] CountingSort(int[] array)
        {
            int[] res = (int[])array.Clone();

            int min = array[0];
            int max = array[0];

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < min) min = array[i];
                if (array[i] > max) max = array[i];
            }

            int[] count = new int[max - min + 1];

            for (int i = 0; i < array.Length; i++)
                count[array[i] - min]++;

            int index = 0;
            for (int i = 0; i < count.Length; i++)
            {
                for (int j = 0; j < count[i]; j++)
                {
                    res[index] = i + min;
                    index++;
                }
            }

            return res;
        }
        static int[] InsertionSort(int[] array) //сортировка вставками
        {
            int[] res = (int[])array.Clone();

            for (int i = 1; i < res.Length; i++)
            {
                int key = res[i];
                int j = i - 1;

                while (j >= 0 && res[j] > key)
                {
                    res[j + 1] = res[j];
                    j--;
                }
                res[j + 1] = key;
            }
            return res;
        }

        static void Merge(int[] A, int first, int last) //сортировка слиянием
        {
            int mid = (first + last) / 2;
            int start = first;
            int final = mid + 1;
            int[] mas = new int[A.Length];

            for (int j = first; j <= last; j++)
            {
                if (start <= mid && (final > last || A[start] < A[final]))
                {
                    mas[j] = A[start];
                    start++;
                }
                else
                {
                    mas[j] = A[final];
                    final++;
                }
            }

            for (int j = first; j <= last; j++)
                A[j] = mas[j];
        }

        static void MergeSort(int[] A, int first, int last)
        {
            if (first < last)
            {
                int mid = (first + last) / 2;
                MergeSort(A, first, mid);
                MergeSort(A, mid + 1, last);
                Merge(A, first, last);
            }
        }

        static int[] MergeSort(int[] array)
        {
            int[] res = (int[])array.Clone();
            MergeSort(res, 0, res.Length - 1);
            return res;
        }

        static int Flag(string message, bool positive)
        {
            int num = 0;
            bool flag = false;
            while (!flag)
            {
                Console.Write(message);
                string data = Console.ReadLine();
                try
                {
                    num = int.Parse(data);
                    if (positive && num <= 0)
                    {
                        Console.WriteLine("Число должно быть больше 0!");
                    }
                    else
                    {
                        flag = true;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            return num;
        }

        static void Main(string[] args)
        {
            int size = Flag("введите размер массива: ", true);
            int min = Flag("введите минимальное значение: ", false);
            int max = Flag("введите максимальное значение: ", false);


            Random rnd = new Random();
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
                array[i] = rnd.Next(min, max + 1);

            Console.WriteLine("исходный массив:");
            for (int i = 0; i < size; i++)
                Console.Write(array[i] + " ");
            Console.WriteLine();


            Stopwatch sw = new Stopwatch();
            sw.Start();
            int[] res1 = CountingSort(array);
            sw.Stop();
            Console.WriteLine($"Counting Sort: {sw.ElapsedMilliseconds} мс");

            sw.Reset();
            sw.Start();
            int[] res2 = InsertionSort(array);
            sw.Stop();
            Console.WriteLine($"Insertion Sort: {sw.ElapsedMilliseconds} мс");

            sw.Reset();
            sw.Start();
            int[] res3 = MergeSort(array);
            sw.Stop();
            Console.WriteLine($"Merge Sort: {sw.ElapsedMilliseconds} мс");


            Console.WriteLine("отсортированный массив:");
            for (int i = 0; i < res1.Length; i++)
                Console.Write(res1[i] + " ");
        }
    }
}