using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson12
{
    public static class Task3
    {
        public static void Run()
        {
            Console.WriteLine("Введите текст:");
            string text = Console.ReadLine().ToLower();

            string[] words = text.Split(new char[]
            {
                ' ', ',', '.', '!', '?', ';', ':', '-', '\t'
            }, StringSplitOptions.RemoveEmptyEntries);

            Dictionary<string, int> dictionary = new Dictionary<string, int>();

            foreach (string word in words)
            {
                if (dictionary.ContainsKey(word))
                {
                    dictionary[word]++;
                }
                else
                {
                    dictionary[word] = 1;
                }
            }

            Console.WriteLine("\nТаблица повторений слов:\n");

            foreach (KeyValuePair<string, int> pair in dictionary)
            {
                Console.WriteLine($"{pair.Key} - {pair.Value}");
            }

            Console.WriteLine($"\nОбщее количество слов: {words.Length}");
        }
    }
}
