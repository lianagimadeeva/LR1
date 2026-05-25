using System.Diagnostics;

namespace ConsoleApp1
{
    class Program1
    {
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

        static object Binary_search(int[] m, int key)
        {
            object index = "Не найдено";
            int n = m.Length;
            int high = n - 1, low = 0;
            int mid = (high + low) / 2;


            while (high >= low)
            {
                if (key == m[mid])
                {
                    index = mid;
                    return index;
                }

                else if (key < m[mid])
                    high = mid - 1;

                else
                    low = mid + 1;

                mid = (high + low) / 2;
            }

            return index;
        }

        static object Interpolation_search(int[] m, int key)
        { 
            int left = 0;
            int n = m.Length;
            int right = n - 1;
            object res = "Не найдено";

            while (m[left] <= key && m[right] >= key)
            {
                int mid = left + ((key - m[left]) * (right - left)) / (m[right] - m[left]);

                if (m[mid] < key)
                    left = mid + 1;

                else if (m[mid] > key)
                    right = mid - 1;

                else
                {
                    res = mid;
                    return res;
                }
            }

            if (m[left] == key)
                res = left;

            return res;
        }
        
        static int[] GenerateArray(int n, int x, int y)
        {
            int[] m = new int[n];
            Random rand = new Random();
            for (int i = 0; i < n; i++)
                m[i] = rand.Next(x, y);
 
            return m;
        }

        static void Main (string[] args)
        {
            int n = Flag("Введите длину массива\n", true);
            int x = Flag("Введите минимальный элемент\n", false);
            int y = Flag("Введите максимальный элемент\n", false);


            if (x > y)
            {
                Console.Write("Максимальное и минимальное число массива поменяли местами");
                int flag_r = y;
                y = x;
                x = flag_r;
            }

            int[] m = GenerateArray(n, x, y);
            Array.Sort(m);
            Console.WriteLine("Массив после сортировки: " + string.Join(", ",m));
            int key = Flag("Введите число для поиска\n", false);


            Stopwatch sw = new Stopwatch();

            // Бинарный поиск
            sw.Start();
            object binary_result = Binary_search(m, key);
            sw.Stop();
            Console.WriteLine("Результат бинарного поиска: " + (binary_result) + " за " + sw.ElapsedTicks.ToString() + " мс");

            // Интерополяционный поиск
            sw.Reset();
            sw.Start();
            object interpolation_result = Interpolation_search(m, key);
            sw.Stop();
            Console.WriteLine("Результат интерполяционного поиска: " + (interpolation_result) + " за " + sw.ElapsedTicks.ToString() + " мс");
        }
    }
}