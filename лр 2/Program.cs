using System.Diagnostics;

namespace ConsoleApp2
{
    class Program2
    {

        static int[] Prefix(string words)
        {
            int n = words.Length;
            int[] p = new int[n];

            for (int i = 1; i < n; i++)
            {
                int j = p[i - 1];

                while (j > 0 && words[i] != words[j])
                {
                    j = p[j - 1];
                }

                if (words[i] == words[j])
                {
                    j++;
                }

                p[i] = j;
            }

            return p;
        }

        static object Knuta_Mor_Pr(string words, string word)
        {
            object result = "Не найдено";
            int[] p = Prefix(word);
            int j = 0;

            for (int i = 0; i < words.Length; i++)
            {
                while (j > 0 && words[i] != word[j])
                    j = p[j - 1];

                if (words[i] == word[j])
                    j++;

                if (j == word.Length)
                {
                    result = i - word.Length + 1;
                    return result;
                }
                string wd = "_";
                int dlin = i;

                if (j > 0)
                {
                    wd = "";
                }

                if (j > 1)
                {
                    dlin -= j - 1;
                }

                for (int u = 0; u < j; u++)
                {
                    wd += word[u];
                }

                Console.WriteLine(words);
                Console.WriteLine(new string(' ', dlin) + wd);
            }

            return result;
        }

        static object Boyer_Mur(string words, string word)
        {
            object result = "не найдено";
            Dictionary<char, int> last_vhog = new Dictionary<char, int>();

            for (int i = 0; i < word.Length; i++)
            {
                last_vhog[word[i]] = i;
            }

            Console.WriteLine(words);
            Console.WriteLine(word);

            for (int i = 0; i <= words.Length - word.Length;)
            {
                int j = word.Length - 1;

                while (j >= 0 && words[i + j] == word[j])
                    j--;

                if (j < 0)
                {
                    result = i;
                    break;
                }

                char no_char = words[i + j];
                int shift = last_vhog.ContainsKey(no_char) ? j - last_vhog[no_char] : j + 1;
                i += shift;
                string pp = new string(' ', i) + word;

                Console.WriteLine(words);
                Console.WriteLine(pp);
            }
            return result;
        }

        static string get_value(string mesg)
        {
            Console.WriteLine(mesg);
            bool flag = false;
            string words = "";
            while (!flag)
            {
                try
                {
                    words = Console.ReadLine();
                    if (words.Length > 0)
                        flag = true;
                    else
                        Console.WriteLine("вы не ввели текст");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            return words;

        }

        static void Main(string[] args)
        {
            string text = get_value("Введите текст");

            string word = get_value("введите словo для поиска ");

            if (word.Length > text.Length)
            {
                Console.WriteLine("Длина слова превышает длину текста.\n Произведена замена");
                string red_f = word;
                word = text;
                text = red_f;
            }

            Stopwatch sw = new Stopwatch();

            sw.Start();
            object index_kmp = Knuta_Mor_Pr(text, word);
            sw.Stop();
            Console.WriteLine("Индекс по методу Кнутта-Мориса-Прата: " + (index_kmp) + " за " + sw.ElapsedMilliseconds.ToString() + " мс");
            sw.Reset(); 
            sw.Start();
            object index_BM = Boyer_Mur(text, word);
            sw.Stop();
            Console.WriteLine("Индекс по методу Боуэра-Мура: " + (index_BM) + " за " + sw.ElapsedMilliseconds.ToString() + " мс");
        }
    }
}